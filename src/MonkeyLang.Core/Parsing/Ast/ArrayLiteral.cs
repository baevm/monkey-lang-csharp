namespace MonkeyLang.Core.Parsing.Ast;

public sealed record ArrayLiteral
{
    public required List<Expression> Elements { get; init; }

    public override string ToString()
    {
        var elements = string.Join(", ", Elements.Select((s) => s.ToString()));
        return $"[{elements}]";
    }
};