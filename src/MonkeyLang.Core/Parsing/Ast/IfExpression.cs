using System.Text;

namespace MonkeyLang.Core.Parsing.Ast;

public sealed record IfExpression
{
    public Expression Condition { get; init; }
    public required BlockStatement Consequence { get; init; }
    public BlockStatement? Alternative { get; init; }

    public override string ToString()
    {
        var sb = new StringBuilder();

        sb.Append($"if {Condition} {Consequence}");

        if (Alternative is not null)
        {
            sb.Append($"else {Alternative}");
        }

        return sb.ToString();
    }
}