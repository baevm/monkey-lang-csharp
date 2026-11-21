namespace MonkeyLang.Core.Parsing.Ast;

public readonly union Expression(
    Identifier,
    IntegerLiteral,
    BooleanLiteral,
    StringLiteral,
    FunctionLiteral,
    ArrayLiteral,
    HashLiteral,
    PrefixExpression,
    InfixExpression,
    IfExpression,
    CallExpression,
    IndexExpression
)
{
    public override string ToString() => Value?.ToString() ?? "";
};