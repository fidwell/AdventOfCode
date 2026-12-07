using System.Net;
using System.Net.Http.Headers;

namespace AdventOfCode.Infrastructure;

public class AocClient(
    string sessionKey,
    string userAgentName,
    string userUrl,
    string userEmail) : IDisposable
{
    private readonly Lazy<HttpClient> httpClient =
        new(() => CreateClient(sessionKey, userAgentName, userUrl, userEmail));

    public async Task<InputResponse> DownloadInput(int year, int day)
    {
        // Prevent hammering the site
        await Task.Delay(TimeSpan.FromSeconds(1));

        using var response = await httpClient.Value.GetAsync($"/{year}/day/{day}/input");

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            return new InputResponse(content, response.StatusCode, string.Empty);
        }

        return new InputResponse(string.Empty, response.StatusCode, response.ReasonPhrase ?? string.Empty);
    }

    void IDisposable.Dispose()
    {
        GC.SuppressFinalize(this);
        if (httpClient.IsValueCreated)
        {
            httpClient.Value.Dispose();
        }
    }

    private static HttpClient CreateClient(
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

        var uri = new Uri("https://adventofcode.com");
        var cookies = new CookieContainer();
        cookies.Add(uri, new Cookie("session", sessionKey));
        var handler = new HttpClientHandler() { CookieContainer = cookies };
        var client = new HttpClient(handler) { BaseAddress = uri };

        client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue(userAgentName, "1.0"));
        client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue($"(+{userUrl}; {userEmail})"));
        return client;
    }
}

public record InputResponse(string InputText, HttpStatusCode StatusCode, string StatusText)
{
    public bool WasSuccess => StatusCode == HttpStatusCode.OK;
}
