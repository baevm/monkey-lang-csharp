using MonkeyLang.Core.Lexing;
using MonkeyLang.Core.Parsing.Ast;

namespace MonkeyLang.Core.Parsing;

public sealed class Parser
{
    private readonly Lexer _lexer;
    private Token _currToken;
    private Token _peekToken;

    public List<ParserError> Errors { get; } = new();

    public Parser(Lexer lexer)
    {
        _lexer = lexer;
        _currToken = new Token();
        _peekToken = new Token();

        // Set current token and next token to their values
        NextToken();
        NextToken();
    }

    private bool IsErr { get => Errors.Count > 0; }

    private void NextToken()
    {
        _currToken = _peekToken;
        _peekToken = _lexer.NextToken();
    }

    public Program ParseProgram()
    {
        var program = new Program { Body = [] };

        while (true)
        {
            if (_currToken.Kind is Kind.Eof)
            {
                break;
            }

            var stmt = ParseStatement();

            if (stmt.HasValue)
            {
                program.Body.Add(stmt.Value);
            }

            NextToken();

            if (IsErr)
            {
                break;
            }
        }

        return program;
    }

    private Statement? ParseStatement()
    {
        return _currToken.Kind switch
        {
            Kind.Let => ParseLetStatement(),
            Kind.Return => ParseReturnStatement(),
            Kind.For => ParseForStatement(),
            _ => ParseExpressionStatement(),
        };
    }

    private Statement? ParseForStatement()
    {
        throw new NotImplementedException();
    }

    private Expression? ParseExpession(Precedence precedence)
    {
        var prefix = ParsePrefix(_currToken.Kind);

        if (!prefix.HasValue)
        {
            if (Errors.Last() is UnexpectedToken unexpToken &&
                (unexpToken.Info.Line != _lexer.line || unexpToken.Info.Column != _lexer.column))
            {
                PeekError(null);
            }
            return null;
        }

        var leftExpr = prefix.Value;

        while (!IsPeekToken(Kind.Semicolon) && precedence < PeekPrecendence())
        {
            var lastToken = _peekToken.Kind;

            if (lastToken.KindToPrecedence().HasValue)
            {
                NextToken();
                var infix = ParseInfix(lastToken, leftExpr);

                if (!infix.HasValue) return null;
                leftExpr = infix.Value;
            }
            else
            {
                return leftExpr;
            }

        }

        return leftExpr;
    }

    private Expression? ParsePrefix(Kind kind)
    {
        return kind switch
        {
            Kind.Ident => ParseIdentifier(),
            Kind.IntegerType => ParseIntegerLiteral(),
            Kind.Bang => ParsePrefixExpression(),
            Kind.Minus => ParsePrefixExpression(),
            Kind.True => ParseBoolean(),
            Kind.False => ParseBoolean(),
            Kind.Lparen => ParseGroupedExpression(),
            Kind.If => ParseIfExpression(),
            Kind.Function => ParseFunctionLiteral(),
            Kind.StringType => ParseStringLiteral(),
            Kind.Lbracket => ParseArrayLiteral(),
            Kind.Lbrace => ParseHashLiteral(),
            _ => null,
        };
    }

    private Expression? ParseInfix(Kind kind, Expression? left)
    {
        return kind switch
        {
            Kind.Plus or Kind.Minus or Kind.Slash or Kind.Asterisk or
            Kind.Eq or Kind.NotEq or Kind.Lt or Kind.Gt or Kind.Assign or
            Kind.AssignAdd or Kind.AssignSub or Kind.AssignDiv or Kind.AssignMul => ParseInfixExpression(left),

            Kind.Lparen => ParseCallExpression(left),
            Kind.Lbracket => ParseIndexExpression(left),
            _ => null,
        };
    }

    private Expression? ParseIndexExpression(Expression? left) => throw new NotImplementedException();

    private Expression? ParseCallExpression(Expression? left) => throw new NotImplementedException();

    private Expression? ParseInfixExpression(Expression? left) => throw new NotImplementedException();

    private Expression? ParseHashLiteral() => throw new NotImplementedException();

    private Expression? ParseArrayLiteral() => throw new NotImplementedException();

    private Expression? ParseFunctionLiteral() => throw new NotImplementedException();

    private Expression? ParseIfExpression() => throw new NotImplementedException();

    private Expression? ParseGroupedExpression() => throw new NotImplementedException();

    private Expression? ParsePrefixExpression() => throw new NotImplementedException();

    private Expression? ParseIntegerLiteral()
    {
        var isOk = int.TryParse(_currToken.Value, out var value);

        if (!isOk)
        {
            Errors.Add(new ParserError(new CouldNotParseInteger(_currToken.Value)));
            return null;
        }

        return new Expression(new IntegerLiteral { Value = value });
    }

    private Expression? ParseIdentifier() => new Expression(new Identifier { Value = _currToken.Value });

    private Expression? ParseBoolean() => new Expression(new BooleanLiteral { Value = IsCurrToken(Kind.True) });

    private Expression? ParseStringLiteral() => new Expression(new StringLiteral { Value = _currToken.Value });

    private Statement? ParseReturnStatement()
    {
        NextToken();

        var returnValue = ParseExpession(Precedence.Lowest);

        var returnStmt = new Statement(new ReturnStatement { ReturnValue = returnValue });

        if (IsPeekToken(Kind.Semicolon))
        {
            NextToken();
        }

        return returnStmt;
    }

    private Statement? ParseLetStatement()
    {
        if (!ExpectPeek(Kind.Ident))
        {
            return null;
        }

        var name = new Identifier
        {
            Value = _currToken.Value,
        };

        if (!ExpectPeek(Kind.Assign))
        {
            return null;
        }

        NextToken();

        var value = ParseExpession(Precedence.Lowest);

        if (value is FunctionLiteral functionLiteral)
        {
            functionLiteral.Name = name.Value;
        }

        var letStmt = new LetStatement
        {
            Name = name,
            Value = value,
        };

        if (IsPeekToken(Kind.Semicolon))
        {
            NextToken();
        }

        return new Statement(letStmt);
    }

    private Statement? ParseExpressionStatement() => throw new NotImplementedException();

    private bool ExpectPeek(Kind expected)
    {
        if (IsPeekToken(expected))
        {
            NextToken();
            return true;
        }
        else
        {
            PeekError(expected);
            return false;
        }
    }

    private bool IsCurrToken(Kind expected) => _currToken.Kind == expected;
    private bool IsPeekToken(Kind expected) => _peekToken.Kind == expected;

    private void PeekError(Kind? expected)
    {
        Errors.Add(new ParserError(new UnexpectedToken
        {
            Expected = expected,
            Got = _peekToken.Kind,
            Info = new InfoPosition(_lexer.line, _lexer.column),
        }));
    }

    private Precedence PeekPrecendence()
    {
        return _currToken.Kind.KindToPrecedence() ?? Precedence.Lowest;
    }
}
