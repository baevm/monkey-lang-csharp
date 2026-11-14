using MonkeyLang.Core.Lexing;

namespace MonkeyLang.Core.Parsing.Ast;

public sealed record InfixExpression
{
    public Expression Left { get; init; }
    public Kind Operator { get; init; }
    public Expression Right { get; init; }

    public bool IsCompundAssign()
    {
        return Operator switch
        {
            Kind.AssignAdd or Kind.AssignSub or Kind.AssignMul or Kind.AssignDiv => true,
            _ => false,
        };
    }

    public override string ToString()
    {
        return "({" + $"{Operator}" + "}" + $"{Operator}" + "{" + $"{Right}" + "})";
    }
}