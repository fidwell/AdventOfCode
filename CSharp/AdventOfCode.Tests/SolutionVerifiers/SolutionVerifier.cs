using AdventOfCode.Core.Input;
using AdventOfCode.Solvers;

namespace AdventOfCode.Tests.SolutionVerifiers;

public abstract class SolutionVerifier(int year)
{
    protected const int Timeout = 2000;
    protected const int LongTimeout = 5000;
    protected const int MaxTimeout = 15000;
    protected readonly int Year = year;

    protected void Solve(PuzzleSolver solver, int day, int part, bool useExample, object expected)
    {
        var configuration = AocConfiguration.Get();
        var input = DataReader.GetData(configuration.InputDirectoryPath, Year, day, part, useExample);
        var result = part == 1
            ? solver.SolvePartOne(input)
            : solver.SolvePartTwo(input);
        Assert.AreEqual(expected.ToString(), result.ToString());
    }

    protected void Solve(PuzzleSolver solver, int day, int part, bool useExample)
    {
        var configuration = AocConfiguration.Get();
        var expected = DataReader.GetAnswer(configuration.AnswerFilePath, Year, day, part, useExample);

        if (string.IsNullOrWhiteSpace(expected))
        {
            Assert.Fail("No expected value for this puzzle.");
        }

        var input = DataReader.GetData(configuration.InputDirectoryPath, Year, day, part, useExample);
        var result = part == 1
            ? solver.SolvePartOne(input)
            : solver.SolvePartTwo(input);

        Assert.AreEqual(expected.ToString(), result.ToString());
    }
}
