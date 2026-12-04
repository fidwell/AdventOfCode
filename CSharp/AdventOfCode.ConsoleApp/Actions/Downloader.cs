using System.Net;
using System.Net.Http.Headers;

namespace AdventOfCode.ConsoleApp.Actions;

internal static class Downloader
{
    internal static async Task Download(int? year, int? day)
    {
        var configuration = AocConfiguration.Get();

        if (string.IsNullOrWhiteSpace(configuration.SessionKey))
        {
            ConsoleWriter.Error("No session value provided.");
            return;
        }

        if (string.IsNullOrWhiteSpace(configuration.UserAgentName) ||
            string.IsNullOrWhiteSpace(configuration.UserUrl) ||
            string.IsNullOrWhiteSpace(configuration.UserEmail))
        {
            ConsoleWriter.Error("User agent data is not provided.");
            return;
        }

        if (year.HasValue)
        {
            if (day.HasValue)
            {
                using var client = CreateClient(configuration);
                await DownloadDay(client, configuration, year.Value, day.Value);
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

    internal static async Task DownloadInput(
        HttpClient client, string inputDirectoryPath,
        int year, int day, bool isVerbose = true)
    {
        var filename = Path.Combine(inputDirectoryPath, year.ToString(), $"puzzle{day.ToString().PadLeft(2, '0')}.txt");
        if (File.Exists(filename))
        {
            if (isVerbose)
            {
                ConsoleWriter.Error("File already exists.");
            }
            return;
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
        }
        else if (isVerbose)
        {
            ConsoleWriter.Error($"Couldn't download file. {(int)response.StatusCode}: {response.ReasonPhrase}");
        }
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

    private static async Task DownloadToday(AocConfiguration configuration)
    {
        ConsoleWriter.Info("Downloading today's input...");

        // New puzzles open at midnight UTC-5:00.
        var today = TimeZoneInfo.ConvertTime(DateTime.Now, TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time"));
        if (today.Month != 12 || !Utilities.IsValidDay(today.Year, today.Day))
        {
            ConsoleWriter.Error("Advent of Code is not active today.");
            return;
        }

        using var client = CreateClient(configuration);
        await DownloadDay(client, configuration, today.Year, today.Day);
    }

    private static async Task DownloadYear(AocConfiguration configuration, int year)
    {
        ConsoleWriter.Info($"Downloading all missing inputs for {year}...");
        using var client = CreateClient(configuration);
        foreach (var day in Utilities.DaysForYear(year))
        {
            await DownloadDay(client, configuration, year, day);
        }
    }

    private static async Task DownloadDay(HttpClient client, AocConfiguration configuration, int year, int day)
    {
        if (SetUpDirectories(configuration.InputDirectoryPath, year))
        {
            await DownloadInput(client, configuration.InputDirectoryPath, year, day);
        }
    }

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
