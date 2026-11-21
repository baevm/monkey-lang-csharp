namespace MonkeyLang.Core.Parsing.Ast;

public sealed record Identifier
{
    public required string Value { get; init; }

    public override string ToString() => Value.ToString();
}