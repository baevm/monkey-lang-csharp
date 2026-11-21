using System.Text;

namespace MonkeyLang.Core.Parsing.Ast;

public sealed record Program
{
    public required List<Statement> Body { get; init; }

    public override string ToString()
    {
        var sb = new StringBuilder();

        Body.ForEach((stmt) =>
        {
            sb.Append(stmt.ToString());
        });

        return sb.ToString();
    }
}