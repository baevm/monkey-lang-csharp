using MonkeyLang.Core.Lexing;

namespace MonkeyLang.Core.Parsing;

public sealed record InfoPosition(uint Line, uint Column);

public readonly union ParserError(
    UnexpectedToken,
    MissingPrefixParseFn,
    CouldNotParseInteger
)
{
    public override string ToString() => Value?.ToString() ?? "";
}

public sealed record UnexpectedToken
{
    public Kind? Expected { get; init; }
    public Kind Got { get; init; }
    public required InfoPosition Info { get; init; }

    public override string ToString() => Expected is Kind expected
        ? $"SyntaxError(Line: {Info.Line}, Column: {Info.Column}): Expected next token to be '{expected.AsString()}', got '{Got.AsString()}' instead"
        : $"SyntaxError(Line: {Info.Line}, Column: {Info.Column}): Unexpected token: '{Got.AsString()}'";
};

public sealed record MissingPrefixParseFn(Kind Kind)
{
    public override string ToString() => $"No prefix parse function found for: '{Kind}'";
};

public sealed record CouldNotParseInteger(string Value)
{
    public override string ToString() => $"Could not parse '{Value}' as integer";
};