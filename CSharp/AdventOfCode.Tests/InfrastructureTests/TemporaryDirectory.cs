namespace AdventOfCode.Tests.InfrastructureTests;

internal sealed class TemporaryDirectory : IDisposable
{
    public string FullPath { get; } = Directory.CreateTempSubdirectory("aoc-tests-").FullName;

    public string PathTo(params string[] relativeParts) => Path.Combine([FullPath, .. relativeParts]);

    public string WriteFile(string content, params string[] relativeParts)
    {
        var filePath = PathTo(relativeParts);
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
        File.WriteAllText(filePath, content);
        return filePath;
    }

    public void Dispose() => Directory.Delete(FullPath, recursive: true);
}
