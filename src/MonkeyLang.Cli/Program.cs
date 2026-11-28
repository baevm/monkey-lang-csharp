using ConsoleAppFramework;
using MonkeyLang.Cli;
using MonkeyLang.Compiler;

sealed class ProgramCli
{
    public static void Main(string[] args)
    {
        ConsoleApp.Run(args, int ([Argument] string? path = null, bool repl = false) =>
        {
            if (path is not null)
            {
                var result = MonkeCli.ExecuteFile(path);
                if (result.Value is Err<string> error)
                {
                    Console.Error.WriteLine(error.Error);
                    return 1;
                }

                return 0;
            }

            Console.WriteLine($"Parsing {path}, repl: {repl}");

            if (repl == true)
            {
                MonkeCli.Start();
            }

            return 0;
        });
    }
}
