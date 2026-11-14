namespace MonkeyLang.Core.Parsing.Ast;

public sealed record BlockStatement
{
    public required Statement[] Statements { get; init; }

    public override string ToString()
    {
        var str = Statements.Select((st) => st.ToString());

        return string.Join(' ', str);
    }
}