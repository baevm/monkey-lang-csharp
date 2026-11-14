namespace MonkeyLang.Core.Parsing.Ast;

public sealed record FunctionLiteral
{
    public required string Name { get; init; }
    public required List<Identifier> Parameters { get; init; }
    public required BlockStatement Body { get; init; }

    public override string ToString()
    {
        var parameters = string.Join(", ", Parameters.Select((p) => p.ToString()));
        return $"function({parameters}){Body})";
    }
}