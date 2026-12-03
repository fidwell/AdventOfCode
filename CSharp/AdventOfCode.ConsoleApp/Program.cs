using System.CommandLine;
using System.CommandLine.Parsing;
using System.Diagnostics;
using AdventOfCode;
using AdventOfCode.ConsoleApp;
using AdventOfCode.Core.Input;
using AdventOfCode.Solvers;

internal class Program
{
    private static async Task<int> Main(string[] args)
    {
        ConsoleWriter.Write(" ** Advent of Code utility helper ** ", ConsoleColor.Yellow);

        Command runCommand = new("run", "Run solvers for a year, day, or part");
        Option<int> runYearOption = CreateYearOption<int>("Year to run", required: true);
        Option<int?> runDayOption = CreateDayOption("Day to run. Omit to run every valid day of the specified year");
        Option<int?> partOption = new("--part", "-p")
        {
            Description = "Part to run; requires --day. Omit to run both parts"
        };
        partOption.AcceptOnlyFromAmong("1", "2");
        Option<bool> exampleOption = new("--example", "-e")
        {
            Description = "Use the example input instead of the real input"
        };
        Option<bool> verboseOption = new("--verbose", "-v")
        {
            Description = "Print additional logging information"
        };
        runCommand.Aliases.Add("solve");
        runCommand.Options.Add(runYearOption);
        runCommand.Options.Add(runDayOption);
        runCommand.Options.Add(partOption);
        runCommand.Options.Add(exampleOption);
        runCommand.Options.Add(verboseOption);
        runCommand.Validators.Add(result =>
        {
            var year = result.GetValue(runYearOption);
            var day = result.GetValue(runDayOption);
            if (day.HasValue && !Utilities.IsValidDay(year, day.Value))
            {
                result.AddError($"Day '{day}' is not valid for year {year}.");
            }
        });
        runCommand.Validators.Add(result =>
        {
            if (result.GetResult(partOption) is not null &&
                result.GetResult(runDayOption) is null)
            {
                result.AddError("--part requires --day.");
            }
        });
        runCommand.SetAction((parseResult, cancellationToken) => Solve(
            parseResult.GetValue(runYearOption),
            parseResult.GetValue(runDayOption),
            parseResult.GetValue(partOption),
            parseResult.GetValue(exampleOption),
            parseResult.GetValue(verboseOption)));

        Command downloadCommand = new("download", "Download puzzle input for today, a specific day, or the entire specified year");
        Option<int?> downloadYearOption = CreateYearOption<int?>("Year to download. Omit to download for today");
        Option<int?> downloadDayOption = CreateDayOption("Day to download; requires --year. Omit to download every valid day of the specified year");
        downloadCommand.Options.Add(downloadYearOption);
        downloadCommand.Options.Add(downloadDayOption);
        downloadCommand.Validators.Add(result => ValidateYearAndDay(result, downloadYearOption, downloadDayOption));
        downloadCommand.SetAction((parseResult, cancellationToken) => Download(
            parseResult.GetValue(downloadYearOption),
            parseResult.GetValue(downloadDayOption)));

        Command benchmarkCommand = new("benchmark", "Run performance benchmarks for a specific day or an entire year");
        Option<int?> benchmarkYearOption = CreateYearOption<int?>("Year to benchmark. Omit to benchmark the current today");
        Option<int?> benchmarkDayOption = CreateDayOption("Day to benchmark; requires --year. Omit to benchmark every valid day of the specified year");
        benchmarkCommand.Options.Add(benchmarkYearOption);
        benchmarkCommand.Options.Add(benchmarkDayOption);
        benchmarkCommand.Validators.Add(result => ValidateYearAndDay(result, benchmarkYearOption, benchmarkDayOption));
        benchmarkCommand.SetAction((parseResult, cancellationToken) => Benchmarker.Run(
            AocConfiguration.Get(),
            parseResult.GetValue(benchmarkYearOption),
            parseResult.GetValue(benchmarkDayOption)));

        RootCommand rootCommand = [with("CLI for Advent of Code")];
        rootCommand.Subcommands.Add(runCommand);
        rootCommand.Subcommands.Add(downloadCommand);
        rootCommand.Subcommands.Add(benchmarkCommand);

        return await rootCommand.Parse(args).InvokeAsync();
    }

    private static void ValidateYearAndDay(CommandResult result,
        Option<int?> optionalYearOption, Option<int?> dayOption)
    {
        if (result.GetResult(dayOption) is not null && result.GetResult(optionalYearOption) is null)
        {
            result.AddError("--day requires --year.");
        }

        var year = result.GetValue(optionalYearOption);
        var day = result.GetValue(dayOption);
        if (year.HasValue && day.HasValue && !Utilities.IsValidDay(year.Value, day.Value))
        {
            result.AddError($"Day '{day}' is not valid for year {year}.");
        }
    }

    private static Option<T> CreateYearOption<T>(string description, bool required = false)
    {
        Option<T> yearOption = new("--year", "-y")
        {
            Description = description,
            Required = required
        };
        yearOption.Validators.Add(result =>
        {
            var year = result.GetValueOrDefault<int>();
            if (!Utilities.IsValidYear(year))
            {
                result.AddError($"Year '{year}' is not valid.");
            }
        });
        return yearOption;
    }

    private static Option<int?> CreateDayOption(string description) => new("--day", "-d")
    {
        Description = description
    };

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

    private static async Task Download(int? year, int? day)
    {
        var configuration = AocConfiguration.Get();
        if (year.HasValue)
        {
            if (day.HasValue)
            {
                await DownloadInner(configuration, year.Value, day.Value);
            }
            else
            {
                await DownloadYear(configuration, year.Value);
            }
        }
        else
        {
            await DownloadToday(configuration);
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

    private static async Task DownloadYear(AocConfiguration configuration, int year)
    {
        ConsoleWriter.Info($"Downloading all missing inputs for {year}...");
        foreach (var day in Utilities.DaysForYear(year))
        {
            await DownloadInner(configuration, year, day);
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

    private static async Task Solve(int year, int? day, int? part, bool example, bool verbose)
    {
        var configuration = AocConfiguration.Get();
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
