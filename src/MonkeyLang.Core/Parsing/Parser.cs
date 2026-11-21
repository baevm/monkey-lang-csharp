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
        if (!ExpectPeek(Kind.Lparen)) return null;

        NextToken();

        var init = ParseStatement();
        if (!init.HasValue) return null;

        // skip semicolon
        NextToken();

        var test = ParseExpression(Precedence.Lowest);
        if (!test.HasValue) return null;

        if (!ExpectPeek(Kind.Semicolon)) return null;

        NextToken();

        var update = ParseExpression(Precedence.Lowest);
        if (!update.HasValue) return null;

        if (!ExpectPeek(Kind.Rparen)) return null;
        if (!ExpectPeek(Kind.Lbrace)) return null;

        var body = ParseBlockStatement();

        var forStmt = new ForStatement
        {
            Init = init.Value,
            Test = test.Value,
            Update = update.Value,
            Body = body,
        };

        if (IsPeekToken(Kind.Semicolon))
        {
            NextToken();
        }

        return new Statement(forStmt);
    }

    private BlockStatement ParseBlockStatement()
    {
        var stmts = new List<Statement>();

        NextToken();

        while (!IsCurrToken(Kind.Rbrace) && !IsCurrToken(Kind.Eof))
        {
            var stmt = ParseStatement();

            if (stmt.HasValue)
            {
                stmts.Add(stmt.Value);
            }

            NextToken();
        }

        var blockStmt = new BlockStatement
        {
            Statements = stmts.ToArray(),
        };

        return blockStmt;
    }

    private Expression? ParseExpression(Precedence precedence)
    {
        var prefix = ParsePrefix(_currToken.Kind);

        if (!prefix.HasValue)
        {
            if (Errors.Count > 0 && Errors.Last() is UnexpectedToken unexpToken &&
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

    private Expression? ParseInfix(Kind kind, Expression left)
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

    private Expression? ParseIndexExpression(Expression left)
    {
        NextToken();

        var expr = ParseExpression(Precedence.Lowest);

        if (!expr.HasValue) return null;

        var indexExpr = new IndexExpression
        {
            Left = left,
            Index = expr.Value,
        };

        if (!ExpectPeek(Kind.Rbracket)) return null;

        return new Expression(indexExpr);
    }

    private Expression? ParseCallExpression(Expression left)
    {
        var arguments = ParseExpressionList(Kind.Rparen);

        var callExpr = new CallExpression
        {
            Arguments = arguments,
            Function = left,
        };

        return new Expression(callExpr);
    }

    private List<Expression> ParseExpressionList(Kind end)
    {
        var list = new List<Expression>();

        if (IsPeekToken(end))
        {
            NextToken();
            return list;
        }

        NextToken();

        var expr = ParseExpression(Precedence.Lowest);
        if (expr.HasValue)
        {
            list.Add(expr.Value);
        }

        while (IsPeekToken(Kind.Comma))
        {
            NextToken();
            NextToken();

            var nextExpr = ParseExpression(Precedence.Lowest);
            if (nextExpr.HasValue)
            {
                list.Add(nextExpr.Value);
            }
        }

        if (!ExpectPeek(end))
        {
            return [];
        }

        return list;
    }

    private Expression? ParseInfixExpression(Expression left)
    {
        Kind? op = _currToken.Value switch
        {
            "+=" => Kind.AssignAdd,
            "-=" => Kind.AssignSub,
            "*=" => Kind.AssignMul,
            "/=" => Kind.AssignDiv,

            "=" => Kind.Assign,
            "+" => Kind.Plus,
            "-" => Kind.Minus,
            "*" => Kind.Asterisk,
            "/" => Kind.Slash,

            "==" => Kind.Eq,
            "!=" => Kind.NotEq,
            ">" => Kind.Gt,
            "<" => Kind.Lt,

            _ => null,
        };

        if (op is not Kind operatorKind) return null;

        var precedence = CurrPrecedence();

        NextToken();

        var right = ParseExpression(precedence);

        if (!right.HasValue) return null;

        var infixExpr = new InfixExpression
        {
            Left = left,
            Operator = operatorKind,
            Right = right.Value,
        };

        return new Expression(infixExpr);
    }

    private Expression? ParseHashLiteral()
    {
        var hashLit = new HashLiteral
        {
            Pairs = [],
        };

        while (!IsPeekToken(Kind.Rbrace))
        {
            NextToken();

            var key = ParseExpression(Precedence.Lowest);
            if (!ExpectPeek(Kind.Colon) || !key.HasValue)
            {
                return null;
            }

            NextToken();
            var val = ParseExpression(Precedence.Lowest);

            if (!val.HasValue) return null;

            hashLit.Pairs.Add(new KeyValuePair<Expression, Expression>(key.Value, val.Value));

            if (!IsPeekToken(Kind.Rbrace) && !ExpectPeek(Kind.Comma))
            {
                return null;
            }
        }

        if (!ExpectPeek(Kind.Rbrace)) return null;

        return new Expression(hashLit);
    }

    private Expression? ParseArrayLiteral()
    {
        var arrayLit = new ArrayLiteral
        {
            Elements = ParseExpressionList(Kind.Rbracket),
        };

        return new Expression(arrayLit);
    }

    private Expression? ParseFunctionLiteral()
    {
        if (!ExpectPeek(Kind.Lparen)) return null;

        var parameters = ParseFunctionParameters();

        if (!ExpectPeek(Kind.Lbrace)) return null;

        var body = ParseBlockStatement();

        var funcLiteral = new FunctionLiteral
        {
            Parameters = parameters,
            Body = body,
            Name = "",
        };

        return new Expression(funcLiteral);
    }

    private List<Identifier> ParseFunctionParameters()
    {
        var identifiers = new List<Identifier>();

        if (IsPeekToken(Kind.Rparen))
        {
            NextToken();
            return identifiers;
        }

        NextToken();

        var ident = new Identifier
        {
            Value = _currToken.Value,
        };

        identifiers.Add(ident);

        while (IsPeekToken(Kind.Comma))
        {
            NextToken();
            NextToken();

            var nextIdent = new Identifier
            {
                Value = _currToken.Value,
            };

            identifiers.Add(nextIdent);
        }

        NextToken();

        return identifiers;
    }

    private Expression? ParseIfExpression()
    {
        if (!ExpectPeek(Kind.Lparen)) return null;

        NextToken();

        var cond = ParseExpression(Precedence.Lowest);
        if (!cond.HasValue) return null;

        if (!ExpectPeek(Kind.Rparen)) return null;
        if (!ExpectPeek(Kind.Lbrace)) return null;

        var conseq = ParseBlockStatement();

        BlockStatement? alt = null;

        if (IsPeekToken(Kind.Else))
        {
            NextToken();

            if (!ExpectPeek(Kind.Lbrace))
            {
                return null;
            }

            alt = ParseBlockStatement();
        }

        var ifExpr = new IfExpression
        {
            Condition = cond.Value,
            Consequence = conseq,
            Alternative = alt,
        };

        return new Expression(ifExpr);
    }

    private Expression? ParseGroupedExpression()
    {
        NextToken();

        var expr = ParseExpression(Precedence.Lowest);

        if (!ExpectPeek(Kind.Rparen))
        {
            return null;
        }

        return expr;
    }

    private Expression? ParsePrefixExpression()
    {
        Kind? op = _currToken.Value switch
        {
            "-" => Kind.Minus,
            "!" => Kind.Bang,
            _ => null,
        };

        if (op is not Kind operatorKind) return null;

        NextToken();

        var right = ParseExpression(Precedence.Prefix);

        if (!right.HasValue) return null;

        var prefixExpr = new PrefixExpression
        {
            Operator = operatorKind,
            Right = right.Value,
        };

        return new Expression(prefixExpr);
    }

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

    private Statement ParseReturnStatement()
    {
        NextToken();

        var returnValue = ParseExpression(Precedence.Lowest);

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

        var value = ParseExpression(Precedence.Lowest);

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

    private Statement? ParseExpressionStatement()
    {
        var expression = ParseExpression(Precedence.Lowest);

        if (!expression.HasValue) return null;

        var exprStatement = new ExpressionStatement
        {
            Expression = expression.Value,
        };

        if (IsPeekToken(Kind.Semicolon))
        {
            NextToken();
        }

        return new Statement(exprStatement);
    }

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
        return _peekToken.Kind.KindToPrecedence() ?? Precedence.Lowest;
    }

    private Precedence CurrPrecedence()
    {
        var precedence = _currToken.Kind.KindToPrecedence();

        if (!precedence.HasValue) return Precedence.Lowest;
        return precedence.Value;
    }
}
