namespace MonkeyLang.Compiler.Tests;

public sealed class SymbolTableTests
{
    [Test]
    public void TestDefine()
    {
        var global = new SymbolTable();
        var firstLocal = new SymbolTable(global);
        var secondLocal = new SymbolTable(firstLocal);

        using var assertions = Assert.EnterMultipleScope();
        Assert.That(global.Define("a"), Is.EqualTo(ExpectedSymbol("a", SymbolScope.Global, 0)));
        Assert.That(global.Define("b"), Is.EqualTo(ExpectedSymbol("b", SymbolScope.Global, 1)));
        Assert.That(firstLocal.Define("c"), Is.EqualTo(ExpectedSymbol("c", SymbolScope.Local, 0)));
        Assert.That(firstLocal.Define("d"), Is.EqualTo(ExpectedSymbol("d", SymbolScope.Local, 1)));
        Assert.That(secondLocal.Define("e"), Is.EqualTo(ExpectedSymbol("e", SymbolScope.Local, 0)));
        Assert.That(secondLocal.Define("f"), Is.EqualTo(ExpectedSymbol("f", SymbolScope.Local, 1)));
    }

    [Test]
    public void TestResolveGlobal()
    {
        var global = new SymbolTable();
        global.Define("a");
        global.Define("b");

        AssertResolves(global,
            ExpectedSymbol("a", SymbolScope.Global, 0),
            ExpectedSymbol("b", SymbolScope.Global, 1));
    }

    [Test]
    public void TestResolveLocal()
    {
        var global = new SymbolTable();
        global.Define("a");
        global.Define("b");

        var local = new SymbolTable(global);
        local.Define("c");
        local.Define("d");

        AssertResolves(local,
            ExpectedSymbol("a", SymbolScope.Global, 0),
            ExpectedSymbol("b", SymbolScope.Global, 1),
            ExpectedSymbol("c", SymbolScope.Local, 0),
            ExpectedSymbol("d", SymbolScope.Local, 1));
    }

    [Test]
    public void TestResolveNestedLocal()
    {
        var global = new SymbolTable();
        global.Define("a");
        global.Define("b");

        var firstLocal = new SymbolTable(global);
        firstLocal.Define("c");
        firstLocal.Define("d");

        var secondLocal = new SymbolTable(firstLocal);
        secondLocal.Define("e");
        secondLocal.Define("f");

        using var assertions = Assert.EnterMultipleScope();
        AssertResolves(firstLocal,
            ExpectedSymbol("a", SymbolScope.Global, 0),
            ExpectedSymbol("b", SymbolScope.Global, 1),
            ExpectedSymbol("c", SymbolScope.Local, 0),
            ExpectedSymbol("d", SymbolScope.Local, 1));
        AssertResolves(secondLocal,
            ExpectedSymbol("a", SymbolScope.Global, 0),
            ExpectedSymbol("b", SymbolScope.Global, 1),
            ExpectedSymbol("e", SymbolScope.Local, 0),
            ExpectedSymbol("f", SymbolScope.Local, 1));
    }

    [Test]
    public void TestDefineResolveBuiltins()
    {
        var global = new SymbolTable();
        global.DefineBuiltins();
        var firstLocal = new SymbolTable(global);
        var secondLocal = new SymbolTable(firstLocal);

        Symbol[] expected =
        [
            ExpectedSymbol("len", SymbolScope.Builtin, 0),
            ExpectedSymbol("first", SymbolScope.Builtin, 1),
            ExpectedSymbol("last", SymbolScope.Builtin, 2),
            ExpectedSymbol("push", SymbolScope.Builtin, 3),
            ExpectedSymbol("print", SymbolScope.Builtin, 4),
        ];

        using var assertions = Assert.EnterMultipleScope();
        AssertResolves(global, expected);
        AssertResolves(firstLocal, expected);
        AssertResolves(secondLocal, expected);
    }

    [Test]
    public void TestResolveFree()
    {
        var global = new SymbolTable();
        global.Define("a");
        global.Define("b");

        var firstLocal = new SymbolTable(global);
        firstLocal.Define("c");
        firstLocal.Define("d");

        var secondLocal = new SymbolTable(firstLocal);
        secondLocal.Define("e");
        secondLocal.Define("f");

        var c = ExpectedSymbol("c", SymbolScope.Local, 0);
        var d = ExpectedSymbol("d", SymbolScope.Local, 1);
        Symbol[] expectedFreeSymbols = [c, d];

        using var assertions = Assert.EnterMultipleScope();
        AssertResolves(firstLocal,
            ExpectedSymbol("a", SymbolScope.Global, 0),
            ExpectedSymbol("b", SymbolScope.Global, 1), c, d);
        Assert.That(firstLocal.FreeSymbols, Is.Empty);

        AssertResolves(secondLocal,
            ExpectedSymbol("a", SymbolScope.Global, 0),
            ExpectedSymbol("b", SymbolScope.Global, 1),
            ExpectedSymbol("c", SymbolScope.Free, 0),
            ExpectedSymbol("d", SymbolScope.Free, 1),
            ExpectedSymbol("e", SymbolScope.Local, 0),
            ExpectedSymbol("f", SymbolScope.Local, 1));
        Assert.That(secondLocal.FreeSymbols, Is.EqualTo(expectedFreeSymbols));
    }

    [Test]
    public void TestResolveUnresolvableFree()
    {
        var global = new SymbolTable();
        global.Define("a");

        var firstLocal = new SymbolTable(global);
        firstLocal.Define("c");

        var secondLocal = new SymbolTable(firstLocal);
        secondLocal.Define("e");
        secondLocal.Define("f");

        using var assertions = Assert.EnterMultipleScope();
        AssertResolves(secondLocal,
            ExpectedSymbol("a", SymbolScope.Global, 0),
            ExpectedSymbol("c", SymbolScope.Free, 0),
            ExpectedSymbol("e", SymbolScope.Local, 0),
            ExpectedSymbol("f", SymbolScope.Local, 1));
        Assert.That(secondLocal.Resolve("b"), Is.Null);
        Assert.That(secondLocal.Resolve("d"), Is.Null);
    }

    [Test]
    public void TestDefineAndResolveFunctionName()
    {
        var global = new SymbolTable();
        global.DefineFunctionName("a");

        AssertResolves(global, ExpectedSymbol("a", SymbolScope.Function, 0));
    }

    [Test]
    public void TestShadowingFunctionName()
    {
        var global = new SymbolTable();
        global.DefineFunctionName("a");
        global.Define("a");

        AssertResolves(global, ExpectedSymbol("a", SymbolScope.Global, 0));
    }

    private static void AssertResolves(SymbolTable table, params Symbol[] expectedSymbols)
    {
        using var assertions = Assert.EnterMultipleScope();
        foreach (var expected in expectedSymbols)
        {
            Assert.That(table.Resolve(expected.Name), Is.EqualTo(expected), $"Resolving '{expected.Name}'");
        }
    }

    private static Symbol ExpectedSymbol(string name, SymbolScope scope, int index) => new()
    {
        Name = name,
        Scope = scope,
        Index = index,
    };
}
