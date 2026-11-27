namespace MonkeyLang.Compiler.Runtime;

public sealed record CompiledFunctionValue
{
    public required byte[] Instructions { get; init; }
    public required int NumLocals { get; init; }
    public required int NumParameters { get; init; }
}
