using System.Text;

namespace MonkeyLang.Core.Parsing.Ast;

public sealed record ReturnStatement
{
    public required Expression? ReturnValue { get; init; }

    public override string ToString()
    {
        var sb = new StringBuilder();

        sb.Append("return");

        if (ReturnValue is not null)
        {
            sb.Append($" {ReturnValue}");
        }

        sb.Append(';');

        return sb.ToString();
    }
}