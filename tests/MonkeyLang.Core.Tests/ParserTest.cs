using MonkeyLang.Core.Lexing;
using MonkeyLang.Core.Parsing;
using MonkeyLang.Core.Parsing.Ast;

namespace MonkeyLang.Core.Tests;

public sealed class ParserTests
{
    [TestCase("let x = 5;", "x", 5)]
    [TestCase("let y = true;", "y", true)]
    [TestCase("let foobar = y;", "foobar", "y")]
    [TestCase("let emptyString = \"\";", "emptyString", "")]
    public void TestParsingLetStatements(string input, string expectedIdentifier, object expectedValue)
    {
        var program = Parse(input);

        var stmt = program.Body.First();

        if (stmt is not LetStatement letStatement) throw new AssertionException($"statement is not LetStatement. Got: {stmt}");

        Assert.That(letStatement.Name.Value, Is.EqualTo(expectedIdentifier));

        if (letStatement.Value is not { } valueExpr) throw new AssertionException("let statement has no value");

        object actualValue = (expectedValue, valueExpr) switch
        {
            (int, IntegerLiteral integer) => integer.Value,
            (bool, BooleanLiteral boolean) => boolean.Value,
            (string, Identifier identifier) => identifier.Value,
            (string, StringLiteral literal) => literal.Value,
            _ => throw new AssertionException(
                $"Type mismatch: expected {expectedValue.GetType().Name} ({expectedValue}), " +
                $"got {valueExpr.Value?.GetType().Name} ({valueExpr.Value})")
        };

        Assert.That(actualValue, Is.EqualTo(expectedValue),
            $"Let statement value is not {expectedValue}. Got: {actualValue}");
    }

    [TestCase("return 5;", 5)]
    [TestCase("return fooBar;", "fooBar")]
    [TestCase("return 100500;", 100500)]
    [TestCase("return true;", true)]
    public void ParseReturnStatements(string input, object expectedValue)
    {
        var program = Parse(input);

        var stmt = program.Body.First();

        if (stmt is not ReturnStatement returnStatement) throw new AssertionException($"statement is not ReturnStatement. Got: {stmt}");

        if (returnStatement.ReturnValue is not { } valueExpr) throw new AssertionException("return statement has no value");

        object actualValue = (expectedValue, valueExpr) switch
        {
            (int, IntegerLiteral integer) => integer.Value,
            (bool, BooleanLiteral boolean) => boolean.Value,
            (string, Identifier identifier) => identifier.Value,
            (string, StringLiteral literal) => literal.Value,
            _ => throw new AssertionException(
                $"Type mismatch: expected {expectedValue.GetType().Name} ({expectedValue}), " +
                $"got {valueExpr.Value?.GetType().Name} ({valueExpr.Value})")
        };

        Assert.That(actualValue, Is.EqualTo(expectedValue),
            $"Return statement value is not {expectedValue}. Got: {actualValue}");
    }

    [TestCase("variableName", "variableName")]
    public void TestParseIdentifierExpression(string input, string expectedName)
    {
        var program = Parse(input);

        var stmt = program.Body.First();

        if (stmt is not ExpressionStatement exprStmt)
        {
            throw new AssertionException($"statement is not ExpressionStatment. Got: {stmt}");
        }

        if (exprStmt.Expression is not Identifier ident)
        {
            throw new AssertionException($"Expression is not Identifier. Got: {exprStmt.Expression}");
        }

        if (ident.Value != expectedName)
        {
            throw new AssertionException($"Identifier value is not {expectedName}. Got: {ident.Value}");
        }
    }

    [TestCase("5;", 5)]
    public void TestParseIntegerLiteralExpression(string input, int expectedValue)
    {
        var program = Parse(input);

        var stmt = program.Body.First();

        if (stmt is not ExpressionStatement exprStmt)
        {
            throw new AssertionException($"statement is not ExpressionStatment. Got: {stmt}");
        }

        if (exprStmt.Expression is not IntegerLiteral intLiteral)
        {
            throw new AssertionException($"Expression is not IntegerLiteral. Got: {exprStmt.Expression}");
        }

        if (intLiteral.Value != expectedValue)
        {
            throw new AssertionException($"Integer value is not {expectedValue}. Got: {intLiteral.Value}");
        }
    }

    [Test]
    public void TestParseForStatement()
    {
        var program = Parse("for (let i = 0; i < 10; i += 1) { let b = 0; }");
        var loop = GetNode<ForStatement>(program.Body[0].Value);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(loop.Init.ToString(), Is.EqualTo("let i = 0;"), "Loop initializer");
            Assert.That(loop.Test.ToString(), Is.EqualTo("(i < 10)"), "Loop condition");
            Assert.That(loop.Update.ToString(), Is.EqualTo("(i += 1)"), "Loop update");
            Assert.That(loop.Body.ToString(), Is.EqualTo("let b = 0;"), "Loop body");
        }
    }

    [TestCase("!5", Kind.Bang, 5)]
    [TestCase("-15", Kind.Minus, 15)]
    public void TestParsePrefixExpression(string input, Kind expectedOperator, int expectedRight)
    {
        var prefix = ParseExpression<PrefixExpression>(input);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(prefix.Operator, Is.EqualTo(expectedOperator));
            Assert.That(GetNode<IntegerLiteral>(prefix.Right.Value).Value, Is.EqualTo(expectedRight));
        }
    }

    [TestCase("5 + 5;", 5, "+", 5)]
    [TestCase("5 - 5;", 5, "-", 5)]
    [TestCase("5 * 5;", 5, "*", 5)]
    [TestCase("5 / 5;", 5, "/", 5)]
    [TestCase("5 > 5;", 5, ">", 5)]
    [TestCase("5 < 5;", 5, "<", 5)]
    [TestCase("5 == 5;", 5, "==", 5)]
    [TestCase("5 != 5;", 5, "!=", 5)]
    public void TestParseInfixExpression(string input, int expectedLeft, string expectedOperator, int expectedRight)
    {
        AssertIntegerInfixExpression(ParseExpression(input), expectedLeft, expectedOperator, expectedRight);
    }

    [TestCase("a += 1;", "a", "+=", 1)]
    [TestCase("a *= 1;", "a", "*=", 1)]
    [TestCase("a -= 1;", "a", "-=", 1)]
    [TestCase("a /= 1;", "a", "/=", 1)]
    [TestCase("a = 5;", "a", "=", 5)]
    public void TestParseAssignmentExpression(string input, string expectedLeft, string expectedOperator, int expectedRight)
    {
        var expression = ParseExpression<InfixExpression>(input);

        AssertInfixExpression(expression,
            new Identifier { Value = expectedLeft }, expectedOperator, new IntegerLiteral { Value = expectedRight });
    }

    [TestCase("-a * b", "((-a) * b)")]
    [TestCase("!-a", "(!(-a))")]
    [TestCase("a + b + c", "((a + b) + c)")]
    [TestCase("a + b - c", "((a + b) - c)")]
    [TestCase("a * b * c", "((a * b) * c)")]
    [TestCase("a * b / c", "((a * b) / c)")]
    [TestCase("a + b / c", "(a + (b / c))")]
    [TestCase("a + b * c + d / e - f", "(((a + (b * c)) + (d / e)) - f)")]
    [TestCase("3 + 4; -5 * 5", "(3 + 4)((-5) * 5)")]
    [TestCase("5 > 4 == 3 < 4", "((5 > 4) == (3 < 4))")]
    [TestCase("5 < 4 != 3 > 4", "((5 < 4) != (3 > 4))")]
    [TestCase("3 + 4 * 5 == 3 * 1 + 4 * 5", "((3 + (4 * 5)) == ((3 * 1) + (4 * 5)))")]
    [TestCase("true", "true")]
    [TestCase("false", "false")]
    [TestCase("3 > 5 == false", "((3 > 5) == false)")]
    [TestCase("1 + (2 + 3) + 4", "((1 + (2 + 3)) + 4)")]
    [TestCase("(5 + 5) * 2", "((5 + 5) * 2)")]
    [TestCase("2 / (5 + 5)", "(2 / (5 + 5))")]
    [TestCase("-(5 + 5)", "(-(5 + 5))")]
    [TestCase("!(true == true)", "(!(true == true))")]
    [TestCase("add(1, 2)", "add(1, 2)")]
    [TestCase("add(1, 2 * 3, 4 + 5)", "add(1, (2 * 3), (4 + 5))")]
    [TestCase("add(a, b, 1, 2 * 3, 4 + 5, add(6, 7 * 8))", "add(a, b, 1, (2 * 3), (4 + 5), add(6, (7 * 8)))")]
    [TestCase("a * [1, 2, 3, 4][b * c] * d", "((a * ([1, 2, 3, 4][(b * c)])) * d)")]
    [TestCase("add(a * b[2], b[1], 2 * [1, 2][1])", "add((a * (b[2])), (b[1]), (2 * ([1, 2][1])))")]
    public void TestOperatorPrecedence(string input, string expected)
    {
        var program = ParseProgram(input);

        Assert.That(program.ToString(), Is.EqualTo(expected));
    }

    [TestCase("true")]
    [TestCase("false")]
    public void TestBooleanExpression(string input)
    {
        var program = ParseProgram(input);

        Assert.That(program.ToString(), Is.EqualTo(input));
    }

    [TestCase("if (x < y) { x }", false)]
    [TestCase("if (x < y) { x } else { y }", true)]
    public void TestParseIfExpression(string input, bool hasAlternative)
    {
        var expression = ParseExpression<IfExpression>(input);
        var condition = GetNode<InfixExpression>(expression.Condition.Value);

        AssertInfixExpression(condition, new Identifier { Value = "x" }, "<", new Identifier { Value = "y" });
        AssertIdentifier(GetBlockExpression(expression.Consequence).Value, "x");

        if (hasAlternative)
        {
            Assert.That(expression.Alternative, Is.Not.Null);
            AssertIdentifier(GetBlockExpression(expression.Alternative).Value, "y");
        }
        else
        {
            Assert.That(expression.Alternative, Is.Null);
        }
    }

    [Test]
    public void TestParseFunctionLiteral()
    {
        var function = ParseExpression<FunctionLiteral>("function(x, y) { x + y; }");
        string[] expectedParameters = ["x", "y"];

        Assert.That(function.Parameters.Select(parameter => parameter.Value), Is.EqualTo(expectedParameters));

        var body = GetNode<InfixExpression>(GetBlockExpression(function.Body).Value);
        AssertInfixExpression(body, new Identifier { Value = "x" }, "+", new Identifier { Value = "y" });
    }

    [TestCase("function() {};", new string[] { })]
    [TestCase("function(x) {};", new[] { "x" })]
    [TestCase("function(x, y) {};", new[] { "x", "y" })]
    public void TestParseFunctionParameters(string input, string[] expectedParameters)
    {
        var function = ParseExpression<FunctionLiteral>(input);

        Assert.That(function.Parameters.Select(parameter => parameter.Value), Is.EqualTo(expectedParameters));
    }

    [Test]
    public void TestParseCallExpression()
    {
        var call = ParseExpression<CallExpression>("method(1, 2 * 3, 4 + 5);");

        AssertIdentifier(call.Function.Value, "method");
        Assert.That(call.Arguments, Has.Count.EqualTo(3));
        Assert.That(GetNode<IntegerLiteral>(call.Arguments[0].Value).Value, Is.EqualTo(1));
        AssertIntegerInfixExpression(call.Arguments[1], 2, "*", 3);
        AssertIntegerInfixExpression(call.Arguments[2], 4, "+", 5);
    }

    [Test]
    public void TestParseStringLiteral()
    {
        var literal = ParseExpression<StringLiteral>("\"hello world\"");

        Assert.That(literal.Value, Is.EqualTo("hello world"));
    }

    [Test]
    public void TestParseArrayLiteral()
    {
        var array = ParseExpression<ArrayLiteral>("[1, 2 * 2, 3 + 3]");

        Assert.That(array.Elements, Has.Count.EqualTo(3));
        Assert.That(GetNode<IntegerLiteral>(array.Elements[0].Value).Value, Is.EqualTo(1));
        AssertIntegerInfixExpression(array.Elements[1], 2, "*", 2);
        AssertIntegerInfixExpression(array.Elements[2], 3, "+", 3);
    }

    [Test]
    public void TestParseIndexExpression()
    {
        var index = ParseExpression<IndexExpression>("arr[1 + 1]");

        AssertIdentifier(index.Left.Value, "arr");
        AssertIntegerInfixExpression(index.Index, 1, "+", 1);
    }

    [Test]
    public void TestParseHashLiteralStringKeys()
    {
        var hash = ParseExpression<HashLiteral>("""{"one": 1, "two": 2, "three": 3}""");
        var expected = new Dictionary<string, int> { ["one"] = 1, ["two"] = 2, ["three"] = 3 };
        var pairs = hash.Pairs.Select(pair => KeyValuePair.Create(
            GetNode<StringLiteral>(pair.Key.Value).Value,
            GetNode<IntegerLiteral>(pair.Value.Value).Value));

        Assert.That(pairs, Is.EquivalentTo(expected));
    }

    [Test]
    public void TestParseHashLiteralWithExpressions()
    {
        var hash = ParseExpression<HashLiteral>("""{"one": 0 + 1, "two": 10 - 8, "three": 15 / 5}""");
        string[] expectedKeys = ["one", "two", "three"];
        var pairs = hash.Pairs.Select(pair => KeyValuePair.Create(
            GetNode<StringLiteral>(pair.Key.Value).Value, pair.Value)).ToList();

        Assert.That(pairs.Select(pair => pair.Key), Is.EquivalentTo(expectedKeys));

        var expressions = pairs.ToDictionary();
        AssertIntegerInfixExpression(expressions["one"], 0, "+", 1);
        AssertIntegerInfixExpression(expressions["two"], 10, "-", 8);
        AssertIntegerInfixExpression(expressions["three"], 15, "/", 5);
    }

    [Test]
    public void TestParseEmptyHashLiteral()
    {
        var hash = ParseExpression<HashLiteral>("{}");

        Assert.That(hash.Pairs, Is.Empty);
    }

    [TestCase("let x 5;", "SyntaxError(Line: 1, Column: 8): Expected next token to be '=', got 'INT' instead")]
    [TestCase("let = 5;", "SyntaxError(Line: 1, Column: 6): Expected next token to be 'IDENT', got '=' instead")]
    public void TestSyntaxErrorPosition(string input, string expectedError)
    {
        var parser = new Parser(new Lexer(input));
        parser.ParseProgram();

        Assert.That(parser.Errors, Has.Count.EqualTo(1));
        Assert.That(parser.Errors[0].ToString(), Is.EqualTo(expectedError));
    }

    [Test]
    public void TestParseFunctionLiteralWithName()
    {
        var program = Parse("let myFunction = function() { };");
        var statement = GetNode<LetStatement>(program.Body[0].Value);
        var function = GetNode<FunctionLiteral>(statement.Value?.Value);

        Assert.That(function.Name, Is.EqualTo("myFunction"));
    }

    private static Program ParseProgram(string input)
    {
        var parser = new Parser(new Lexer(input));
        var program = parser.ParseProgram();

        Assert.That(parser.Errors, Is.Empty, $"Parser errors for {input}");

        return program;
    }

    private static Program Parse(string input)
    {
        var program = ParseProgram(input);

        Assert.That(program.Body, Has.Count.EqualTo(1), "Program should contain one statement");

        return program;
    }

    private static T ParseExpression<T>(string input) where T : class => GetNode<T>(ParseExpression(input).Value);

    private static Expression ParseExpression(string input) =>
        GetNode<ExpressionStatement>(Parse(input).Body[0].Value).Expression.Value;

    private static Expression GetBlockExpression(BlockStatement block)
    {
        Assert.That(block.Statements, Has.Length.EqualTo(1));

        return GetNode<ExpressionStatement>(block.Statements[0].Value).Expression.Value;
    }

    private static void AssertIntegerInfixExpression(Expression expression, int left, string expectedOperator, int right)
    {
        AssertInfixExpression(GetNode<InfixExpression>(expression.Value),
            new IntegerLiteral { Value = left }, expectedOperator, new IntegerLiteral { Value = right });
    }

    private static void AssertInfixExpression(InfixExpression expression, object expectedLeft, string expectedOperator, object expectedRight)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(expression.Left.Value, Is.EqualTo(expectedLeft), "Left operand");
            Assert.That(expression.Operator.AsString(), Is.EqualTo(expectedOperator), "Operator");
            Assert.That(expression.Right.Value, Is.EqualTo(expectedRight), "Right operand");
        }
    }

    private static void AssertIdentifier(object? node, string expected)
    {
        Assert.That(GetNode<Identifier>(node).Value, Is.EqualTo(expected));
    }

    private static T GetNode<T>(object? node) where T : class
    {
        if (node is T result)
        {
            return result;
        }

        throw new AssertionException($"Expected {typeof(T).Name}, got {node?.GetType().Name ?? "null"}.");
    }
}
