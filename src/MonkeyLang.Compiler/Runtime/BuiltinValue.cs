namespace MonkeyLang.Compiler.Runtime;

public sealed record BuiltinValue
{
    public required Func<RuntimeValue[], RuntimeValue> Func { get; init; }

    public static BuiltinValue? GetByIdentifier(string ident)
    {
        return ident switch
        {
            "len" => new BuiltinValue { Func = CallLength },
            "first" => new BuiltinValue { Func = CallFirst },
            "last" => new BuiltinValue { Func = CallLast },
            "push" => new BuiltinValue { Func = Push },
            "print" => new BuiltinValue { Func = Print },
            _ => null,
        };
    }

    private static RuntimeValue CallLength(RuntimeValue[] args)
    {
        if (args.Length != 1) return new InternalErrorValue
        {
            message = new WrongNumberOfArgs($"Got: {args.Length}, want: 1")
        };

        return args[0] switch
        {
            StringValue stringValue => new IntegerValue { Value = stringValue.Value.Length },
            ArrayValue arrayValue => new IntegerValue { Value = arrayValue.Elements.Length },
            _ => new InternalErrorValue
            {
                message = new WrongNumberOfArgs($"Got: {args[0]}, want: 0")
            },
        };
    }

    private static RuntimeValue CallFirst(RuntimeValue[] args)
    {
        if (args.Length != 1) return new InternalErrorValue
        {
            message = new WrongNumberOfArgs($"Got: {args.Length}. want: 1")
        };

        if (args[0] is ArrayValue arrayValue && arrayValue.Elements.Length != 0)
        {
            return arrayValue.Elements[0];
        }

        return new NullValue();
    }

    private static RuntimeValue CallLast(RuntimeValue[] args)
    {
        if (args.Length != 1) return new InternalErrorValue
        {
            message = new WrongNumberOfArgs($"Got: {args.Length}. want: 1")
        };

        if (args[0] is ArrayValue arrayValue && arrayValue.Elements.Length != 0)
        {
            return arrayValue.Elements[^1];
        }

        return new NullValue();
    }

    private static RuntimeValue Push(RuntimeValue[] args)
    {
        if (args.Length != 2) return new InternalErrorValue
        {
            message = new WrongNumberOfArgs($"Got: {args.Length}. want: 2")
        };

        if (args[0] is ArrayValue arrayValue)
        {
            var newElements = arrayValue.Elements.ToList();
            newElements.Add(args[1]);

            return new ArrayValue
            {
                Elements = newElements.ToArray(),
            };
        }

        return new NullValue();
    }

    private static RuntimeValue Print(RuntimeValue[] args)
    {
        foreach (var arg in args)
        {
            Console.WriteLine(arg.Inspect());
        }

        return new NullValue();
    }
}

