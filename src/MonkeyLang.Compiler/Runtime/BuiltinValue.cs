namespace MonkeyLang.Compiler.Runtime;

public sealed record BuiltinValue
{
    public required Func<RuntimeValue, RuntimeValue> Func { get; init; }
}

