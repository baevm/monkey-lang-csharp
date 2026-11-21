namespace MonkeyLang.Compiler.Runtime;

public sealed record ArrayValue
{
    public required RuntimeValue[] elements { get; init; }
}

