namespace MonkeyLang.Compiler.Runtime;

public readonly struct HashKey
{
    public int Value { get; init; }
}

public readonly struct HashPair
{
    public RuntimeValue Key { get; init; }
    public RuntimeValue Value { get; init; }
}

public sealed record HashObjectValue
{
    public required Dictionary<HashKey, HashPair> Pairs { get; init; }
}
