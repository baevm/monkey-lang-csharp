namespace MonkeyLang.Core.Parsing.Ast;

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
