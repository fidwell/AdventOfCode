using System.Net;
using AdventOfCode.Infrastructure;
using Microsoft.Extensions.Time.Testing;

namespace AdventOfCode.Tests.InfrastructureTests;

[TestClass]
public class AocClientTests
{
    [TestMethod]
    public async Task DownloadInput_RequestsTheInputUrl()
    {
        var handler = new FakeHandler(HttpStatusCode.OK, "input");
        using var httpClient = new HttpClient(handler);
        using var client = new AocClient(httpClient, new FakeTimeProvider());

        await client.DownloadInput(2026, 7);

        Assert.AreEqual(new Uri("https://adventofcode.com/2026/day/7/input"), handler.RequestUris.Single());
    }

    [TestMethod]
    public async Task DownloadInput_WhenSuccessful_ReturnsTheContent()
    {
        using var httpClient = new HttpClient(new FakeHandler(HttpStatusCode.OK, "1\n2\n3\n"));
        using var client = new AocClient(httpClient, new FakeTimeProvider());

        var response = await client.DownloadInput(2026, 7);

        Assert.IsTrue(response.WasSuccess);
        Assert.AreEqual("1\n2\n3\n", response.InputText);
    }

    [TestMethod]
    [DataRow(HttpStatusCode.BadRequest)]
    [DataRow(HttpStatusCode.NotFound)]
    [DataRow(HttpStatusCode.InternalServerError)]
    public async Task DownloadInput_WhenUnsuccessful_ReturnsTheStatusAndNoContent(HttpStatusCode statusCode)
    {
        using var httpClient = new HttpClient(new FakeHandler(statusCode, "error page"));
        using var client = new AocClient(httpClient, new FakeTimeProvider());

        var response = await client.DownloadInput(2026, 7);

        Assert.IsFalse(response.WasSuccess);
        Assert.AreEqual(statusCode, response.StatusCode);
        Assert.AreEqual(string.Empty, response.InputText);
    }

    [TestMethod]
    public async Task DownloadInput_WaitsOneSecondBetweenRequests()
    {
        var handler = new FakeHandler(HttpStatusCode.OK, "input");
        var timeProvider = new FakeTimeProvider();
        using var httpClient = new HttpClient(handler);
        using var client = new AocClient(httpClient, timeProvider);

        await client.DownloadInput(2026, 1);
        Assert.HasCount(1, handler.RequestUris);

        var secondRequest = client.DownloadInput(2026, 2);
        timeProvider.Advance(TimeSpan.FromMilliseconds(999));
        Assert.HasCount(1, handler.RequestUris);

        timeProvider.Advance(TimeSpan.FromMilliseconds(1));
        await secondRequest;
        Assert.HasCount(2, handler.RequestUris);
    }

    private sealed class FakeHandler(HttpStatusCode statusCode, string content) : HttpMessageHandler
    {
        public List<Uri?> RequestUris { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestUris.Add(request.RequestUri);
            return Task.FromResult(new HttpResponseMessage(statusCode) { Content = new StringContent(content) });
        }
    }
}
