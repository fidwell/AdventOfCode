using System.Diagnostics;
using AdventOfCode.Core.Input;
using AdventOfCode.Infrastructure;
using AdventOfCode.Solvers;

namespace AdventOfCode.ConsoleApp.Actions;

internal static class Solver
{
    internal static async Task<int> Solve(int? year, int? day, int? part,
        bool useExample, bool isVerbose, DateUtilities dateUtilities)
    {
        var configuration = AocConfiguration.Get();

        if (!year.HasValue)
        {
            var today = dateUtilities.TodayEST();
            year = today.Year;
            day = today.Day;

            if (today.Month != 12 || !dateUtilities.IsValidDay(year.Value, day.Value))
            {
                ConsoleWriter.Error("Advent of Code is not active today.");
                return 1;
            }
        }

        if (day.HasValue)
        {
            return await RunSolver(configuration, year.Value, day.Value, part, useExample, isVerbose);
        }

        var daysForYear = dateUtilities.ValidDaysForYear(year.Value);

        if (!daysForYear.Any())
        {
            ConsoleWriter.Error("No valid days for this year.");
            return 1;
        }

        var hadError = false;
        foreach (var d in daysForYear)
        {
            hadError |= await RunSolver(configuration, year.Value, d, part, useExample, isVerbose) != 0;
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

        IEnumerable<int> partsToRun = part.HasValue
            ? [part.Value]
            : DateUtilities.HasPartTwo(year, day)
                ? [1, 2]
                : [1];

        foreach (var partToRun in partsToRun)
        {
            try
            {
                await RunSolverPart(configuration, partToRun == 1 ? solver.SolvePartOne : solver.SolvePartTwo,
                    year, day, partToRun, useExample);
            }
            catch (Exception e)
            {
                ConsoleWriter.Error(e.Message);
                return 1;
            }
        }

        return 0;
    }

    private static async Task RunSolverPart(
        AocConfiguration configuration,
        Func<string, object> solverFunc,
        int year, int day, int part, bool useExample)
    {
        var stopwatch = new Stopwatch();
        ConsoleWriter.Info($"Solving day {day} part {part}...");
        var input = await GetData(configuration, year, day, part, useExample);
        stopwatch.Start();
        var answer = solverFunc(input);
        stopwatch.Stop();
        ConsoleWriter.Answer(part, answer, stopwatch.Elapsed);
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
