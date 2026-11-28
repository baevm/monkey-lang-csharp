using MonkeyLang.Compiler.Runtime;
using MonkeyLang.Core.Lexing;
using MonkeyLang.Core.Parsing;
using NUnit.Framework.Constraints;
using static MonkeyLang.Compiler.Opcode;

namespace MonkeyLang.Compiler.Tests;

public sealed class CompilerTest
{
    private static IEnumerable<TestCaseData> CompileCases()
    {
        yield return Case("IntegerArithmetic",
            "1; 2",
            [1, 2],
            Make(OpConstant, 0),
            Make(OpPop),
            Make(OpConstant, 1),
            Make(OpPop));

        yield return Case("IntegerArithmetic",
            "1 + 2",
            [1, 2],
            Make(OpConstant, 0),
            Make(OpConstant, 1),
            Make(OpAdd),
            Make(OpPop));

        yield return Case("IntegerArithmetic",
            "1 - 2",
            [1, 2],
            Make(OpConstant, 0),
            Make(OpConstant, 1),
            Make(OpSub),
            Make(OpPop));

        yield return Case("IntegerArithmetic",
            "1 * 2",
            [1, 2],
            Make(OpConstant, 0),
            Make(OpConstant, 1),
            Make(OpMul),
            Make(OpPop));

        yield return Case("IntegerArithmetic",
            "2 / 1",
            [2, 1],
            Make(OpConstant, 0),
            Make(OpConstant, 1),
            Make(OpDiv),
            Make(OpPop));

        yield return Case("IntegerArithmetic",
            "-1",
            [1],
            Make(OpConstant, 0),
            Make(OpMinus),
            Make(OpPop));

        yield return Case("BooleanExpression",
            "true",
            [],
            Make(OpTrue),
            Make(OpPop));

        yield return Case("BooleanExpression",
            "false",
            [],
            Make(OpFalse),
            Make(OpPop));

        yield return Case("BooleanExpression",
            "1 > 2",
            [1, 2],
            Make(OpConstant, 0),
            Make(OpConstant, 1),
            Make(OpGreaterThan),
            Make(OpPop));

        yield return Case("BooleanExpression",
            "1 < 2",
            [2, 1],
            Make(OpConstant, 0),
            Make(OpConstant, 1),
            Make(OpGreaterThan),
            Make(OpPop));

        yield return Case("BooleanExpression",
            "1 == 2",
            [1, 2],
            Make(OpConstant, 0),
            Make(OpConstant, 1),
            Make(OpEqual),
            Make(OpPop));

        yield return Case("BooleanExpression",
            "1 != 2",
            [1, 2],
            Make(OpConstant, 0),
            Make(OpConstant, 1),
            Make(OpNotEqual),
            Make(OpPop));

        yield return Case("BooleanExpression",
            "true == false",
            [],
            Make(OpTrue),
            Make(OpFalse),
            Make(OpEqual),
            Make(OpPop));

        yield return Case("BooleanExpression",
            "true != false",
            [],
            Make(OpTrue),
            Make(OpFalse),
            Make(OpNotEqual),
            Make(OpPop));

        yield return Case("BooleanExpression",
            "!true",
            [],
            Make(OpTrue),
            Make(OpBang),
            Make(OpPop));

        yield return Case("Conditionals",
            "if (true) { 10 } else { 20 }; 3333;",
            [10, 20, 3333],
            Make(OpTrue),
            Make(OpJumpNotTruthy, 10),
            Make(OpConstant, 0),
            Make(OpJump, 13),
            Make(OpConstant, 1),
            Make(OpPop),
            Make(OpConstant, 2),
            Make(OpPop));

        yield return Case("Conditionals",
            "if (true) { 10 }; 3333;",
            [10, 3333],
            Make(OpTrue),
            Make(OpJumpNotTruthy, 10),
            Make(OpConstant, 0),
            Make(OpJump, 11),
            Make(OpNull),
            Make(OpPop),
            Make(OpConstant, 1),
            Make(OpPop));

        yield return Case("GlobalLetStatements",
            """
            let one = 1;
            let two = 2;
            """,
            [1, 2],
            Make(OpConstant, 0),
            Make(OpSetGlobal, 0),
            Make(OpConstant, 1),
            Make(OpSetGlobal, 1));

        yield return Case("GlobalLetStatements",
            """
            let one = 1;
            one;
            """,
            [1],
            Make(OpConstant, 0),
            Make(OpSetGlobal, 0),
            Make(OpGetGlobal, 0),
            Make(OpPop));

        yield return Case("GlobalLetStatements",
            """
            let one = 1;
            let two = one;
            two;
            """,
            [1],
            Make(OpConstant, 0),
            Make(OpSetGlobal, 0),
            Make(OpGetGlobal, 0),
            Make(OpSetGlobal, 1),
            Make(OpGetGlobal, 1),
            Make(OpPop));

        yield return Case("VariableReassignment",
            """
            let x = 100;
            x = 200;
            x;
            """,
            [100, 200],
            Make(OpConstant, 0),
            Make(OpSetGlobal, 0),
            Make(OpConstant, 1),
            Make(OpSetGlobal, 0),
            Make(OpPop),
            Make(OpGetGlobal, 0),
            Make(OpPop));

        yield return Case("LetStatementScopes",
            """
            let num = 55;
            function() { num }
            """,
            [
                55,
                Assemble(
                    Make(OpGetGlobal, 0),
                    Make(OpReturnValue)),
            ],
            Make(OpConstant, 0),
            Make(OpSetGlobal, 0),
            Make(OpClosure, 1, 0),
            Make(OpPop));

        yield return Case("LetStatementScopes",
            """
            function() {
                let num = 55;
                num
            }
            """,
            [
                55,
                Assemble(
                    Make(OpConstant, 0),
                    Make(OpSetLocal, 0),
                    Make(OpGetLocal, 0),
                    Make(OpReturnValue)),
            ],
            Make(OpClosure, 1, 0),
            Make(OpPop));

        yield return Case("LetStatementScopes",
            """
            function() {
                let a = 55;
                let b = 77;
                a + b
            }
            """,
            [
                55,
                77,
                Assemble(
                    Make(OpConstant, 0),
                    Make(OpSetLocal, 0),
                    Make(OpConstant, 1),
                    Make(OpSetLocal, 1),
                    Make(OpGetLocal, 0),
                    Make(OpGetLocal, 1),
                    Make(OpAdd),
                    Make(OpReturnValue)),
            ],
            Make(OpClosure, 2, 0),
            Make(OpPop));

        yield return Case("StringExpressions",
            "\"monkey\"",
            ["monkey"],
            Make(OpConstant, 0),
            Make(OpPop));

        yield return Case("StringExpressions",
            "\"mon\" + \"key\"",
            ["mon", "key"],
            Make(OpConstant, 0),
            Make(OpConstant, 1),
            Make(OpAdd),
            Make(OpPop));

        yield return Case("ArrayLiterals",
            "[]",
            [],
            Make(OpArray, 0),
            Make(OpPop));

        yield return Case("ArrayLiterals",
            "[1,2,3]",
            [1, 2, 3],
            Make(OpConstant, 0),
            Make(OpConstant, 1),
            Make(OpConstant, 2),
            Make(OpArray, 3),
            Make(OpPop));

        yield return Case("ArrayLiterals",
            "[1 + 2, 3 - 4, 5 * 6]",
            [1, 2, 3, 4, 5, 6],
            Make(OpConstant, 0),
            Make(OpConstant, 1),
            Make(OpAdd),
            Make(OpConstant, 2),
            Make(OpConstant, 3),
            Make(OpSub),
            Make(OpConstant, 4),
            Make(OpConstant, 5),
            Make(OpMul),
            Make(OpArray, 3),
            Make(OpPop));

        yield return Case("HashLiterals",
            "{}",
            [],
            Make(OpHash, 0),
            Make(OpPop));

        yield return Case("HashLiterals",
            "{1: 2, 3: 4, 5: 6}",
            [1, 2, 3, 4, 5, 6],
            Make(OpConstant, 0),
            Make(OpConstant, 1),
            Make(OpConstant, 2),
            Make(OpConstant, 3),
            Make(OpConstant, 4),
            Make(OpConstant, 5),
            Make(OpHash, 6),
            Make(OpPop));

        yield return Case("HashLiterals",
            "{1: 2 + 3, 4: 5 * 6}",
            [1, 2, 3, 4, 5, 6],
            Make(OpConstant, 0),
            Make(OpConstant, 1),
            Make(OpConstant, 2),
            Make(OpAdd),
            Make(OpConstant, 3),
            Make(OpConstant, 4),
            Make(OpConstant, 5),
            Make(OpMul),
            Make(OpHash, 4),
            Make(OpPop));

        yield return Case("IndexExpressions",
            "[1, 2, 3][1 + 1]",
            [1, 2, 3, 1, 1],
            Make(OpConstant, 0),
            Make(OpConstant, 1),
            Make(OpConstant, 2),
            Make(OpArray, 3),
            Make(OpConstant, 3),
            Make(OpConstant, 4),
            Make(OpAdd),
            Make(OpIndex),
            Make(OpPop));

        yield return Case("IndexExpressions",
            "{1: 2}[2 - 1]",
            [1, 2, 2, 1],
            Make(OpConstant, 0),
            Make(OpConstant, 1),
            Make(OpHash, 2),
            Make(OpConstant, 2),
            Make(OpConstant, 3),
            Make(OpSub),
            Make(OpIndex),
            Make(OpPop));

        yield return Case("Functions",
            "function() { return 5 + 10 }",
            [
                5,
                10,
                Assemble(
                    Make(OpConstant, 0),
                    Make(OpConstant, 1),
                    Make(OpAdd),
                    Make(OpReturnValue)),
            ],
            Make(OpClosure, 2, 0),
            Make(OpPop));

        yield return Case("Functions",
            "function() { 5 + 10 }",
            [
                5,
                10,
                Assemble(
                    Make(OpConstant, 0),
                    Make(OpConstant, 1),
                    Make(OpAdd),
                    Make(OpReturnValue)),
            ],
            Make(OpClosure, 2, 0),
            Make(OpPop));

        yield return Case("Functions",
            "function() { 1; 2 }",
            [
                1,
                2,
                Assemble(
                    Make(OpConstant, 0),
                    Make(OpPop),
                    Make(OpConstant, 1),
                    Make(OpReturnValue)),
            ],
            Make(OpClosure, 2, 0),
            Make(OpPop));

        yield return Case("Functions",
            "function() {}",
            [
                Assemble(
                    Make(OpReturn)),
            ],
            Make(OpClosure, 0, 0),
            Make(OpPop));

        yield return Case("FunctionCalls",
            "function() { 24 }();",
            [
                24,
                Assemble(
                    Make(OpConstant, 0),
                    Make(OpReturnValue)),
            ],
            Make(OpClosure, 1, 0),
            Make(OpCall, 0),
            Make(OpPop));

        yield return Case("FunctionCalls",
            "let noArg = function() { 24 }; noArg();",
            [
                24,
                Assemble(
                    Make(OpConstant, 0),
                    Make(OpReturnValue)),
            ],
            Make(OpClosure, 1, 0),
            Make(OpSetGlobal, 0),
            Make(OpGetGlobal, 0),
            Make(OpCall, 0),
            Make(OpPop));

        yield return Case("FunctionCalls",
            """
            let oneArg = function(a) { a };
            oneArg(24);
            """,
            [
                Assemble(
                    Make(OpGetLocal, 0),
                    Make(OpReturnValue)),
                24,
            ],
            Make(OpClosure, 0, 0),
            Make(OpSetGlobal, 0),
            Make(OpGetGlobal, 0),
            Make(OpConstant, 1),
            Make(OpCall, 1),
            Make(OpPop));

        yield return Case("FunctionCalls",
            """
            let manyArg = function(a, b, c) {a; b; c };
            manyArg(24, 25, 26);
            """,
            [
                Assemble(
                    Make(OpGetLocal, 0),
                    Make(OpPop),
                    Make(OpGetLocal, 1),
                    Make(OpPop),
                    Make(OpGetLocal, 2),
                    Make(OpReturnValue)),
                24,
                25,
                26,
            ],
            Make(OpClosure, 0, 0),
            Make(OpSetGlobal, 0),
            Make(OpGetGlobal, 0),
            Make(OpConstant, 1),
            Make(OpConstant, 2),
            Make(OpConstant, 3),
            Make(OpCall, 3),
            Make(OpPop));

        yield return Case("Builtins",
            """
            len([]);
            push([], 1);
            """,
            [1],
            Make(OpGetBuiltin, 0),
            Make(OpArray, 0),
            Make(OpCall, 1),
            Make(OpPop),
            Make(OpGetBuiltin, 3),
            Make(OpArray, 0),
            Make(OpConstant, 0),
            Make(OpCall, 2),
            Make(OpPop));

        yield return Case("Builtins",
            """
            function() { len([]) };
            """,
            [
                Assemble(
                    Make(OpGetBuiltin, 0),
                    Make(OpArray, 0),
                    Make(OpCall, 1),
                    Make(OpReturnValue)),
            ],
            Make(OpClosure, 0, 0),
            Make(OpPop));

        yield return Case("Closures",
            """
            function(a) {
                function(b) {
                    a + b
                }
            }
            """,
            [
                Assemble(
                    Make(OpGetFree, 0),
                    Make(OpGetLocal, 0),
                    Make(OpAdd),
                    Make(OpReturnValue)),
                Assemble(
                    Make(OpGetLocal, 0),
                    Make(OpClosure, 0, 1),
                    Make(OpReturnValue)),
            ],
            Make(OpClosure, 1, 0),
            Make(OpPop));

        yield return Case("Closures",
            """
            function(a) {
                function(b) {
                    function(c) {
                        a + b + c
                    }
                }
            }
            """,
            [
                Assemble(
                    Make(OpGetFree, 0),
                    Make(OpGetFree, 1),
                    Make(OpAdd),
                    Make(OpGetLocal, 0),
                    Make(OpAdd),
                    Make(OpReturnValue)),
                Assemble(
                    Make(OpGetFree, 0),
                    Make(OpGetLocal, 0),
                    Make(OpClosure, 0, 2),
                    Make(OpReturnValue)),
                Assemble(
                    Make(OpGetLocal, 0),
                    Make(OpClosure, 1, 1),
                    Make(OpReturnValue)),
            ],
            Make(OpClosure, 2, 0),
            Make(OpPop));

        yield return Case("Closures",
            """
            let global = 55;
            function() {
                let a = 66;
                    function() {
                        let b = 77;
                        function() {
                            let c = 88;
                            global + a + b + c;
                        }
                    }
            }
            """,
            [
                55,
                66,
                77,
                88,
                Assemble(
                    Make(OpConstant, 3),
                    Make(OpSetLocal, 0),
                    Make(OpGetGlobal, 0),
                    Make(OpGetFree, 0),
                    Make(OpAdd),
                    Make(OpGetFree, 1),
                    Make(OpAdd),
                    Make(OpGetLocal, 0),
                    Make(OpAdd),
                    Make(OpReturnValue)),
                Assemble(
                    Make(OpConstant, 2),
                    Make(OpSetLocal, 0),
                    Make(OpGetFree, 0),
                    Make(OpGetLocal, 0),
                    Make(OpClosure, 4, 2),
                    Make(OpReturnValue)),
                Assemble(
                    Make(OpConstant, 1),
                    Make(OpSetLocal, 0),
                    Make(OpGetLocal, 0),
                    Make(OpClosure, 5, 1),
                    Make(OpReturnValue)),
            ],
            Make(OpConstant, 0),
            Make(OpSetGlobal, 0),
            Make(OpClosure, 6, 0),
            Make(OpPop));

        yield return Case("RecursiveFunctions",
            """
             let wrapper = function() {
                let countDown = function(x) { countDown(x - 1); };
                countDown(1);
            };
            wrapper();
            """,
            [
                1,
                Assemble(
                    Make(OpCurrentClosure),
                    Make(OpGetLocal, 0),
                    Make(OpConstant, 0),
                    Make(OpSub),
                    Make(OpCall, 1),
                    Make(OpReturnValue)),
                1,
                Assemble(
                    Make(OpClosure, 1, 0),
                    Make(OpSetLocal, 0),
                    Make(OpGetLocal, 0),
                    Make(OpConstant, 2),
                    Make(OpCall, 1),
                    Make(OpReturnValue)),
            ],
            Make(OpClosure, 3, 0),
            Make(OpSetGlobal, 0),
            Make(OpGetGlobal, 0),
            Make(OpCall, 0),
            Make(OpPop));
    }

    [TestCaseSource(nameof(CompileCases))]
    public void Compile(string input, object[] expectedConstants, byte[] expectedInstructions)
    {
        var parser = new Parser(new Lexer(input));
        var program = parser.ParseProgram();
        Assert.That(parser.Errors, Is.Empty, $"Parser errors for {input}");

        var compiler = new MonkeyCompiler();
        var result = compiler.Compile(program);

        Assert.That(result.Value, Is.TypeOf<Success>(), "Compilation result");

        var bytecode = compiler.GetBytecode();
        Assert.That(bytecode.Instructions.Value, Is.EqualTo(expectedInstructions), "Program bytecode");

        var constants = bytecode.Constants;
        Assert.That(constants, Has.Count.EqualTo(expectedConstants.Length), "Constant pool size");
        for (var index = 0; index < expectedConstants.Length; index++)
        {
            IResolveConstraint constraint = expectedConstants[index] switch
            {
                int value => Is.EqualTo(new IntegerValue { Value = value }),
                string value => Is.EqualTo(new StringValue { Value = value }),
                byte[] instructions => Is.TypeOf<CompiledFunctionValue>()
                    .With.Property(nameof(CompiledFunctionValue.Instructions)).EqualTo(instructions),
                _ => throw new ArgumentException("Unsupported expected constant type.", nameof(expectedConstants)),
            };
            Assert.That(constants[index].Value, constraint, $"Constant at index {index}");
        }
    }

    [Test]
    public void CompilerScopes()
    {
        var compiler = new MonkeyCompiler();
        var globalSymbolTable = compiler.SymbolTable;

        Assert.That(compiler.ScopeIndex, Is.Zero);
        compiler.Emit(OpMul, []);
        compiler.EnterScope();
        Assert.That(compiler.ScopeIndex, Is.EqualTo(1));

        compiler.Emit(OpSub, []);
        var innerScope = compiler.CurrentScope;
        Assert.That(innerScope.instructions.Value, Is.EqualTo(Make(OpSub)));
        Assert.That(innerScope.lastInstruction?.Opcode, Is.EqualTo(OpSub));
        Assert.That(compiler.SymbolTable.Outer, Is.SameAs(globalSymbolTable));

        compiler.LeaveScope();
        Assert.That(compiler.ScopeIndex, Is.Zero);
        var restoredSymbolTable = compiler.SymbolTable;
        Assert.That(restoredSymbolTable, Is.SameAs(globalSymbolTable));
        Assert.That(restoredSymbolTable.Outer, Is.Null);

        compiler.Emit(OpAdd, []);
        var outerScope = compiler.CurrentScope;
        Assert.That(outerScope.instructions.Value, Is.EqualTo(Assemble(Make(OpMul), Make(OpAdd))));
        Assert.That(outerScope.lastInstruction?.Opcode, Is.EqualTo(OpAdd));
        Assert.That(outerScope.prevInstruction?.Opcode, Is.EqualTo(OpMul));
    }

    private static TestCaseData Case(
        string group, string input, object[] expectedConstants, params byte[][] expectedInstructions)
    {
        var name = string.Join(' ', input.Split('\n', StringSplitOptions.TrimEntries));
        return new TestCaseData(input, expectedConstants, Assemble(expectedInstructions)).SetName($"{group}({name})");
    }

    private static byte[] Make(Opcode opcode, params int[] operands) => opcode.Make(operands);

    private static byte[] Assemble(params byte[][] instructions) =>
        instructions.SelectMany(instruction => instruction).ToArray();
}
