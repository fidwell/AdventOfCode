using System.Net;
using AdventOfCode.Infrastructure;
using Microsoft.Extensions.Time.Testing;

namespace AdventOfCode.Tests.InfrastructureTests;

[TestClass]
public class InputDownloaderTests
{
    [TestMethod]
    public async Task Download_WhenTheFileExists_SendsNoRequest()
    {
        using var directory = new TemporaryDirectory();
        directory.WriteFile("existing", "2026", "puzzle07.txt");
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, "downloaded");
        using var httpClient = new HttpClient(handler);
        using var client = new AocClient(httpClient, new FakeTimeProvider());

        var result = await new InputDownloader(client).Download(directory.FullPath, 2026, 7);

        Assert.AreEqual(DownloadStatus.AlreadyExists, result.Status);
        Assert.IsTrue(result.HasInput);
        Assert.IsEmpty(handler.RequestUris);
        Assert.AreEqual("existing", File.ReadAllText(directory.PathTo("2026", "puzzle07.txt")));
    }

    [TestMethod]
    public async Task Download_WhenSuccessful_WritesTheFile()
    {
        using var directory = new TemporaryDirectory();
        using var httpClient = new HttpClient(new FakeHttpMessageHandler(HttpStatusCode.OK, "downloaded"));
        using var client = new AocClient(httpClient, new FakeTimeProvider());

        var result = await new InputDownloader(client).Download(directory.FullPath, 2026, 7);

        Assert.AreEqual(DownloadStatus.Downloaded, result.Status);
        Assert.IsTrue(result.HasInput);
        Assert.AreEqual("downloaded", File.ReadAllText(directory.PathTo("2026", "puzzle07.txt")));
    }

    [TestMethod]
    [DataRow(HttpStatusCode.BadRequest, DownloadStatus.SessionExpired)]
    [DataRow(HttpStatusCode.NotFound, DownloadStatus.NotYetAvailable)]
    [DataRow(HttpStatusCode.InternalServerError, DownloadStatus.Failed)]
    public async Task Download_WhenUnsuccessful_ReportsTheStatusAndWritesNoFile(
        HttpStatusCode statusCode, DownloadStatus expectedStatus)
    {
        using var directory = new TemporaryDirectory();
        using var httpClient = new HttpClient(new FakeHttpMessageHandler(statusCode, "error page"));
        using var client = new AocClient(httpClient, new FakeTimeProvider());

        var result = await new InputDownloader(client).Download(directory.FullPath, 2026, 7);

        Assert.AreEqual(expectedStatus, result.Status);
        Assert.AreEqual(statusCode, result.StatusCode);
        Assert.IsFalse(result.HasInput);
        Assert.IsFalse(File.Exists(directory.PathTo("2026", "puzzle07.txt")));
    }

    [TestMethod]
    public async Task Download_WhenTheInputDirectoryIsMissing_ThrowsWithoutSendingARequest()
    {
        using var directory = new TemporaryDirectory();
        var handler = new FakeHttpMessageHandler(HttpStatusCode.OK, "downloaded");
        using var httpClient = new HttpClient(handler);
        using var client = new AocClient(httpClient, new FakeTimeProvider());

        await Assert.ThrowsExactlyAsync<DirectoryNotFoundException>(
            () => new InputDownloader(client).Download(directory.PathTo("missing"), 2026, 7));

        Assert.IsEmpty(handler.RequestUris);
    }
}
