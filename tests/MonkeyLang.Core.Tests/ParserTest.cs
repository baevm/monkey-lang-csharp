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
        var lexer = new Lexer(input);
        var parser = new Parser(lexer);

        var program = parser.ParseProgram();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(parser.Errors, Is.Empty, $"Found errors while parsing {string.Join('\n', parser.Errors)}");
            Assert.That(program.Body, Has.Count.EqualTo(1), "Not enough statements in program");
        }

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
        var lexer = new Lexer(input);
        var parser = new Parser(lexer);

        var program = parser.ParseProgram();

        using (Assert.EnterMultipleScope())
        {
            Assert.That(parser.Errors, Is.Empty, $"Found errors while parsing {string.Join('\n', parser.Errors)}");
            Assert.That(program.Body, Has.Count.EqualTo(1), "Not enough statements in program");
        }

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
}

