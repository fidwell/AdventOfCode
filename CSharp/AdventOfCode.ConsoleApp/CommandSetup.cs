using System.CommandLine;
using System.CommandLine.Parsing;
using AdventOfCode.ConsoleApp.Actions;
using AdventOfCode.Infrastructure;

namespace AdventOfCode.ConsoleApp;

internal static class CommandSetup
{
    internal static RootCommand CreateRootCommand()
    {
        var dateUtilities = new DateUtilities(TimeProvider.System);

        Command runCommand = new("run", "Run solvers for a year, day, or part");
        Option<int?> runYearOption = CreateYearOption(
            "Year to run. Omit to run for today.", dateUtilities);
        Option<int?> runDayOption = CreateDayOption("Day to run; requires --year. Omit to run every valid day of the specified year");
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
            if (year.HasValue && day.HasValue && !dateUtilities.IsValidDay(year.Value, day.Value))
            {
                result.AddError($"Day '{day}' is not valid for year {year}.");
            }
        });
        runCommand.Validators.Add(result =>
        {
            if (result.GetResult(runDayOption) is not null &&
                result.GetResult(runYearOption) is null)
            {
                result.AddError("--day requires --year.");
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
        runCommand.SetAction((parseResult, cancellationToken) => Solver.Solve(
            parseResult.GetValue(runYearOption),
            parseResult.GetValue(runDayOption),
            parseResult.GetValue(partOption),
            parseResult.GetValue(exampleOption),
            parseResult.GetValue(verboseOption),
            dateUtilities));

        Command downloadCommand = new("download", "Download puzzle input for today, a specific day, or the entire specified year");
        Option<int?> downloadYearOption = CreateYearOption(
            "Year to download. Omit to download for today", dateUtilities);
        Option<int?> downloadDayOption = CreateDayOption("Day to download; requires --year. Omit to download every valid day of the specified year");
        downloadCommand.Options.Add(downloadYearOption);
        downloadCommand.Options.Add(downloadDayOption);
        downloadCommand.Validators.Add(result => ValidateYearAndDay(
            result, downloadYearOption, downloadDayOption, dateUtilities));
        downloadCommand.SetAction((parseResult, cancellationToken) => Downloader.Download(
            parseResult.GetValue(downloadYearOption),
            parseResult.GetValue(downloadDayOption),
            dateUtilities));

        Command benchmarkCommand = new("benchmark", "Run performance benchmarks for a specific day or an entire year");
        Option<int?> benchmarkYearOption = CreateYearOption(
            "Year to benchmark. Omit to benchmark the current year", dateUtilities);
        Option<int?> benchmarkDayOption = CreateDayOption("Day to benchmark; requires --year. Omit to benchmark every valid day of the specified year");
        benchmarkCommand.Options.Add(benchmarkYearOption);
        benchmarkCommand.Options.Add(benchmarkDayOption);
        benchmarkCommand.Validators.Add(result => ValidateYearAndDay(
            result, benchmarkYearOption, benchmarkDayOption, dateUtilities));
        benchmarkCommand.SetAction((parseResult, cancellationToken) => Benchmarker.Run(
            parseResult.GetValue(benchmarkYearOption),
            parseResult.GetValue(benchmarkDayOption),
            dateUtilities));

        RootCommand rootCommand = [with("CLI for Advent of Code")];
        rootCommand.Subcommands.Add(runCommand);
        rootCommand.Subcommands.Add(downloadCommand);
        rootCommand.Subcommands.Add(benchmarkCommand);

        return rootCommand;
    }

    private static void ValidateYearAndDay(
        CommandResult result,
        Option<int?> optionalYearOption,
        Option<int?> dayOption,
        DateUtilities dateUtilities)
    {
        if (result.GetResult(dayOption) is not null && result.GetResult(optionalYearOption) is null)
        {
            result.AddError("--day requires --year.");
        }

        var year = result.GetValue(optionalYearOption);
        var day = result.GetValue(dayOption);
        if (year.HasValue && day.HasValue && !dateUtilities.IsValidDay(year.Value, day.Value))
        {
            result.AddError($"Day '{day}' is not valid for year {year}.");
        }
    }

    private static Option<int?> CreateYearOption(string description, DateUtilities dateUtilities)
    {
        Option<int?> yearOption = new("--year", "-y")
        {
            Description = description
        };
        yearOption.Validators.Add(result =>
        {
            var year = result.GetValueOrDefault<int>();
            if (!dateUtilities.IsValidYear(year))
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
}
