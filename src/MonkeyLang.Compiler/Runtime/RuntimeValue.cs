using System.Globalization;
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
    public string Inspect() => this switch
    {
        IntegerValue integer => integer.Value.ToString(CultureInfo.InvariantCulture),
        BooleanValue boolean => boolean.Value ? "true" : "false",
        NullValue => "null",
        StringValue text => text.Value,
        ReturnValue result => result.Value.Inspect(),
        InternalErrorValue error => $"ERROR: {error.message}",
        FunctionValue function => function.Inspect(),
        BuiltinValue => "builtin function",
        ArrayValue array => $"[{string.Join(", ", array.Elements.Select(element => element.Inspect()))}]",
        HashObjectValue hash => "{"
            + string.Join(", ", hash.Pairs.Values.Select(pair => $"{pair.Key.Inspect()}: {pair.Value.Inspect()}"))
            + "}",
        CompiledFunctionValue => "CompiledFunction",
        ClosureValue => "Closure",
        _ => string.Empty,
    };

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

