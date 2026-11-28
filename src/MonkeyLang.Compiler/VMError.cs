namespace MonkeyLang.Compiler;

public enum VMError
{
    StackOverflow,
    InvalidType,
    UnknownOperator,
    UnusableAsHashKey,
    UnsupportedIndexOperator,
    CallingNonFunction,
    WrongNumberOfArgs,
}