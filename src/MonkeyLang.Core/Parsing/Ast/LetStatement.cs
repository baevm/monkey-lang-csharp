using System.Text;

namespace MonkeyLang.Core.Parsing.Ast;

public sealed record LetStatement
{
    public required Identifier Name { get; init; }
    public Expression? Value { get; init; }

    public override string ToString()
    {
        var sb = new StringBuilder();

        sb.Append($"let {Name.ToString()} = ");

        if (Value is not null)
        {
            sb.Append(Value.ToString());
        }

        sb.Append(';');

        return sb.ToString();
    }
}