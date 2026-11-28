namespace MonkeyLang.Compiler.Runtime;

public sealed record ArrayValue
{
    public required RuntimeValue[] Elements { get; init; }
}

