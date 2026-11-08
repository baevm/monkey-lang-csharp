
using System.Text;

namespace MonkeyLang.Core.Lexing;

public class Lexer
{
    private const char ASCII_NULL = '\0';

    private readonly string _input;
    private char _currentChar;
    public uint line { get; set; }
    public uint column { get; set; }
    private int _position;
    private int _readPosition;

    public Lexer(string input)
    {
        _input = input;
        _currentChar = ASCII_NULL;
        line = 1;
        column = 0;

        // read next character at the start
        ReadChar();
    }

    public Token NextToken()
    {
        Token token;

        SkipWhitespaces();
        switch (_currentChar)
        {
            case '(': token = new Token(Kind.Lparen); break;
            case ')': token = new Token(Kind.Rparen); break;
            case '{': token = new Token(Kind.Lbrace); break;
            case '}': token = new Token(Kind.Rbrace); break;
            case '[': token = new Token(Kind.Lbracket); break;
            case ']': token = new Token(Kind.Rbracket); break;
            case ';': token = new Token(Kind.Semicolon); break;
            case ':': token = new Token(Kind.Colon); break;
            case ',': token = new Token(Kind.Comma); break;
            case '<': token = new Token(Kind.Lt); break;
            case '>': token = new Token(Kind.Gt); break;
            case ASCII_NULL: token = new Token(Kind.Eof); break;
            case '"':
                var value = ReadString();
                token = new Token(Kind.StringType, value);
                break;
            case '+':
                if (PeekChar() == '=')
                {
                    token = new Token(Kind.AssignAdd);
                    ReadChar();
                }
                else
                {
                    token = new Token(Kind.Plus);
                }
                break;
            case '-':
                if (PeekChar() == '=')
                {
                    token = new Token(Kind.AssignSub);
                    ReadChar();
                }
                else
                {
                    token = new Token(Kind.Minus);
                }
                break;
            case '*':
                if (PeekChar() == '=')
                {
                    token = new Token(Kind.AssignMul);
                    ReadChar();
                }
                else
                {
                    token = new Token(Kind.Asterisk);
                }
                break;
            case '/':
                if (PeekChar() == '=')
                {
                    token = new Token(Kind.AssignDiv);
                    ReadChar();
                }
                else
                {
                    token = new Token(Kind.Slash);
                }
                break;
            case '=':
                if (PeekChar() == '=')
                {
                    token = new Token(Kind.Eq);
                    ReadChar();
                }
                else
                {
                    token = new Token(Kind.Assign);
                }
                break;
            case '!':
                if (PeekChar() == '=')
                {
                    token = new Token(Kind.NotEq);
                    ReadChar();
                }
                else
                {
                    token = new Token(Kind.Bang);
                }
                break;
            default:
                if (IsLetter(_currentChar))
                {
                    var ident = ReadIdentifier();
                    var kind = Token.CheckIdentifier(ident);
                    return new Token(kind, ident);
                }
                else if (IsDigit(_currentChar))
                {
                    var num = ReadNumber();
                    return new Token(Kind.IntegerType, num);
                }
                else
                {
                    token = new Token(Kind.Illegal);
                }
                break;
        }

        ReadChar();

        return token;
    }

    private string ReadString()
    {
        var res = new StringBuilder();
        ReadChar();

        while (_currentChar is not '"' and not ASCII_NULL)
        {
            res.Append(_currentChar);
            ReadChar();
        }

        return res.ToString();
    }

    private string ReadIdentifier()
    {
        var res = new StringBuilder();

        while (IsLetter(_currentChar) || IsDigit(_currentChar))
        {
            res.Append(_currentChar);
            ReadChar();
        }

        return res.ToString();
    }

    private string ReadNumber()
    {
        var res = new StringBuilder();

        while (IsDigit(_currentChar))
        {
            res.Append(_currentChar);
            ReadChar();
        }

        return res.ToString();
    }

    private void ReadChar()
    {
        _currentChar = _readPosition < _input.Length ? _input[_readPosition] : ASCII_NULL;
        _position = _readPosition;
        _readPosition += 1;
        column += 1;
    }

    private char PeekChar() => _readPosition < _input.Length ? _input[_readPosition] : ASCII_NULL;

    private void SkipWhitespaces()
    {
        while (_currentChar is ' ' or '\t' or '\n' or '\r')
        {
            if (_currentChar == '\n')
            {
                line += 1;
                column = 0;
            }

            ReadChar();
        }
    }

    private static bool IsDigit(char currentChar) => char.IsAsciiDigit(currentChar);

    private static bool IsLetter(char currentChar) => currentChar == '_' || char.IsAsciiLetter(currentChar);
}
