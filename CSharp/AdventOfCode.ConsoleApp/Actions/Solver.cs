using System.Diagnostics;
using AdventOfCode.Core.Input;
using AdventOfCode.Solvers;

namespace AdventOfCode.ConsoleApp.Actions;

internal static class Solver
{
    internal static async Task<int> Solve(int year, int? day, int? part, bool useExample, bool isVerbose)
    {
        var configuration = AocConfiguration.Get();
        if (day.HasValue)
        {
            return await RunSolver(configuration, year, day.Value, part, useExample, isVerbose);
        }

        var daysForYear = Utilities.DaysForYear(year);

        if (!daysForYear.Any())
        {
            ConsoleWriter.Error("No valid days for this year.");
            return 1;
        }

        var hadError = false;
        foreach (var d in daysForYear)
        {
            hadError |= await RunSolver(configuration, year, d, part, useExample, isVerbose) != 0;
        }
        return hadError ? 1 : 0;
    }

    private static async Task<int> RunSolver(AocConfiguration configuration,
        int year, int day, int? part, bool useExample, bool isVerbose)
    {
        var solver = PuzzleSolverFactory.Create(year, day, isVerbose);

        if (solver is null)
        {
            ConsoleWriter.Error($"Can't create a solver for {year} puzzle {day}.");
            return 1;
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
                return 1;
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
                return 1;
            }
        }

        return 0;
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
                using var client = Downloader.CreateClient(configuration);
                await Downloader.DownloadInput(client, configuration.InputDirectoryPath, year, day);
            }
            return DataReader.GetData(configuration.InputDirectoryPath, year, day, part, useExample);
        }
    }
}
