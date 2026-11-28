using System.Globalization;
using MonkeyLang.Core.Lexing;
using MonkeyLang.Core.Parsing.Ast;

namespace MonkeyLang.Compiler.Runtime;

public sealed record FunctionValue
{
    public required List<Identifier> Parameters { get; init; }
    public required BlockStatement Body { get; init; }
    public required Environment Env { get; init; }

    internal string Inspect() => $"function({string.Join(", ", Parameters)}) {{\n {FormatBlock(Body)} \n}}";

    private static string FormatBlock(BlockStatement block) =>
        string.Concat(block.Statements.Select(FormatStatement));

    private static string FormatStatement(Statement statement) => statement switch
    {
        LetStatement let => $"let {let.Name} = {FormatExpression(let.Value)};",
        ReturnStatement ret => $"return{FormatExpression(ret.ReturnValue)};",
        ExpressionStatement expression => FormatExpression(expression.Expression),
        BlockStatement block => FormatBlock(block),
        ForStatement loop => $"for({FormatStatement(loop.Init)};{FormatExpression(loop.Test)};{FormatExpression(loop.Update)})"
            + $" {{\n {FormatBlock(loop.Body)} \n}}",
        _ => statement.ToString(),
    };

    private static string FormatExpression(Expression? expression) => expression?.Value switch
    {
        IntegerLiteral integer => integer.Value.ToString(CultureInfo.InvariantCulture),
        FunctionLiteral function => $"function({string.Join(", ", function.Parameters)}){FormatBlock(function.Body)}",
        ArrayLiteral array => $"[{string.Join(", ", array.Elements.Select(element => FormatExpression(element)))}]",
        HashLiteral hash => "{"
            + string.Join(", ", hash.Pairs.Select(pair => $"{FormatExpression(pair.Key)}:{FormatExpression(pair.Value)}"))
            + "}",
        PrefixExpression prefix => $"({prefix.Operator.AsString()}{FormatExpression(prefix.Right)})",
        InfixExpression infix => $"({FormatExpression(infix.Left)} {infix.Operator.AsString()} {FormatExpression(infix.Right)})",
        IfExpression conditional => $"if {FormatExpression(conditional.Condition)} {FormatBlock(conditional.Consequence)}"
            + (conditional.Alternative is { } alternative ? $"else {FormatBlock(alternative)}" : ""),
        CallExpression call => $"{FormatExpression(call.Function)}("
            + string.Join(", ", call.Arguments.Select(argument => FormatExpression(argument)))
            + ")",
        IndexExpression index => $"({FormatExpression(index.Left)}[{FormatExpression(index.Index)}])",
        _ => expression?.ToString() ?? string.Empty,
    };
}
