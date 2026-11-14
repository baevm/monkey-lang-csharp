namespace MonkeyLang.Core.Parsing.Ast;

public sealed record IntegerLiteral
{
    public int Value { get; init; }

    public override string ToString() => Value.ToString();
};