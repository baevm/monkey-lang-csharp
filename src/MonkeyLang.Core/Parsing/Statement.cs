namespace MonkeyLang.Core.Parsing;

public readonly union Statement(
    LetStatement,
    ReturnStatement,
    ExpressionStatement,
    BlockStatement,
    ForStatement
)
{
    public override string ToString() => Value?.ToString() ?? "";
}
