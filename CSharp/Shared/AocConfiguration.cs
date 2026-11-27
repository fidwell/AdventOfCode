using Microsoft.Extensions.Configuration;

namespace AdventOfCode;

internal sealed class AocConfiguration
{
    public string SessionKey { get; set; } = string.Empty;
    public string InputDirectoryPath { get; set; } = string.Empty;
    public string AnswerFilePath { get; set; } = string.Empty;

    internal static AocConfiguration Get()
    {
        var configurationRoot = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();
        return configurationRoot.GetSection("AdventOfCode").Get<AocConfiguration>() ?? new();
    }
}
