namespace MonkeyLang.Core.Parsing;

public sealed record Identifier
{
    public required string Value { get; init; }
}