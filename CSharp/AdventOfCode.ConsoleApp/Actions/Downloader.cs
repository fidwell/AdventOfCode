using System.Net;
using System.Net.Http.Headers;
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
        HttpClient client, string inputDirectoryPath,
        int year, int day, bool isVerbose = true)
    {
        var filename = Path.Combine(inputDirectoryPath, year.ToString(), $"puzzle{day.ToString().PadLeft(2, '0')}.txt");
        if (File.Exists(filename))
        {
            if (isVerbose)
            {
                ConsoleWriter.Info("File already exists.");
            }
            return 0;
        }

        // Prevent hammering the site
        await Task.Delay(TimeSpan.FromSeconds(1));

        using var response = await client.GetAsync($"/{year}/day/{day}/input");

        if (response.IsSuccessStatusCode)
        {
            using var stream = await response.Content.ReadAsStreamAsync();
            using var file = new FileStream(filename, FileMode.Create, FileAccess.Write, FileShare.None);
            await stream.CopyToAsync(file);
            if (isVerbose)
            {
                ConsoleWriter.Info("File successfully downloaded.");
            }
            return 0;
        }
        else if (isVerbose)
        {
            ConsoleWriter.Error($"Couldn't download file. {(int)response.StatusCode}: {response.ReasonPhrase}");
        }
        return 1;
    }

    internal static bool SetUpDirectories(string inputDirectory, int year, bool isVerbose = true)
    {
        if (!Directory.Exists(inputDirectory))
        {
            if (isVerbose)
            {
                ConsoleWriter.Error("Couldn't find root input directory.");
            }
            return false;
        }

        var thisYearDirectory = Path.Join(inputDirectory, year.ToString());
        if (!Directory.Exists(thisYearDirectory))
        {
            if (isVerbose)
            {
                ConsoleWriter.Info($"Creating new directory for {year}...");
            }
            Directory.CreateDirectory(thisYearDirectory);
        }
        return true;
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

    private static async Task<int> DownloadDay(HttpClient client, AocConfiguration configuration, int year, int day) =>
        SetUpDirectories(configuration.InputDirectoryPath, year)
            ? await DownloadInput(client, configuration.InputDirectoryPath, year, day)
            : 1;

    internal static HttpClient CreateClient(AocConfiguration configuration)
    {
        var uri = new Uri("https://adventofcode.com");
        var cookies = new CookieContainer();
        cookies.Add(uri, new Cookie("session", configuration.SessionKey));
        var handler = new HttpClientHandler() { CookieContainer = cookies };
        var client = new HttpClient(handler) { BaseAddress = uri };

        client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue(configuration.UserAgentName, "1.0"));
        client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue($"(+{configuration.UserUrl}; {configuration.UserEmail})"));
        return client;
    }
}
