using System.Net;

namespace AdventOfCode.Infrastructure;

public sealed class InputDownloader(AocClient client)
{
    public async Task<DownloadResult> Download(string inputDirectoryPath, int year, int day)
    {
        var path = FileUtilities.GetInputFilePath(inputDirectoryPath, year, day);
        if (File.Exists(path))
        {
            return new(DownloadStatus.AlreadyExists, null, null);
        }

        FileUtilities.SetUpDirectories(inputDirectoryPath, year);
        var response = await client.DownloadInput(year, day);
        if (!response.WasSuccess)
        {
            return new(ToStatus(response.StatusCode), response.StatusCode, response.StatusText);
        }

        await File.WriteAllTextAsync(path, response.InputText);
        return new(DownloadStatus.Downloaded, null, null);
    }

    private static DownloadStatus ToStatus(HttpStatusCode statusCode) =>
        statusCode switch
        {
            HttpStatusCode.BadRequest => DownloadStatus.SessionExpired,
            HttpStatusCode.NotFound => DownloadStatus.NotYetAvailable,
            _ => DownloadStatus.Failed
        };
}
