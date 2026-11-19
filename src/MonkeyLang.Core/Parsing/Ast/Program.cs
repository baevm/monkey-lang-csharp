namespace MonkeyLang.Core.Parsing.Ast;

public sealed record Program
{
    public required List<Statement> Body { get; init; }
}