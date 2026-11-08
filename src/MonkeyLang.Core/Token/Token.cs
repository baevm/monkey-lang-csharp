namespace MonkeyLang.Core.Token;

public record Token
{
    public Kind Kind { get; }
    public string Value { get; }

    public Token()
    {
        Kind = Kind.Eof;
        Value = "\0";
    }

    public Token(Kind kind, string value)
    {
        Kind = kind;
        Value = value;
    }

    public Token(Kind kind)
    {
        Kind = kind;
        Value = kind.AsString();
    }

    public static Kind CheckIdentifier(string identifier)
    {
        return identifier switch
        {
            "function" => Kind.Function,
            "let" => Kind.Let,
            "if" => Kind.If,
            "else" => Kind.Else,
            "return" => Kind.Return,
            "true" => Kind.True,
            "false" => Kind.False,
            "for" => Kind.For,
            _ => Kind.Ident,
        };
    }
}