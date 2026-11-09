namespace MonkeyLang.Core.Parsing;

public sealed record ExpressionStatement
{
    public required Expression Expression { get; init; }

    public override string ToString() => Expression is not null ? $"{Expression}" : "";
}
