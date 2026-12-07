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

        try
        {
            if (year.HasValue)
            {
                if (day.HasValue)
                {
                    using var client = CreateClient(configuration);
                    return await DownloadInput(client, configuration.InputDirectoryPath, year.Value, day.Value);
                }

                return await DownloadYear(configuration, year.Value, dateUtilities);
            }

            return await DownloadToday(configuration, dateUtilities);
        }
        catch (Exception exception) when (exception is DirectoryNotFoundException or HttpRequestException)
        {
            ConsoleWriter.Error(exception.Message);
            return 1;
        }
    }

    internal static string Describe(DownloadResult result) => result.Status switch
    {
        DownloadStatus.AlreadyExists => "File already exists.",
        DownloadStatus.Downloaded => "File successfully downloaded.",
        DownloadStatus.NotYetAvailable => "Input is not available yet. Try again later.",
        DownloadStatus.SessionExpired => "Session expired. Get a new session token and try again.",
        _ => $"Couldn't download file. {(int?)result.StatusCode}: {result.Reason}"
    };

    private static async Task<int> DownloadInput(
        AocClient client, string inputDirectoryPath,
        int year, int day)
    {
        var result = await new InputDownloader(client).Download(inputDirectoryPath, year, day);
        if (result.HasInput)
        {
            ConsoleWriter.Info(Describe(result));
            return 0;
        }

        ConsoleWriter.Error(Describe(result));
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
        return await DownloadInput(client, configuration.InputDirectoryPath, today.Year, today.Day);
    }

    private static async Task<int> DownloadYear(AocConfiguration configuration, int year, DateUtilities dateUtilities)
    {
        ConsoleWriter.Info($"Downloading all missing inputs for {year}...");
        using var client = CreateClient(configuration);
        foreach (var day in dateUtilities.ValidDaysForYear(year))
        {
            var result = await DownloadInput(client, configuration.InputDirectoryPath, year, day);
            if (result != 0)
            {
                return result;
            }
        }

        return 0;
    }

    internal static AocClient CreateClient(AocConfiguration configuration) =>
        AocClient.Create(configuration.SessionKey,
            configuration.UserAgentName,
            configuration.UserUrl,
            configuration.UserEmail);
}
