using MonkeyLang.Compiler.Runtime.Interfaces;

namespace MonkeyLang.Compiler.Runtime;

public sealed record IntegerValue : IHashableKey
{
    public required int Value { get; init; }

    public override string ToString() => Value.ToString();

    public HashKey HashKey() => new HashKey { Value = Value };
}

