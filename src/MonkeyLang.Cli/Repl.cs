using System.Text;
using MonkeyLang.Compiler;
using MonkeyLang.Compiler.Extensions;
using MonkeyLang.Compiler.Runtime;
using MonkeyLang.Core.Lexing;
using MonkeyLang.Core.Parsing;

using Program = MonkeyLang.Core.Parsing.Ast.Program;

namespace MonkeyLang.Cli;

sealed class MonkeCli
{
    private const string FileExtension = ".monke";

    public MonkeCli() { }

    public static void Start()
    {
        Console.WriteLine("Welcome to Monke programming language!");

        StartCompiler();
    }

    private static void StartCompiler()
    {
        var compiler = new MonkeyCompiler();

        List<RuntimeValue> globals = Enumerable.Range(0, VM.GLOBALS_SIZE).Select<int, RuntimeValue>(_ => new NullValue()).ToList();

        while (true)
        {
            try
            {
                Console.Write(">>");
                var buf = Console.ReadLine();

                var res = ReplCompileLine(buf, compiler, globals);

                switch (res.Value)
                {
                    case Ok<RuntimeValue?> { Value: { } obj }:
                        Console.WriteLine(obj.Inspect());
                        break;

                    case Ok<RuntimeValue?>:
                        break;

                    case Err<List<ParserError>> { Error: var errors }:
                        foreach (var error in errors)
                        {
                            Console.Error.WriteLine(error);
                        }
                        break;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"IO error: {e}");
                continue;
            }
        }
    }

    private static Result<RuntimeValue?, List<ParserError>> ReplCompileLine(string buf, MonkeyCompiler compiler, List<RuntimeValue> globals)
    {
        var program = ParseProgram(buf);

        if (program.IsErr()) return new Err<List<ParserError>>([]);

        var res = compiler.Compile(program.Unwrap());

        if (res.IsErr()) return new Err<List<ParserError>>([]);

        var bytecode = compiler.GetBytecode();

        var vm = new VM(bytecode, globals);

        var vmRunRes = vm.Run();

        if (vmRunRes.IsErr()) return new Err<List<ParserError>>([]);

        for (int i = 0; i < globals.Count; i++)
        {
            globals[i] = vm.Globals[i];
        }

        return new Ok<RuntimeValue?>(vm.GetRunResult);
    }

    private static Result<Program, List<ParserError>> ParseProgram(string buf)
    {
        var lexer = new Lexer(buf);
        var parser = new Parser(lexer);
        var program = parser.ParseProgram();

        if (parser.IsErr) return new Err<List<ParserError>>(parser.Errors);

        return new Ok<Program>(program);
    }

    public static Result<RuntimeValue, string> ExecuteFile(string path)
    {
        var fileName = Path.GetFileName(path);
        var extensionStart = fileName.LastIndexOf('.');
        if (extensionStart <= 0)
        {
            return new Err<string>($"File extension not found. Use {FileExtension}");
        }

        if (!fileName.EndsWith(FileExtension, StringComparison.Ordinal))
        {
            return new Err<string>($"Wrong file extension. Use {FileExtension}");
        }

        string code;
        try
        {
            using var reader = new StreamReader(path, new UTF8Encoding(false, true), detectEncodingFromByteOrderMarks: false);
            code = reader.ReadToEnd();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return new Err<string>(error.Message);
        }

        Console.WriteLine($"Compiling file: {path}...");

        var program = ParseProgram(code);
        if (program.Value is Err<List<ParserError>> parseError)
        {
            return new Err<string>(string.Join("\n", parseError.Error));
        }

        var compiler = new MonkeyCompiler();
        var compilation = compiler.Compile(program.Unwrap());
        if (compilation.Value is Err<CompilerError> compilerError)
        {
            return new Err<string>($"Compiler error: {compilerError.Error.GetDescription()}");
        }

        var vm = new VM(compiler.GetBytecode());
        var execution = vm.Run();
        if (execution.Value is Err<VMError> vmError)
        {
            return new Err<string>($"VM error: {vmError.Error.GetDescription()}");
        }

        if (vm.GetRunResult is { } result)
        {
            return new Ok<RuntimeValue>(result);
        }

        return new Err<string>("failed to run VM");
    }
}
