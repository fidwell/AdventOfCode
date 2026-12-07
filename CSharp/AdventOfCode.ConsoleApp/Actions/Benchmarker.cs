using System.Diagnostics;
using AdventOfCode.Infrastructure;
using AdventOfCode.Solvers;

namespace AdventOfCode.ConsoleApp.Actions;

internal static class Benchmarker
{
    internal static async Task<int> Run(int? year, int? day, DateUtilities dateUtilities)
    {
        var configuration = AocConfiguration.Get();
        if (!year.HasValue)
        {
            year = DateTime.Today.Year;
        }

        Console.WriteLine($"Running benchmarks for year {year}...");

        if (!Directory.Exists(configuration.InputDirectoryPath))
        {
            ConsoleWriter.Error($"Input directory not found: {configuration.InputDirectoryPath}");
            return 1;
        }

#if DEBUG
        ConsoleWriter.Error($"WARNING: Running benchmarks in debug mode.");
#endif

        ConsoleWriter.Write("┌─────┬──────┬────┬─────────────┬─────────────┬─────────────┬─────────────┐");
        ConsoleWriter.Write("│ Day │ Part │  n │ Mean time   │ Median time │ Min time    │ Max time    │");

        var aggregates = new List<Aggregate>();
        var days = day.HasValue ? [day.Value] : dateUtilities.ValidDaysForYear(year.Value);
        using var client = Downloader.CreateClient(configuration);
        var downloader = new InputDownloader(client);

        foreach (var d in days)
        {
            var solver = PuzzleSolverFactory.Create(year, d);
            if (solver is null)
            {
                continue;
            }

            var input = await GetInput(downloader, configuration.InputDirectoryPath, year.Value, d);
            if (input is null)
            {
                continue;
            }

            ConsoleWriter.Write("├─────┼──────┼────┼─────────────┼─────────────┼─────────────┼─────────────┤");

            var partOne = AggregateSolves(d, 1, () => solver.SolvePartOne(input));
            aggregates.AddRange(partOne);
            WritePartLine(d, 1, partOne);

            if (DateUtilities.HasPartTwo(year.Value, d))
            {
                var partTwo = AggregateSolves(d, 2, () => solver.SolvePartTwo(input));
                aggregates.AddRange(partTwo);
                WritePartLine(d, 2, partTwo);
            }
        }
        ConsoleWriter.Write("└─────┴──────┴────┴─────────────┴─────────────┴─────────────┴─────────────┘");

        aggregates = [.. aggregates.Where(a => a.Count > 0)];

        Console.WriteLine();
        ConsoleWriter.Write("┌─────────────────┬─────────────┬─────────────┬─────────────┬─────────────┐");
        ConsoleWriter.Write("│  ** OVERALL **  │ Mean time   │ Median time │ Min time    │ Max time    │");
        ConsoleWriter.Write("├─────────────────┼─────────────┼─────────────┼─────────────┼─────────────┤");

        WriteAggregateMean(aggregates, "Part 1 average ", a => a.Part == 1);
        WriteAggregateMean(aggregates, "Part 2 average ", a => a.Part == 2);
        WriteAggregateMean(aggregates, "Overall average", a => true);

        ConsoleWriter.Write("├─────────────────┼─────────────┼─────────────┼─────────────┼─────────────┤");

        WriteAggregateTotal(aggregates, "Part 1 total   ", a => a.Part == 1);
        WriteAggregateTotal(aggregates, "Part 2 total   ", a => a.Part == 2);
        WriteAggregateTotal(aggregates, "Overall total  ", a => true);

        ConsoleWriter.Write("└─────────────────┴─────────────┴─────────────┴─────────────┴─────────────┘");

        return 0;
    }

    private static async Task<string?> GetInput(InputDownloader downloader, string inputDirectoryPath, int year, int day)
    {
        DownloadResult result;
        try
        {
            result = await downloader.Download(inputDirectoryPath, year, day);
        }
        catch (HttpRequestException)
        {
            WriteSkippedDay(day, $"Download failed (network error)");
            return null;
        }

        if (result.HasInput)
        {
            return DataUtilities.GetPuzzleInput(inputDirectoryPath, year, day, 0, false);
        }

        WriteSkippedDay(day, result.Status switch
        {
            DownloadStatus.SessionExpired => "Session key is missing or expired.",
            DownloadStatus.NotYetAvailable => "Input is not available yet.",
            _ => $"Download failed ({(int?)result.StatusCode})"
        });
        return null;
    }

    private static void WriteSkippedDay(int day, string reason)
    {
        ConsoleWriter.Write("├─────┼──────┼────┼─────────────┼─────────────┼─────────────┼─────────────┤");
        ConsoleWriter.Write($"│  {day,2} │ {reason,-66}│");
    }

    private static void WriteAggregateMean(List<Aggregate> aggregates, string header, Func<Aggregate, bool> matcher)
    {
        var filtered = aggregates.Where(matcher);
        if (!filtered.Any())
        {
            return;
        }

        var averageMean = new TimeSpan((long)filtered.Average(a => a.Mean.Ticks));
        var averageMedian = new TimeSpan((long)filtered.Average(a => a.Median.Ticks));
        var averageMin = new TimeSpan((long)filtered.Average(a => a.Min.Ticks));
        var averageMax = new TimeSpan((long)filtered.Average(a => a.Max.Ticks));

        Console.Write($"│ {header} │ ");
        ConsoleWriter.WriteTime(averageMean);
        Console.Write(" │ ");
        ConsoleWriter.WriteTime(averageMedian);
        Console.Write(" │ ");
        ConsoleWriter.WriteTime(averageMin);
        Console.Write(" │ ");
        ConsoleWriter.WriteTime(averageMax);
        Console.WriteLine(" │");
    }

    private static void WriteAggregateTotal(List<Aggregate> aggregates, string header, Func<Aggregate, bool> matcher)
    {
        var part1TotalMean = new TimeSpan(aggregates.Where(matcher).Sum(a => a.Mean.Ticks));
        var part1TotalMedian = new TimeSpan(aggregates.Where(matcher).Sum(a => a.Median.Ticks));
        var part1TotalMin = new TimeSpan(aggregates.Where(matcher).Sum(a => a.Min.Ticks));
        var part1TotalMax = new TimeSpan(aggregates.Where(matcher).Sum(a => a.Max.Ticks));

        Console.Write($"│ {header} │ ");
        ConsoleWriter.WriteTime(part1TotalMean, false);
        Console.Write(" │ ");
        ConsoleWriter.WriteTime(part1TotalMedian, false);
        Console.Write(" │ ");
        ConsoleWriter.WriteTime(part1TotalMin, false);
        Console.Write(" │ ");
        ConsoleWriter.WriteTime(part1TotalMax, false);
        Console.WriteLine(" │");
    }

    private static Aggregate AggregateSolves(int day, int part, Func<object> action)
    {
        var results = new List<TimeSpan>();

        var stopwatch = new Stopwatch();
        stopwatch.Start();
        while (results.Count < 2 || (results.Count < 50 && stopwatch.Elapsed.TotalSeconds < 5))
        {
            try
            {
                results.Add(SolvePart(action));
            }
            catch (NotImplementedException)
            {
                return new Aggregate(day, part, 0, TimeSpan.Zero, TimeSpan.Zero, TimeSpan.Zero, TimeSpan.Zero);
            }
        }
        stopwatch.Stop();

        results.Sort();

        return new Aggregate(
            day, part,
            results.Count,
            Mean: new TimeSpan((long)results.Average(r => r.Ticks)),
            Median: results[results.Count / 2],
            results.Min(),
            results.Max());
    }

    private static TimeSpan SolvePart(Func<object> action)
    {
        var stopwatch = new Stopwatch();
        stopwatch.Start();
        action();
        stopwatch.Stop();
        return stopwatch.Elapsed;
    }

    private static void WritePartLine(int day, int part, Aggregate aggregate)
    {
        if (aggregate.Count == 0)
        {
            ConsoleWriter.Write($"│  {day,2} │ Could not run: solver not implemented.                            │");
            return;
        }

        Console.Write($"│  {day,2} │    {part} │ {aggregate.Count,2} │ ");
        ConsoleWriter.WriteTime(aggregate.Mean);
        Console.Write(" │ ");
        ConsoleWriter.WriteTime(aggregate.Median);
        Console.Write(" │ ");
        ConsoleWriter.WriteTime(aggregate.Min);
        Console.Write(" │ ");
        ConsoleWriter.WriteTime(aggregate.Max);
        Console.WriteLine(" │");
    }

    private record Aggregate(int Day, int Part, int Count, TimeSpan Mean, TimeSpan Median, TimeSpan Min, TimeSpan Max);
}
