using System.Text.Json;

namespace AdventOfCode.Core.Input;

public static class DataReader
{
    public static string GetData(string inputDirectory, int year, int day, int part, bool useExample)
    {
        var exampleStringWithPart = useExample ? $"_part{part}_example" : string.Empty;
        var exampleStringWithoutPart = useExample ? $"_example" : string.Empty;

        var fileWithSample = Path.Combine(inputDirectory, year.ToString(), $"puzzle{day:00}{exampleStringWithPart}.txt");
        if (File.Exists(fileWithSample))
        {
            return File.ReadAllText(fileWithSample);
        }

        var fileWithoutSample = Path.Combine(inputDirectory, year.ToString(), $"puzzle{day:00}{exampleStringWithoutPart}.txt");
        if (File.Exists(fileWithoutSample))
        {
            return File.ReadAllText(fileWithoutSample);
        }

        throw new FileNotFoundException("Could not find input file.", fileWithoutSample);
    }

    public static string GetAnswer(string answerFilePath, int year, int day, int part, bool useExample)
    {
        if (!File.Exists(answerFilePath))
        {
            throw new FileNotFoundException();
        }

        var data = File.ReadAllText(answerFilePath);

        using var document = JsonDocument.Parse(data);
        var root = document?.RootElement;
        if (root is null)
        {
            return "";
        }

        return root.Value.TryGetProperty(year.ToString(), out var yearNode) &&
            yearNode.TryGetProperty(day.ToString(), out var dayNode) &&
            dayNode.TryGetProperty(part.ToString(), out var partNode) &&
            partNode.TryGetProperty(useExample ? "example" : "problem", out var answer)
            ? answer.ToString()
            : "";
    }
}
