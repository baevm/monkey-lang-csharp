namespace MonkeyLang.Compiler.Runtime;

public sealed class Environment
{
    public required Dictionary<string, RuntimeValue> Store { get; init; }
    public required Environment? Outer { get; init; }

    public Environment()
    {
        Store = new();
        Outer = null;
    }

    public Environment(Environment outer)
    {
        Store = new();
        Outer = outer;
    }

    public RuntimeValue? Get(string name)
    {
        if (Store.TryGetValue(name, out var obj))
        {
            return obj;
        }

        if (Outer is not null)
        {
            return Outer.Get(name);
        }

        return null;
    }

    public void Set(string name, RuntimeValue obj)
    {
        Store.Add(name, obj);
    }
}
