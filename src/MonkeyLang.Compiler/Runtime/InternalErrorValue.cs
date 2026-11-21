namespace MonkeyLang.Compiler.Runtime;

public sealed record InternalErrorValue
{
    public required BuiltinFnError message { get; init; }
}

public readonly union BuiltinFnError(
    UnknownOperator,
    TypeError,
    IndexNotSupported,
    UnknownIdentifier,
    UnknownHashKey,
    WrongNumberOfArgs
)
{
    public override string ToString()
    {
        return this switch
        {
            UnknownOperator e => $"unknown operator: {e}",
            UnknownIdentifier e => $"unknown identifier: {e}",
            TypeError e => $"type error: {e}",
            IndexNotSupported e => $"index operator not supported  {e}",
            UnknownHashKey e => $"unknown as hash key: {e}",
            WrongNumberOfArgs e => $"wrong number of arguments: {e}",
        };
    }
};

public sealed record UnknownOperator(string Message);
public sealed record TypeError(string Message);
public sealed record IndexNotSupported(string Message);
public sealed record UnknownIdentifier(string Message);
public sealed record UnknownHashKey(string Message);
public sealed record WrongNumberOfArgs(string Message);