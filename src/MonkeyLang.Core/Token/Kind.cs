namespace MonkeyLang.Core.Token;

public enum Kind
{
    Illegal, // unknown token
    Eof,     // end of file

    // Identifiers + literals
    Ident,
    Int,
    String,

    // Operators
    Assign,
    Plus,
    Minus,
    Bang,
    Slash,
    Asterisk,

    AssignAdd,
    AssignSub,
    AssignMul,
    AssignDiv,

    Lt,
    Gt,
    Eq,
    NotEq,

    // Delimeters
    Comma,
    Semicolon,
    Colon,

    Lparen,
    Rparen,
    Lbrace,
    Rbrace,
    Lbracket,
    Rbracket,

    // Keywords
    Function,
    Let,
    If,
    Else,
    Return,
    True,
    False,
    For,
}

public static class KindExtensions
{

    /// <summary>
    /// Returns string value of kind value
    /// </summary>
    /// <param name="kind"></param>
    /// <returns>String value of kind</returns>
    /// <exception cref="ArgumentOutOfRangeException">On non existing kind</exception>
    public static string AsString(this Kind kind) => kind switch
    {
        Kind.Illegal => "ILLEGAL",
        Kind.Eof => "EOF",
        Kind.Ident => "IDENT",
        Kind.Int => "INT",
        Kind.String => "STRING",
        Kind.Assign => "=",
        Kind.Plus => "+",
        Kind.Minus => "-",
        Kind.Bang => "!",
        Kind.Slash => "/",
        Kind.Asterisk => "*",
        Kind.AssignAdd => "+=",
        Kind.AssignSub => "-=",
        Kind.AssignMul => "*=",
        Kind.AssignDiv => "/=",
        Kind.Lt => "<",
        Kind.Gt => ">",
        Kind.Eq => "==",
        Kind.NotEq => "!=",
        Kind.Comma => ",",
        Kind.Semicolon => ";",
        Kind.Colon => ":",
        Kind.Lparen => "(",
        Kind.Rparen => ")",
        Kind.Lbrace => "{",
        Kind.Rbrace => "}",
        Kind.Lbracket => "[",
        Kind.Rbracket => "]",
        Kind.Function => "FUNCTION",
        Kind.Let => "LET",
        Kind.If => "IF",
        Kind.Else => "ELSE",
        Kind.Return => "RETURN",
        Kind.True => "TRUE",
        Kind.False => "FALSE",
        Kind.For => "FOR",
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };
}