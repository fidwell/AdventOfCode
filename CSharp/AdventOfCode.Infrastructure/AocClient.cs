using System.Net;
using System.Net.Http.Headers;

namespace AdventOfCode.Infrastructure;

public sealed class AocClient : IDisposable
{
    private static readonly Uri BaseUri = new("https://adventofcode.com");
    private static readonly TimeSpan MinimumTimeBetweenRequests = TimeSpan.FromSeconds(1);

    private readonly Lazy<HttpClient> httpClient;
    private readonly bool ownsHttpClient;
    private readonly TimeProvider timeProvider;
    private DateTimeOffset? lastRequestTime;

    /// <summary>
    /// The caller keeps ownership of <paramref name="httpClient"/>; it is not disposed with this client.
    /// </summary>
    public AocClient(HttpClient httpClient, TimeProvider timeProvider)
        : this(new Lazy<HttpClient>(httpClient), ownsHttpClient: false, timeProvider)
    {
    }

    private AocClient(Lazy<HttpClient> httpClient, bool ownsHttpClient, TimeProvider timeProvider)
    {
        this.httpClient = httpClient;
        this.ownsHttpClient = ownsHttpClient;
        this.timeProvider = timeProvider;
    }

    /// <summary>
    /// The HTTP client is built on the first request, so a client that is never used
    /// does not need valid settings.
    /// </summary>
    public static AocClient Create(string sessionKey, string userAgentName, string userUrl, string userEmail) =>
        new(new Lazy<HttpClient>(() => CreateHttpClient(sessionKey, userAgentName, userUrl, userEmail)),
            ownsHttpClient: true,
            TimeProvider.System);

    public async Task<InputResponse> DownloadInput(int year, int day)
    {
        await WaitBeforeNextRequest();

        using var response = await httpClient.Value.GetAsync(new Uri(BaseUri, $"/{year}/day/{day}/input"));
        lastRequestTime = timeProvider.GetUtcNow();

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            return new InputResponse(content, response.StatusCode, string.Empty);
        }

        return new InputResponse(string.Empty, response.StatusCode, response.ReasonPhrase ?? string.Empty);
    }

    public void Dispose()
    {
        if (ownsHttpClient && httpClient.IsValueCreated)
        {
            httpClient.Value.Dispose();
        }
    }

    private async Task WaitBeforeNextRequest()
    {
        if (lastRequestTime is not { } previousRequestTime)
        {
            return;
        }

        var remaining = MinimumTimeBetweenRequests - (timeProvider.GetUtcNow() - previousRequestTime);
        if (remaining > TimeSpan.Zero)
        {
            await Task.Delay(remaining, timeProvider);
        }
    }

    private static HttpClient CreateHttpClient(
        string sessionKey,
        string userAgentName,
        string userUrl,
        string userEmail)
    {
        if (string.IsNullOrWhiteSpace(userAgentName))
        {
            throw new ArgumentException("User agent not provided");
        }
        if (string.IsNullOrWhiteSpace(userUrl))
        {
            throw new ArgumentException("User URL not provided");
        }
        if (string.IsNullOrWhiteSpace(userEmail))
        {
            throw new ArgumentException("User email not provided");
        }

        var cookies = new CookieContainer();
        cookies.Add(BaseUri, new Cookie("session", sessionKey));
        var handler = new HttpClientHandler() { CookieContainer = cookies };
        var client = new HttpClient(handler);

        client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue(userAgentName, "1.0"));
        client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue($"(+{userUrl}; {userEmail})"));
        return client;
    }
}

public record InputResponse(string InputText, HttpStatusCode StatusCode, string StatusText)
{
    public bool WasSuccess => StatusCode == HttpStatusCode.OK;
}
