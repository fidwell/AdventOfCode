using System.Text;
using AdventOfCode.Infrastructure;

namespace AdventOfCode.ConsoleApp.Actions;

internal static class Downloader
{
    internal static async Task<int> Download(int? year, int? day, DateUtilities dateUtilities)
    {
        var configuration = AocConfiguration.Get();

        if (string.IsNullOrWhiteSpace(configuration.SessionKey))
        {
            ConsoleWriter.Error("No session value provided.");
            return 1;
        }

        if (string.IsNullOrWhiteSpace(configuration.UserAgentName) ||
            string.IsNullOrWhiteSpace(configuration.UserUrl) ||
            string.IsNullOrWhiteSpace(configuration.UserEmail))
        {
            ConsoleWriter.Error("User agent data is not provided.");
            return 1;
        }

        if (year.HasValue)
        {
            if (day.HasValue)
            {
                using var client = CreateClient(configuration);
                return await DownloadDay(client, configuration, year.Value, day.Value);
            }

            return await DownloadYear(configuration, year.Value, dateUtilities);
        }

        return await DownloadToday(configuration, dateUtilities);
    }

    internal static async Task<int> DownloadInput(
        AocClient client, string inputDirectoryPath,
        int year, int day, bool isVerbose = true)
    {
        var filename = FileUtilities.GetInputFilePath(inputDirectoryPath, year, day);
        if (File.Exists(filename))
        {
            if (isVerbose)
            {
                ConsoleWriter.Info("File already exists.");
            }
            return 0;
        }

        var response = await client.DownloadInput(year, day);

        if (response.WasSuccess)
        {
            using var file = new FileStream(filename, FileMode.Create, FileAccess.Write, FileShare.None);
            var bytes = new UTF8Encoding().GetBytes(response.InputText);
            file.Write(bytes);

            if (isVerbose)
            {
                ConsoleWriter.Info("File successfully downloaded.");
            }
            return 0;
        }
        else if (isVerbose)
        {
            ConsoleWriter.Error($"Couldn't download file. {(int)response.StatusCode}: {response.StatusText}");
        }
        return 1;
    }

    private static async Task<int> DownloadToday(AocConfiguration configuration, DateUtilities dateUtilities)
    {
        ConsoleWriter.Info("Downloading today's input...");

        var today = dateUtilities.TodayEST();
        if (today.Month != 12 || !dateUtilities.IsValidDay(today.Year, today.Day))
        {
            ConsoleWriter.Error("Advent of Code is not active today.");
            return 1;
        }

        using var client = CreateClient(configuration);
        return await DownloadDay(client, configuration, today.Year, today.Day);
    }

    private static async Task<int> DownloadYear(AocConfiguration configuration, int year, DateUtilities dateUtilities)
    {
        ConsoleWriter.Info($"Downloading all missing inputs for {year}...");
        using var client = CreateClient(configuration);
        foreach (var day in dateUtilities.ValidDaysForYear(year))
        {
            var result = await DownloadDay(client, configuration, year, day);
            if (result != 0)
            {
                return result;
            }
        }

        return 0;
    }

    private static async Task<int> DownloadDay(AocClient client, AocConfiguration configuration, int year, int day) =>
        FileUtilities.SetUpDirectories(configuration.InputDirectoryPath, year)
            ? await DownloadInput(client, configuration.InputDirectoryPath, year, day)
            : 1;

    internal static AocClient CreateClient(AocConfiguration configuration) =>
        new(configuration.SessionKey,
            configuration.UserAgentName,
            configuration.UserUrl,
            configuration.UserEmail);
}
