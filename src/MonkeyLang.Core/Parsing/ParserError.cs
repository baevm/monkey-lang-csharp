using MonkeyLang.Core.Lexing;

namespace MonkeyLang.Core.Parsing;

public sealed record InfoPosition(int Line, int Column);

public readonly union ParserError(
    UnexpectedToken,
    MissingPrefixParseFn,
    CouldNotParseInteger
)
{
    public override string ToString() => Value?.ToString() ?? "";
}

public sealed record UnexpectedToken(Kind? Expected, Kind Got, InfoPosition Info)
{
    public override string ToString() => Expected is not null
        ? $"SyntaxError(Line: {Info.Line}, Column: {Info.Column}): Expected next token to be '{Expected}', got '{Got}' instead"
        : $"SyntaxError(Line: {Info.Line}, Column: {Info.Column}): Unexpected token: '{Got}'";
};

public sealed record MissingPrefixParseFn(Kind Kind)
{
    public override string ToString() => $"No prefix parse function found for: '{Kind}'";
};

public sealed record CouldNotParseInteger(string Value)
{
    public override string ToString() => $"Could not parse '{Value}' as integer";
};