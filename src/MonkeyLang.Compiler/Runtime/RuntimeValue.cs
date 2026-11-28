using MonkeyLang.Compiler.Runtime.Interfaces;

namespace MonkeyLang.Compiler.Runtime;

public readonly union RuntimeValue(
    IntegerValue,
    BooleanValue,
    NullValue,
    StringValue,
    ReturnValue,
    InternalErrorValue,
    FunctionValue,
    BuiltinValue,
    ArrayValue,
    HashObjectValue,
    CompiledFunctionValue,
    ClosureValue
) : IInspectable
{
    public string Inspect()
    {
        return "";
    }

    public HashKey? GetHashKey()
    {
        return this switch
        {
            IntegerValue v => v.HashKey(),
            BooleanValue v => v.HashKey(),
            StringValue v => v.HashKey(),
            _ => null,
        };
    }

    public override string ToString() => Value?.GetType().Name ?? nameof(RuntimeValue);
};

