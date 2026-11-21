using ConsoleAppFramework;
using MonkeyLang.Cli;

sealed class Program
{
    public static void Main(string[] args)
    {
        ConsoleApp.Run(args, ([Argument] string? path = null, bool repl = false) =>
        {
            Console.WriteLine($"Parsing {path}, repl: {repl}");

            var cli = new MonkeCli();

            if (path is not null)
            {
                var res = MonkeCli.ExecuteFile(path);

                return;
            }

            if (repl == true)
            {
                MonkeCli.Start();
            }
        });
    }
}