using Microsoft.Extensions.Configuration;

namespace AdventOfCode.Infrastructure;

public sealed class AocConfiguration
{
    public string SessionKey { get; set; } = string.Empty;
    public string InputDirectoryPath { get; set; } = string.Empty;
    public string AnswerFilePath { get; set; } = string.Empty;

    // For the User-Agent string in downloader
    public string UserAgentName { get; set; } = string.Empty;
    public string UserUrl { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;

    public static AocConfiguration Get()
    {
        var configurationRoot = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();
        return configurationRoot.GetSection("AdventOfCode").Get<AocConfiguration>() ?? new();
    }
}
