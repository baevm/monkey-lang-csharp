using System.Globalization;
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json;
using System.Text.Json.Serialization;
using MonkeyLang.Compiler;
using MonkeyLang.Compiler.Runtime;
using MonkeyLang.Core.Lexing;
using MonkeyLang.Core.Parsing;

internal static partial class Program
{
    public static void Main() { }

    [JSExport]
    public static string CompileCode(string source)
    {
        var (value, diagnostics) = Run(source);
        if (diagnostics.Length > 0)
        {
            throw new InvalidOperationException(string.Join("\n", diagnostics.Select(error => error.Message)));
        }

        return value?.Inspect() ?? "";
    }

    [JSExport]
    public static string CompileCodeForWebRepl(string source)
    {
        using var stdout = new StringWriter(CultureInfo.InvariantCulture);
        var previousOutput = Console.Out;
        Console.SetOut(stdout);

        try
        {
            var (value, diagnostics) = Run(source);
            var result = value is { } obj && obj.Value is not NullValue ? obj.Inspect() : null;
            return JsonSerializer.Serialize(
                new WebReplResult(stdout.ToString(), result, diagnostics),
                WebReplJsonContext.Default.WebReplResult);
        }
        finally
        {
            Console.SetOut(previousOutput);
        }
    }

    private static (RuntimeValue? Value, Diagnostic[] Diagnostics) Run(string source)
    {
        var parser = new Parser(new Lexer(source));
        var program = parser.ParseProgram();
        if (parser.IsErr)
        {
            return (null, parser.Errors.Select(error => error.Value is UnexpectedToken token
                ? new Diagnostic("error", "parser", error.ToString(), token.Info.Line, token.Info.Column)
                : new Diagnostic("error", "parser", error.ToString())).ToArray());
        }

        var compiler = new MonkeyCompiler();
        if (compiler.Compile(program).Value is Err<CompilerError> compilation)
        {
            return (null, [new Diagnostic("error", "compiler", $"Compiler error: {compilation.Error}")]);
        }

        var vm = new VM(compiler.GetBytecode());
        if (vm.Run().Value is Err<VMError> execution)
        {
            return (null, [new Diagnostic("error", "runtime", $"VM error: {execution.Error}")]);
        }

        return (vm.GetRunResult, []);
    }
}

internal sealed record Diagnostic(
    string Severity, string Phase, string Message, uint? Line = null, uint? Column = null);

internal sealed record WebReplResult(string Stdout, string? Value, Diagnostic[] Diagnostics);

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(WebReplResult))]
internal sealed partial class WebReplJsonContext : JsonSerializerContext { }
