namespace MonkeyLang.Compiler;

public enum SymbolScope
{
    Global,
    Local,
    Builtin,
    Free,
    Function,
}

public sealed record Symbol
{
    public required string Name { get; init; }
    public required SymbolScope Scope { get; init; }
    public required int Index { get; init; }

    public bool IsGlobalScope => Scope == SymbolScope.Global;
}

public sealed class SymbolTable
{
    private static readonly string[] _builtins = ["len", "first", "last", "push", "print"];

    public SymbolTable? Outer { get; }
    private Dictionary<string, Symbol> _store;
    public int NumDefinitions { get; private set; }
    public List<Symbol> FreeSymbols { get; }

    public SymbolTable()
    {
        Outer = null;
        _store = new();
        NumDefinitions = 0;
        FreeSymbols = new();
    }

    public SymbolTable(SymbolTable outer)
    {
        Outer = outer;
        _store = new();
        NumDefinitions = 0;
        FreeSymbols = new();
    }

    public Symbol Define(string name)
    {
        SymbolScope scope;

        if (Outer is not null)
        {
            scope = SymbolScope.Local;
        }
        else
        {
            scope = SymbolScope.Global;
        }

        var symbol = new Symbol
        {
            Index = NumDefinitions,
            Name = name,
            Scope = scope,
        };

        _store[name] = symbol;
        NumDefinitions += 1;

        return symbol;
    }

    public Symbol? Resolve(string name)
    {
        if (!_store.TryGetValue(name, out var obj) && Outer is not null)
        {
            var otherObj = Outer.Resolve(name);

            if (otherObj is null) return otherObj;

            if (otherObj.Scope is SymbolScope.Global or SymbolScope.Builtin) return otherObj;

            var free = DefineFree(otherObj);
            return free;
        }

        return obj;
    }

    private Symbol? DefineFree(Symbol original)
    {
        FreeSymbols.Add(original);

        var symbol = new Symbol
        {
            Name = original.Name,
            Index = FreeSymbols.Count - 1,
            Scope = SymbolScope.Free,
        };

        _store.Add(original.Name, symbol);

        return symbol;
    }

    private Symbol? DefineBuiltin(int index, string name)
    {
        var symbol = new Symbol
        {
            Name = name,
            Index = index,
            Scope = SymbolScope.Builtin,
        };

        _store.Add(name, symbol);
        return _store[name];
    }

    public void DefineBuiltins()
    {
        for (var i = 0; i < _builtins.Length; i++)
        {
            DefineBuiltin(i, _builtins[i]);
        }
    }

    public static string? GetBuiltin(int index)
    {
        return index < _builtins.Length ? _builtins[index] : null;
    }

    public Symbol? DefineFunctionName(string name)
    {
        var symbol = new Symbol
        {
            Name = name,
            Index = 0,
            Scope = SymbolScope.Function,
        };

        _store.Add(name, symbol);
        return _store[name];
    }
}