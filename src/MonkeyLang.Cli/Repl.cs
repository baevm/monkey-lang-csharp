namespace MonkeyLang.Cli;

sealed class MonkeCli
{
    public MonkeCli() { }

    public static void Start()
    {
        Console.WriteLine("Welcome to Monke programming language!");

        StartCompiler();
    }

    private static void StartCompiler()
    {
        while (true) { }
    }

    public static string ExecuteFile(string path)
    {
        return "";
    }
}