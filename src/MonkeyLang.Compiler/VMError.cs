using System.ComponentModel;

namespace MonkeyLang.Compiler;

public enum VMError
{
    [Description("stack overflow")]
    StackOverflow,

    [Description("invalid type")]
    InvalidType,

    [Description("unknown operator")]
    UnknownOperator,

    [Description("unusable as hash key")]
    UnusableAsHashKey,

    [Description("unsupported index operator")]
    UnsupportedIndexOperator,

    [Description("calling non function")]
    CallingNonFunction,

    [Description("wrong number of arguments")]
    WrongNumberOfArgs,
}
