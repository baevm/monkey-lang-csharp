namespace MonkeyLang.Core.Parsing.Ast;

public sealed record Program
{
    public required List<Expression> Body { get; init; }
}