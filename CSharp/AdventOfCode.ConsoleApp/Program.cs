using System.Diagnostics;
using AdventOfCode;
using AdventOfCode.ConsoleApp;
using AdventOfCode.Core.Input;
using AdventOfCode.Solvers;

internal class Program
{
    private static async Task Main(string[] args)
    {
        ConsoleWriter.Write(" ** Advent of Code utility helper ** ", ConsoleColor.Yellow);

        var cliArgs = ParseArgs(args);
        await Run(cliArgs);

        if (cliArgs.ContainsKey("wait-to-exit"))
        {
            Console.WriteLine($"{Environment.NewLine}Press any key to close this window . . .");
            Console.ReadKey();
        }
    }

    private static async Task Run(Dictionary<string, string> cliArgs)
    {
        if (!cliArgs.TryGetValue("action", out string? action))
        {
            ConsoleWriter.Error("No CLI action provided.");
            return;
        }

        var configuration = AocConfiguration.Get();

        int year = 0;
        int? day = null, part = null;

        if (cliArgs.TryGetValue("year", out string? yearStr))
        {
            if (!int.TryParse(yearStr, out year) || !Utilities.IsValidYear(year))
            {
                ConsoleWriter.Error($"Invalid value '{yearStr}' for year.");
                return;
            }
        }
        else if (action != "download-today")
        {
            ConsoleWriter.Error($"Year value not provided.");
            return;
        }

        if (cliArgs.TryGetValue("day", out string? dayStr))
        {
            day = TryParseNullable(dayStr);

            if (!string.IsNullOrWhiteSpace(dayStr) &&
                (!day.HasValue || !Utilities.IsValidDay(year, day.Value)))
            {
                ConsoleWriter.Error($"Invalid values '{yearStr}' and '{dayStr}' for year and day.");
                return;
            }
        }

        if (cliArgs.TryGetValue("part", out string? partStr))
        {
            if (!day.HasValue)
            {
                ConsoleWriter.Error($"Day value not provided.");
                return;
            }

            part = TryParseNullable(partStr);

            if (!string.IsNullOrWhiteSpace(partStr) && part != 1 && part != 2)
            {
                ConsoleWriter.Error($"Invalid value '{partStr}' for part.");
                return;
            }
        }

        switch (action)
        {
            case "download-today":
                await DownloadToday(configuration);
                break;
            case "download-day":
                ConsoleWriter.Info($"Downloading input for {year} day {day}...");
                await DownloadDay(configuration, year, day);
                return;
            case "download-year":
                await DownloadYear(configuration, year);
                break;
            case "benchmark":
                await Benchmark(configuration, year, day);
                break;
            case "run":
            case "solve":
                await Solve(configuration, year, day, part, cliArgs.ContainsKey("example"), cliArgs.ContainsKey("verbose"));
                break;
            default:
                ConsoleWriter.Error("Invalid program argument.");
                break;
        }
    }

    private static Dictionary<string, string> ParseArgs(string[] args)
    {
        var cliArgs = new Dictionary<string, string>();
        for (var i = 0; i < args.Length; i++)
        {
            if (args[i].StartsWith("--") && args.Length > i + 1)
            {
                cliArgs.TryAdd(args[i][2..], args[i + 1]);
                i++;
            }
            else if (args[i].StartsWith('-'))
            {
                cliArgs.TryAdd(args[i][1..], string.Empty);
            }
        }

        return cliArgs;
    }

    private static async Task RunSolver(AocConfiguration configuration, int year, int day, int? part, bool useExample, bool printOutput)
    {
        var solver = PuzzleSolverFactory.Create(year, day, printOutput);

        if (solver is null)
        {
            ConsoleWriter.Error($"Can't create a solver for {year} puzzle {day}.");
            return;
        }

        if (part.HasValue)
        {
            try
            {
                ConsoleWriter.Info($"Solving day {day} part {part}...");
                var input = await GetData(configuration, year, day, part.Value, useExample);
                var stopwatch = new Stopwatch();
                stopwatch.Start();
                var result = part.Value == 1
                    ? solver.SolvePartOne(input)
                    : solver.SolvePartTwo(input);
                stopwatch.Stop();
                ConsoleWriter.Answer(part.Value, result, stopwatch.Elapsed);
            }
            catch (Exception e)
            {
                ConsoleWriter.Error(e.Message);
            }
        }
        else
        {
            try
            {
                var stopwatch = new Stopwatch();

                ConsoleWriter.Info($"Solving day {day} part 1...");
                var input1 = await GetData(configuration, year, day, 1, useExample);
                stopwatch.Start();
                var answer1 = solver.SolvePartOne(input1);
                stopwatch.Stop();
                ConsoleWriter.Answer(1, answer1, stopwatch.Elapsed);

                if (Utilities.HasPartTwo(year, day))
                {
                    ConsoleWriter.Info($"Solving day {day} part 2...");
                    var input2 = await GetData(configuration, year, day, 2, useExample);
                    stopwatch.Restart();
                    var answer2 = solver.SolvePartTwo(input2);
                    stopwatch.Stop();
                    ConsoleWriter.Answer(2, answer2, stopwatch.Elapsed);
                }
            }
            catch (Exception e)
            {
                ConsoleWriter.Error(e.Message);
            }
        }
    }

    private static async Task DownloadToday(AocConfiguration configuration)
    {
        ConsoleWriter.Info("Downloading today's input...");

        var today = DateTime.Now;
        if (today.Month != 12 || !Utilities.IsValidDay(today.Year, today.Day))
        {
            ConsoleWriter.Error("Advent of Code is not active today.");
            return;
        }

        await DownloadInner(configuration, today.Year, today.Day);
    }

    private static async Task DownloadDay(AocConfiguration configuration, int year, int? day)
    {
        if (!day.HasValue || !Utilities.IsValidDay(year, day.Value))
        {
            ConsoleWriter.Error($"Invalid day: {day}");
            return;
        }

        await DownloadInner(configuration, year, day.Value);
    }

    private static async Task DownloadYear(AocConfiguration configuration, int year)
    {
        ConsoleWriter.Info($"Downloading all missing inputs for {year}...");
        foreach (var day in Utilities.DaysForYear(year))
        {
            await DownloadDay(configuration, year, day);
        }
    }

    private static async Task DownloadInner(AocConfiguration configuration, int year, int day)
    {
        if (string.IsNullOrWhiteSpace(configuration.SessionKey))
        {
            ConsoleWriter.Error("No session value provided.");
            return;
        }

        if (Downloader.SetUpDirectories(configuration.InputDirectoryPath, year))
        {
            await Downloader.DownloadInput(configuration, year, day);
        }
    }

    private static async Task Benchmark(AocConfiguration configuration, int year, int? day) =>
        await Benchmarker.Run(configuration, year, day);

    private static async Task Solve(AocConfiguration configuration, int year, int? day, int? part, bool example, bool verbose)
    {
        if (day.HasValue)
        {
            await RunSolver(configuration, year, day.Value, part, example, verbose);
        }
        else
        {
            var daysForYear = Utilities.DaysForYear(year);

            if (!daysForYear.Any())
            {
                ConsoleWriter.Error("No valid days for this year.");
                return;
            }

            foreach (var d in daysForYear)
            {
                await RunSolver(configuration, year, d, part, example, verbose);
            }
        }
    }

    private static int? TryParseNullable(string val) =>
        int.TryParse(val, out int outValue) ? outValue : null;

    private static async Task<string> GetData(AocConfiguration configuration, int year, int day, int part, bool useExample)
    {
        try
        {
            return DataReader.GetData(configuration.InputDirectoryPath, year, day, part, useExample);
        }
        catch (FileNotFoundException) when (!useExample)
        {
            if (Downloader.SetUpDirectories(configuration.InputDirectoryPath, year))
            {
                await Downloader.DownloadInput(configuration, year, day);
            }
            return DataReader.GetData(configuration.InputDirectoryPath, year, day, part, useExample);
        }
    }
}
