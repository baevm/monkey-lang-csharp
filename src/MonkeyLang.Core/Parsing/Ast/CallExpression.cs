namespace MonkeyLang.Core.Parsing.Ast;

public sealed record CallExpression
{
    public Expression Function { get; init; }
    public required List<Expression> Arguments { get; init; }

    public override string ToString()
    {
        var args = string.Join(", ", Arguments.Select((arg) => arg.ToString()));
        return $"{Function}({args})";
    }
}