using MonkeyLang.Core.Lexing;

namespace MonkeyLang.Core.Parsing.Ast;

public sealed record PrefixExpression
{
    public Kind Operator { get; init; }
    public Expression Right { get; init; }

    public override string ToString()
    {
        return "{" + $"{Operator}" + "}" + "{" + $"{Right}" + "}";
    }
}