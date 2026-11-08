using MonkeyLang.Core.Lexer;
using MonkeyLang.Core.Token;

class LexerTests
{
    [Test]
    public void Next_Token_Test()
    {
        var input = """
            let five = 5;
            let ten = 10;

            let add = function(x, y) {
                x + y;
            };

            let result = add(five, ten);

            !-/*5;
            5 < 10 > 5;

            if (5 < 10) {
                return true;
            } else {
                return false;
            }

            10 == 10;
            10 != 9;

            "randomString";
            [1, 2];
            
            {"foo": "bar"};

            a += 1;
            a -= 1;
            a *= 1;
            a /= 1;
            a = 1;

            for(let i = 0; i < 10; i += 1) {}
        """;

        (Kind, string)[] tests = [
            (Kind.Let, "let"),
            (Kind.Ident, "five"),
            (Kind.Assign, "="),
            (Kind.Int, "5"),
            (Kind.Semicolon, ";"),
            (Kind.Let, "let"),
            (Kind.Ident, "ten"),
            (Kind.Assign, "="),
            (Kind.Int, "10"),
            (Kind.Semicolon, ";"),
            (Kind.Let, "let"),
            (Kind.Ident, "add"),
            (Kind.Assign, "="),
            (Kind.Function, "function"),
            (Kind.Lparen, "("),
            (Kind.Ident, "x"),
            (Kind.Comma, ","),
            (Kind.Ident, "y"),
            (Kind.Rparen, ")"),
            (Kind.Lbrace, "{"),
            (Kind.Ident, "x"),
            (Kind.Plus, "+"),
            (Kind.Ident, "y"),
            (Kind.Semicolon, ";"),
            (Kind.Rbrace, "}"),
            (Kind.Semicolon, ";"),
            (Kind.Let, "let"),
            (Kind.Ident, "result"),
            (Kind.Assign, "="),
            (Kind.Ident, "add"),
            (Kind.Lparen, "("),
            (Kind.Ident, "five"),
            (Kind.Comma, ","),
            (Kind.Ident, "ten"),
            (Kind.Rparen, ")"),
            (Kind.Semicolon, ";"),
            (Kind.Bang, "!"),
            (Kind.Minus, "-"),
            (Kind.Slash, "/"),
            (Kind.Asterisk, "*"),
            (Kind.Int, "5"),
            (Kind.Semicolon, ";"),
            (Kind.Int, "5"),
            (Kind.Lt, "<"),
            (Kind.Int, "10"),
            (Kind.Gt, ">"),
            (Kind.Int, "5"),
            (Kind.Semicolon, ";"),
            (Kind.If, "if"),
            (Kind.Lparen, "("),
            (Kind.Int, "5"),
            (Kind.Lt, "<"),
            (Kind.Int, "10"),
            (Kind.Rparen, ")"),
            (Kind.Lbrace, "{"),
            (Kind.Return, "return"),
            (Kind.True, "true"),
            (Kind.Semicolon, ";"),
            (Kind.Rbrace, "}"),
            (Kind.Else, "else"),
            (Kind.Lbrace, "{"),
            (Kind.Return, "return"),
            (Kind.False, "false"),
            (Kind.Semicolon, ";"),
            (Kind.Rbrace, "}"),
            (Kind.Int, "10"),
            (Kind.Eq, "=="),
            (Kind.Int, "10"),
            (Kind.Semicolon, ";"),
            (Kind.Int, "10"),
            (Kind.NotEq, "!="),
            (Kind.Int, "9"),
            (Kind.Semicolon, ";"),
            (Kind.String, "randomString"),
            (Kind.Semicolon, ";"),
            (Kind.Lbracket, "["),
            (Kind.Int, "1"),
            (Kind.Comma, ","),
            (Kind.Int, "2"),
            (Kind.Rbracket, "]"),
            (Kind.Semicolon, ";"),
            (Kind.Lbrace, "{"),
            (Kind.String, "foo"),
            (Kind.Colon, ":"),
            (Kind.String, "bar"),
            (Kind.Rbrace, "}"),
            (Kind.Semicolon, ";"),
            (Kind.Ident, "a"),
            (Kind.AssignAdd, "+="),
            (Kind.Int, "1"),
            (Kind.Semicolon, ";"),
            (Kind.Ident, "a"),
            (Kind.AssignSub, "-="),
            (Kind.Int, "1"),
            (Kind.Semicolon, ";"),
            (Kind.Ident, "a"),
            (Kind.AssignMul, "*="),
            (Kind.Int, "1"),
            (Kind.Semicolon, ";"),
            (Kind.Ident, "a"),
            (Kind.AssignDiv, "/="),
            (Kind.Int, "1"),
            (Kind.Semicolon, ";"),
            (Kind.Ident, "a"),
            (Kind.Assign, "="),
            (Kind.Int, "1"),
            (Kind.Semicolon, ";"),
            (Kind.For, "for"),
            (Kind.Lparen, "("),
            (Kind.Let, "let"),
            (Kind.Ident, "i"),
            (Kind.Assign, "="),
            (Kind.Int, "0"),
            (Kind.Semicolon, ";"),
            (Kind.Ident, "i"),
            (Kind.Lt, "<"),
            (Kind.Int, "10"),
            (Kind.Semicolon, ";"),
            (Kind.Ident, "i"),
            (Kind.AssignAdd, "+="),
            (Kind.Int, "1"),
            (Kind.Rparen, ")"),
            (Kind.Lbrace, "{"),
            (Kind.Rbrace, "}"),
            (Kind.Eof, "EOF"),
        ];

        var lexer = new Lexer(input);

        foreach (var test in tests)
        {
            var token = lexer.NextToken();

            using (Assert.EnterMultipleScope())
            {
                Assert.That(token.Kind, Is.EqualTo(test.Item1));
                Assert.That(token.Value, Is.EqualTo(test.Item2));
            }
        }
    }
}