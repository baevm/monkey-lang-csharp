namespace MonkeyLang.Core.Parsing.Ast;

public sealed record StringLiteral
{
    public required string Value { get; init; }

    public override string ToString() => Value;
};