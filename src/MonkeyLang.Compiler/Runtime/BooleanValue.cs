using MonkeyLang.Compiler.Runtime.Interfaces;

namespace MonkeyLang.Compiler.Runtime;

public sealed record BooleanValue : IHashableKey
{
    public required bool Value { get; init; }

    public override string ToString() => Value.ToString();
    public HashKey HashKey() => new HashKey { Value = Value ? 1 : 0 };
}

