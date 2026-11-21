namespace MonkeyLang.Compiler.Runtime;

public sealed record ClosureValue
{
    public required CompiledFunctionValue Func { get; init; }
    public required RuntimeValue[] Free { get; init; }
}
