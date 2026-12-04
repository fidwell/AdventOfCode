using AdventOfCode.Core.Input;
using AdventOfCode.Solvers;

namespace AdventOfCode.Tests.SolutionVerifiers;

public abstract class SolutionVerifier
{
    protected readonly int Year;
    private readonly AocConfiguration _configuration;
    private readonly string _answerFileData;

    internal SolutionVerifier(int year)
    {
        Year = year;
        _configuration = AocConfiguration.Get();
        _answerFileData = DataReader.ReadAnswerFile(_configuration.AnswerFilePath);
    }

    protected void Solve(PuzzleSolver solver, int day, int part, bool useExample)
    {
        var expected = DataReader.GetAnswer(_answerFileData, Year, day, part, useExample);

        if (string.IsNullOrWhiteSpace(expected))
        {
            Assert.Inconclusive("No expected value for this puzzle.");
        }

        var input = DataReader.GetData(_configuration.InputDirectoryPath, Year, day, part, useExample);
        var result = part == 1
            ? solver.SolvePartOne(input)
            : solver.SolvePartTwo(input);

        Assert.AreEqual(expected.ToString(), result.ToString());
    }
}
