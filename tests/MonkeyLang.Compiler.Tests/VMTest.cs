using MonkeyLang.Compiler.Runtime;
using MonkeyLang.Core.Lexing;
using MonkeyLang.Core.Parsing;

namespace MonkeyLang.Compiler.Tests;

public sealed class VMTest
{
    private static IEnumerable<TestCaseData> ValueCases()
    {
        yield return Case("IntegerArithmetic", "1", 1);
        yield return Case("IntegerArithmetic", "2", 2);
        yield return Case("IntegerArithmetic", "1 + 2", 3);
        yield return Case("IntegerArithmetic", "1 - 2", -1);
        yield return Case("IntegerArithmetic", "1 * 2", 2);
        yield return Case("IntegerArithmetic", "4 / 2", 2);
        yield return Case("IntegerArithmetic", "50 / 2 * 2 + 10 - 5", 55);
        yield return Case("IntegerArithmetic", "5 + 5 + 5 + 5 - 10", 10);
        yield return Case("IntegerArithmetic", "2 * 2 * 2 * 2 * 2", 32);
        yield return Case("IntegerArithmetic", "5 * 2 + 10", 20);
        yield return Case("IntegerArithmetic", "5 + 2 * 10", 25);
        yield return Case("IntegerArithmetic", "5 * (2 + 10)", 60);
        yield return Case("IntegerArithmetic", "-5", -5);
        yield return Case("IntegerArithmetic", "-10", -10);
        yield return Case("IntegerArithmetic", "-50 + 100 + -50", 0);
        yield return Case("IntegerArithmetic", "(5 + 10 * 2 + 15 / 3) * 2 + -10", 50);

        yield return Case("BooleanExpressions", "true", true);
        yield return Case("BooleanExpressions", "false", false);
        yield return Case("BooleanExpressions", "1 < 2", true);
        yield return Case("BooleanExpressions", "1 > 2", false);
        yield return Case("BooleanExpressions", "1 < 1", false);
        yield return Case("BooleanExpressions", "1 > 1", false);
        yield return Case("BooleanExpressions", "1 == 1", true);
        yield return Case("BooleanExpressions", "1 != 1", false);
        yield return Case("BooleanExpressions", "1 == 2", false);
        yield return Case("BooleanExpressions", "1 != 2", true);
        yield return Case("BooleanExpressions", "true == true", true);
        yield return Case("BooleanExpressions", "false == false", true);
        yield return Case("BooleanExpressions", "true == false", false);
        yield return Case("BooleanExpressions", "true != false", true);
        yield return Case("BooleanExpressions", "false != true", true);
        yield return Case("BooleanExpressions", "(1 < 2) == true", true);
        yield return Case("BooleanExpressions", "(1 < 2) == false", false);
        yield return Case("BooleanExpressions", "(1 > 2) == true", false);
        yield return Case("BooleanExpressions", "(1 > 2) == false", true);
        yield return Case("BooleanExpressions", "!true", false);
        yield return Case("BooleanExpressions", "!false", true);
        yield return Case("BooleanExpressions", "!5", false);
        yield return Case("BooleanExpressions", "!!true", true);
        yield return Case("BooleanExpressions", "!!false", false);
        yield return Case("BooleanExpressions", "!!5", true);
        yield return Case("BooleanExpressions", "!(if (false) { 5; })", true);

        yield return Case("Conditionals", "if (true) { 10 }", 10);
        yield return Case("Conditionals", "if (true) { 10 } else { 20 }", 10);
        yield return Case("Conditionals", "if (false) { 10 } else { 20 }", 20);
        yield return Case("Conditionals", "if (1) { 10 }", 10);
        yield return Case("Conditionals", "if (1 < 2) { 10 }", 10);
        yield return Case("Conditionals", "if (1 < 2) { 10 } else { 20 }", 10);
        yield return Case("Conditionals", "if (1 > 2) { 10 } else { 20 }", 20);
        yield return Case("Conditionals", "if (1 > 2) { 10 }", null);
        yield return Case("Conditionals", "if (false) { 10 }", null);
        yield return Case("Conditionals", "if ((if (false) { 10 })) { 10 } else { 20 }", 20);

        yield return Case("GlobalLetStatements", "let one = 1; one", 1);
        yield return Case("GlobalLetStatements", "let one = 1; let two = 2; one + two", 3);
        yield return Case("GlobalLetStatements", "let one = 1; let two = one + one; one + two", 3);

        yield return Case("VariableReassignment", "let x = 100; x = 200; x;", 200);
        yield return Case("VariableReassignment", "let x = 10; x = x + 5; x;", 15);
        yield return Case("VariableReassignment", "let a = 1; let b = 2; a = b; a;", 2);
        yield return Case("VariableReassignment", "let x = 5; let y = 10; x = y; y = 20; x + y;", 30);
        yield return Case("VariableReassignment",
            "let counter = 0; counter = counter + 1; counter = counter + 1; counter;", 2);

        yield return Case("StringExpressions", """ "monkey" """, "monkey");
        yield return Case("StringExpressions", """ "mon" + "key" """, "monkey");
        yield return Case("StringExpressions", """ "mon" + "key" + "banana" """, "monkeybanana");

        yield return Case("ArrayLiterals", "[]", Array.Empty<object>());
        yield return Case("ArrayLiterals", "[1,2,3]", new object[] { 1, 2, 3 });
        yield return Case("ArrayLiterals", "[1 + 2, 3 * 4, 5 + 6]", new object[] { 3, 12, 11 });

        yield return Case("HashLiterals", "{}", new Dictionary<int, object>());
        yield return Case("HashLiterals", "{1: 2, 2: 3}", new Dictionary<int, object> { [1] = 2, [2] = 3 });
        yield return Case("HashLiterals", "{1 + 1: 2 * 2, 3 + 3: 4 * 4}",
            new Dictionary<int, object> { [2] = 4, [6] = 16 });

        yield return Case("IndexExpressions", "[1, 2, 3][1]", 2);
        yield return Case("IndexExpressions", "[1, 2, 3][0 + 2]", 3);
        yield return Case("IndexExpressions", "[[1, 1, 1]][0][0]", 1);
        yield return Case("IndexExpressions", "[][0]", null);
        yield return Case("IndexExpressions", "[1, 2, 3][99]", null);
        yield return Case("IndexExpressions", "[1][-1]", null);
        yield return Case("IndexExpressions", "{1: 1, 2: 2}[1]", 1);
        yield return Case("IndexExpressions", "{1: 1, 2: 2}[2]", 2);
        yield return Case("IndexExpressions", "{1: 1}[0]", null);
        yield return Case("IndexExpressions", "{}[0]", null);

        yield return Case("CallingFunctionsWithoutArguments",
            """
            let fivePlusTen = function() {5 + 10;};
            fivePlusTen();
            """, 15);
        yield return Case("CallingFunctionsWithoutArguments",
            """
            let one = function() { 1; };
            let two = function() { 2; };
            one() + two()
            """, 3);
        yield return Case("CallingFunctionsWithoutArguments",
            """
            let a = function() { 1 };
            let b = function() { a() + 1 };
            let c = function() { b() + 1 };
            c()
            """, 3);

        yield return Case("FunctionsWithReturnStatement",
            """
            let earlyExit = function() { return 99; 100; };
            earlyExit();
            """, 99);
        yield return Case("FunctionsWithReturnStatement",
            """
            let earlyExit = function() { return 99; return 100; };
            earlyExit();
            """, 99);

        yield return Case("FunctionsWithoutReturnValue",
            """
            let noReturn = function() { };
            noReturn();
            """, null);
        yield return Case("FunctionsWithoutReturnValue",
            """
            let noReturn = function() { };
            let noReturnTwo = function() { noReturn(); };
            noReturn();
            noReturnTwo();
            """, null);

        yield return Case("FirstClassFunctions",
            """
            let returnsOne = function() { 1; };
            let returnsOneReturner = function() { returnsOne; };
            returnsOneReturner()();
            """, 1);
        yield return Case("FirstClassFunctions",
            """
            let returnsOneReturner = function() {
                let returnsOne = function() { 1; };
                returnsOne;
            };
            returnsOneReturner()();
            """, 1);

        yield return Case("CallingFunctionsWithBindings",
            """
            let one = function() { let one = 1; one };
            one();
            """, 1);
        yield return Case("CallingFunctionsWithBindings",
            """
            let oneAndTwo = function() { let one = 1; let two = 2; one + two; };
            oneAndTwo();
            """, 3);
        yield return Case("CallingFunctionsWithBindings",
            """
            let oneAndTwo = function() { let one = 1; let two = 2; one + two; };
            let threeAndFour = function() { let three = 3; let four = 4; three + four; };
            oneAndTwo() + threeAndFour();
            """, 10);
        yield return Case("CallingFunctionsWithBindings",
            """
            let firstFoobar = function() { let foobar = 50; foobar; };
            let secondFoobar = function() { let foobar = 100; foobar; };
            firstFoobar() + secondFoobar();
            """, 150);
        yield return Case("CallingFunctionsWithBindings",
            """
            let globalSeed = 50;
            let minusOne = function() {
                let num = 1;
                globalSeed - num;
            }
            let minusTwo = function() {
                let num = 2;
                globalSeed - num;
            }
            minusOne() + minusTwo();
            """, 97);

        yield return Case("CallingFunctionsWithArgumentsAndBindings",
            """
            let identity = function(a) { a; };
            identity(4);
            """, 4);
        yield return Case("CallingFunctionsWithArgumentsAndBindings",
            """
            let sum = function(a, b) { a + b; };
            sum(1, 2);
            """, 3);
        yield return Case("CallingFunctionsWithArgumentsAndBindings",
            """
            let sum = function(a, b) {
                let c = a + b;
                c;
            };
            sum(1, 2);
            """, 3);
        yield return Case("CallingFunctionsWithArgumentsAndBindings",
            """
            let sum = function(a, b) {
                let c = a + b;
                c;
            };
            sum(1, 2) + sum(3, 4);
            """, 10);
        yield return Case("CallingFunctionsWithArgumentsAndBindings",
            """
            let sum = function(a, b) {
                let c = a + b;
                c;
            };
            let outer = function() {
                sum(1, 2) + sum(3, 4);
            };
            outer();
            """, 10);
        yield return Case("CallingFunctionsWithArgumentsAndBindings",
            """
            let globalNum = 10;
            let sum = function(a, b) {
                let c = a + b;
                c + globalNum;
            };
            let outer = function() {
                sum(1, 2) + sum(3, 4) + globalNum;
            };
            outer() + globalNum;
            """, 50);

        yield return Case("BuiltinFunctions", """len("")""", 0);
        yield return Case("BuiltinFunctions", """len("four")""", 4);
        yield return Case("BuiltinFunctions", """len("hello world")""", 11);
        yield return Case("BuiltinFunctions", "len(1)", new WrongNumberOfArgs("Got: IntegerValue, want: 0"));
        yield return Case("BuiltinFunctions", """len("one", "two")""", new WrongNumberOfArgs("Got: 2, want: 1"));
        yield return Case("BuiltinFunctions", "len([1, 2, 3])", 3);
        yield return Case("BuiltinFunctions", "len([])", 0);
        yield return Case("BuiltinFunctions", """push("hello", "world!")""", null);
        yield return Case("BuiltinFunctions", "first([1, 2, 3])", 1);
        yield return Case("BuiltinFunctions", "first([])", null);
        yield return Case("BuiltinFunctions", "first(1)", null);
        yield return Case("BuiltinFunctions", "last([1, 2, 3])", 3);
        yield return Case("BuiltinFunctions", "last([])", null);
        yield return Case("BuiltinFunctions", "last(1)", null);
        yield return Case("BuiltinFunctions", "push([], 1)", new object[] { 1 });
        yield return Case("BuiltinFunctions", "push(1, 1)", null);

        yield return Case("Closures",
            """
            let newClosure = function(a) {
                function() { a; };
            };
            let closure = newClosure(99);
            closure();
            """, 99);
        yield return Case("Closures",
            """
            let newAdder = function(a, b) {
                let c = a + b;
                function(d) { c + d };
            };
            let adder = newAdder(1, 2);
            adder(8);
            """, 11);
        yield return Case("Closures",
            """
            let newAdderOuter = function(a, b) {
                let c = a + b;
                function(d) {
                    let e = d + c;
                    function(f) { e + f; };
                };
            };
            let newAdderInner = newAdderOuter(1, 2)
            let adder = newAdderInner(3);
            adder(8);
            """, 14);
        yield return Case("Closures",
            """
            let a = 1;
            let newAdderOuter = function(b) {
                function(c) {
                    function(d) { a + b + c + d };
                };
            };
            let newAdderInner = newAdderOuter(2)
            let adder = newAdderInner(3);
            adder(8);
            """, 14);
        yield return Case("Closures",
            """
            let newClosure = function(a, b) {
                let one = function() { a; };
                let two = function() { b; };
                function() { one() + two(); };
            };
            let closure = newClosure(9, 90);
            closure();
            """, 99);

        yield return Case("RecursiveClosures",
            """
            let countDown = function(x) {
                if (x == 0) {
                    return 0;
                } else {
                    countDown(x - 1);
                }
            };
            countDown(1);
            """, 0);
        yield return Case("RecursiveClosures",
            """
            let countDown = function(x) {
                if (x == 0) {
                    return 0;
                } else {
                    countDown(x - 1);
                }
            };
            let wrapper = function() {
                countDown(1);
            };
            wrapper();
            """, 0);
        yield return Case("RecursiveClosures",
            """
            let wrapper = function() {
                let countDown = function(x) {
                    if (x == 0) {
                        return 0;
                    } else {
                        countDown(x - 1);
                    }
                };
                countDown(1);
            };
            wrapper();
            """, 0);
    }

    [TestCaseSource(nameof(ValueCases))]
    public void Run(string input, object? expected)
    {
        var vm = CreateVM(input);
        var result = vm.Run();

        Assert.That(result.Value, Is.TypeOf<Success>(), "VM run result");

        var actual = vm.GetRunResult;
        Assert.That(actual, Is.Not.Null, "VM left no result on the stack");
        AssertValue(expected, actual!.Value, "VM result");
    }

    [TestCase("function() { 1; }(1);")]
    [TestCase("function(a) { a; }();")]
    [TestCase("function(a, b) { a + b; }(1);")]
    public void CallingFunctionsWithWrongArguments(string input)
    {
        var vm = CreateVM(input);
        var result = vm.Run();

        Assert.That(result.Value, Is.EqualTo(new Err<VMError>(VMError.WrongNumberOfArgs)));
    }

    private static VM CreateVM(string input)
    {
        var parser = new Parser(new Lexer(input));
        var program = parser.ParseProgram();
        Assert.That(parser.Errors, Is.Empty, "Parser errors");

        var compiler = new MonkeyCompiler();
        var result = compiler.Compile(program);
        Assert.That(result.Value, Is.TypeOf<Success>(), "Compilation result");

        return new VM(compiler.GetBytecode());
    }

    private static void AssertValue(object? expected, RuntimeValue actual, string context)
    {
        switch (expected)
        {
            case object[] items:
                Assert.That(actual.Value, Is.TypeOf<ArrayValue>(), context);
                var elements = ((ArrayValue)actual.Value!).Elements;
                Assert.That(elements, Has.Length.EqualTo(items.Length), context);
                for (var index = 0; index < items.Length; index++)
                {
                    AssertValue(items[index], elements[index], $"{context}, element {index}");
                }
                break;

            case Dictionary<int, object> pairs:
                Assert.That(actual.Value, Is.TypeOf<HashObjectValue>(), context);
                var actualPairs = ((HashObjectValue)actual.Value!).Pairs;
                Assert.That(actualPairs, Has.Count.EqualTo(pairs.Count), context);
                foreach (var (key, value) in pairs)
                {
                    var hashKey = new IntegerValue { Value = key }.HashKey();
                    Assert.That(actualPairs.Keys, Does.Contain(hashKey), $"{context}, missing key {key}");
                    AssertValue(value, actualPairs[hashKey].Value, $"{context}, key {key}");
                }
                break;

            case WrongNumberOfArgs error:
                Assert.That(actual.Value, Is.TypeOf<InternalErrorValue>(), context);
                Assert.That(((InternalErrorValue)actual.Value!).message.Value, Is.EqualTo(error), context);
                break;

            default:
                object expectedValue = expected switch
                {
                    int value => new IntegerValue { Value = value },
                    bool value => new BooleanValue { Value = value },
                    string value => new StringValue { Value = value },
                    null => new NullValue(),
                    _ => throw new ArgumentException("Unsupported expected VM value type.", nameof(expected)),
                };
                Assert.That(actual.Value, Is.EqualTo(expectedValue), context);
                break;
        }
    }

    private static TestCaseData Case(string group, string input, object? expected)
    {
        var name = string.Join(' ', input.Split('\n', StringSplitOptions.TrimEntries));
        return new TestCaseData(input, expected).SetName($"{group}({name})");
    }
}
