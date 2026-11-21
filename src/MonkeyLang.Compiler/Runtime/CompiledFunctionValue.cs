namespace MonkeyLang.Compiler.Runtime;

public sealed record CompiledFunctionValue
{
    public required byte[] Instructions { get; init; }
    public required uint NumLocals { get; init; }
    public required uint NumParameters { get; init; }
}
