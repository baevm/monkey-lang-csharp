namespace MonkeyLang.Core.Parsing.Ast;

public sealed record BooleanLiteral
{
    public bool Value { get; init; }

    public override string ToString() => Value.ToString().ToLower();
}