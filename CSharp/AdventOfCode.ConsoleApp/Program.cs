using AdventOfCode.ConsoleApp;

internal class Program
{
    private static async Task<int> Main(string[] args)
    {
        ConsoleWriter.Write(" ** Advent of Code utility helper ** ", ConsoleColor.Yellow);

        var rootCommand = CommandSetup.CreateRootCommand();
        return await rootCommand.Parse(args).InvokeAsync();
    }
}
