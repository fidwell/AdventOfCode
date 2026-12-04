using System.Text.Json;
using Answers = System.Collections.Generic.Dictionary<string,
    System.Collections.Generic.Dictionary<string,
        System.Collections.Generic.Dictionary<string,
            System.Collections.Generic.Dictionary<string, string>>>>;

namespace AdventOfCode.Infrastructure;

public static class DataUtilities
{
    public static string GetPuzzleInput(string inputDirectoryPath, int year, int day, int part, bool useExample)
    {
        var inputFilePath = useExample
            ? FileUtilities.GetExampleInputFilePath(inputDirectoryPath, year, day, part)
            : FileUtilities.GetInputFilePath(inputDirectoryPath, year, day);
        if (!File.Exists(inputFilePath))
        {
            throw new FileNotFoundException("Could not find answer file.", inputFilePath);
        }
        return File.ReadAllText(inputFilePath);
    }

    public static Answers ReadAnswers(string answerFilePath)
    {
        if (!File.Exists(answerFilePath))
        {
            throw new FileNotFoundException("Could not find answer file.", answerFilePath);
        }

        return JsonSerializer.Deserialize<Answers>(File.ReadAllText(answerFilePath))
            ?? throw new InvalidDataException($"Answer file is empty: {answerFilePath}");
    }

    public static string GetAnswer(Answers answers, int year, int day, int part, bool useExample) =>
        answers.TryGetValue(year.ToString(), out var yearAnswers) &&
        yearAnswers.TryGetValue(day.ToString(), out var dayAnswers) &&
        dayAnswers.TryGetValue(part.ToString(), out var partAnswers) &&
        partAnswers.TryGetValue(useExample ? "example" : "problem", out var answer)
            ? answer
            : "";
}
