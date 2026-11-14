namespace MonkeyLang.Core.Parsing.Ast;

public sealed record HashLiteral
{
    public required List<KeyValuePair<Expression, Expression>> Pairs { get; init; }

    public override string ToString()
    {
        var elements = string.Join(", ", Pairs.Select((s) => $"{s.Key}:{s.Value}"));
        return $"{{elements}}";
    }
};