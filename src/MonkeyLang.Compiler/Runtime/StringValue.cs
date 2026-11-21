using MonkeyLang.Compiler.Runtime.Interfaces;

namespace MonkeyLang.Compiler.Runtime;

public sealed record StringValue : IHashableKey
{
    public required string Value { get; init; }

    public HashKey HashKey()
    {
        return new HashKey
        {
            Value = Value.GetHashCode(),
        };
    }
}

