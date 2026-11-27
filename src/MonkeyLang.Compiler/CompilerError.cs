using System.ComponentModel;

namespace MonkeyLang.Compiler;

public enum CompilerError
{
    [Description("Unknown compiler error")]
    Unknown,

    [Description("Undefined variable")]
    UndefinedVariable
}
