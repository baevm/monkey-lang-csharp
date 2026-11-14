namespace MonkeyLang.Core.Parsing.Ast;

public sealed record IndexExpression
{
    public Expression Left { get; init; }
    public Expression Index { get; init; }

    public override string ToString()
    {
        return $"({Left}[{Index}])";
    }
}