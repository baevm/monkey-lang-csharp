using MonkeyLang.Core.Lexing;

namespace MonkeyLang.Core.Parsing;

public enum Precedence
{
    Lowest,
    Assign,      // =
    Equals,      // ==
    LessGreater, // < >
    Sum,         // +, -, +=, -=
    Product,     // *, /, *=, /=
    Prefix,      // --variable
    Call,        // function()
    Index,       // array[someIndex]
}

public static class PrecedenceExtension
{
    public static Precedence? KindToPrecedence(this Kind kind)
    {
        return kind switch
        {
            Kind.Assign => Precedence.Assign,

            Kind.Eq => Precedence.Equals,
            Kind.NotEq => Precedence.Equals,

            Kind.Lt => Precedence.LessGreater,
            Kind.Gt => Precedence.LessGreater,

            Kind.Plus => Precedence.Sum,
            Kind.Minus => Precedence.Sum,
            Kind.AssignAdd => Precedence.Sum,
            Kind.AssignSub => Precedence.Sum,

            Kind.Slash => Precedence.Product,
            Kind.Asterisk => Precedence.Product,
            Kind.AssignDiv => Precedence.Product,
            Kind.AssignMul => Precedence.Product,

            Kind.Lparen => Precedence.Call,
            Kind.Lbracket => Precedence.Index,
            _ => null,
        };
    }
}