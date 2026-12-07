using System.Net;

namespace AdventOfCode.Tests.InfrastructureTests;

internal sealed class FakeHttpMessageHandler(HttpStatusCode statusCode, string content) : HttpMessageHandler
{
    public List<Uri?> RequestUris { get; } = [];

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        RequestUris.Add(request.RequestUri);
        return Task.FromResult(new HttpResponseMessage(statusCode) { Content = new StringContent(content) });
    }
}
