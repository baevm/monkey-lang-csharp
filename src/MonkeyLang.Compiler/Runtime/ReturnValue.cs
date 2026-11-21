namespace MonkeyLang.Compiler.Runtime;

public sealed record ReturnValue
{
    public required RuntimeValue Value { get; init; }
}

