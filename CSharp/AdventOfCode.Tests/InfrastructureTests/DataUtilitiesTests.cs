using AdventOfCode.Infrastructure;

namespace AdventOfCode.Tests.InfrastructureTests;

[TestClass]
public class DataUtilitiesTests
{
    private const string AnswerJson = """
        {
          "2026": {
            "7": {
              "1": { "example": "21", "problem": "4242" }
            }
          }
        }
        """;

    [TestMethod]
    public void GetPuzzleInput_ReadsTheRealInput()
    {
        using var directory = new TemporaryDirectory();
        directory.WriteFile("real", "2026", "puzzle07.txt");
        directory.WriteFile("example", "2026", "puzzle07_example.txt");

        Assert.AreEqual("real", DataUtilities.GetPuzzleInput(directory.FullPath, 2026, 7, 1, useExample: false));
    }

    [TestMethod]
    public void GetPuzzleInput_ReadsTheExampleForThePart()
    {
        using var directory = new TemporaryDirectory();
        directory.WriteFile("real", "2026", "puzzle07.txt");
        directory.WriteFile("part 2 example", "2026", "puzzle07_part2_example.txt");

        Assert.AreEqual("part 2 example", DataUtilities.GetPuzzleInput(directory.FullPath, 2026, 7, 2, useExample: true));
    }

    [TestMethod]
    public void GetPuzzleInput_WhenTheYearDirectoryIsMissing_ThrowsFileNotFound()
    {
        using var directory = new TemporaryDirectory();

        var exception = Assert.ThrowsExactly<FileNotFoundException>(
            () => DataUtilities.GetPuzzleInput(directory.FullPath, 2026, 7, 1, useExample: false));

        Assert.AreEqual(directory.PathTo("2026", "puzzle07.txt"), exception.FileName);
    }

    [TestMethod]
    public void ReadAnswers_WhenTheFileIsMissing_ThrowsWithThePath()
    {
        using var directory = new TemporaryDirectory();
        var answerFile = directory.PathTo("answers.json");

        var exception = Assert.ThrowsExactly<FileNotFoundException>(() => DataUtilities.ReadAnswers(answerFile));

        Assert.AreEqual(answerFile, exception.FileName);
    }

    [TestMethod]
    public void ReadAnswers_WhenTheFileContainsNull_ThrowsInvalidData()
    {
        using var directory = new TemporaryDirectory();
        var answerFile = directory.WriteFile("null", "answers.json");

        Assert.ThrowsExactly<InvalidDataException>(() => DataUtilities.ReadAnswers(answerFile));
    }

    [TestMethod]
    [DataRow(2026, 7, 1, false, "4242", DisplayName = "Problem answer")]
    [DataRow(2026, 7, 1, true, "21", DisplayName = "Example answer")]
    [DataRow(2026, 7, 2, false, "", DisplayName = "Missing part")]
    [DataRow(2026, 8, 1, false, "", DisplayName = "Missing day")]
    [DataRow(2025, 7, 1, false, "", DisplayName = "Missing year")]
    public void GetAnswer(int year, int day, int part, bool useExample, string expected)
    {
        using var directory = new TemporaryDirectory();
        var answers = DataUtilities.ReadAnswers(directory.WriteFile(AnswerJson, "answers.json"));

        Assert.AreEqual(expected, DataUtilities.GetAnswer(answers, year, day, part, useExample));
    }
}
