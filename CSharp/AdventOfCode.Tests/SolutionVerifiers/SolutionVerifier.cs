using AdventOfCode.Infrastructure;
using AdventOfCode.Solvers;
using Answers = System.Collections.Generic.Dictionary<string,
    System.Collections.Generic.Dictionary<string,
        System.Collections.Generic.Dictionary<string,
            System.Collections.Generic.Dictionary<string, string>>>>;

namespace AdventOfCode.Tests.SolutionVerifiers;

public abstract class SolutionVerifier(int year)
{
    protected readonly int Year = year;

    private static readonly Lazy<AocConfiguration> configuration = new(AocConfiguration.Get);

    private static readonly Lazy<Answers> answers = new(() => DataUtilities.ReadAnswers(configuration.Value.AnswerFilePath));

    protected void Solve(PuzzleSolver solver, int day, int part, bool useExample)
    {
        var expected = DataUtilities.GetAnswer(answers.Value, Year, day, part, useExample);

        if (string.IsNullOrWhiteSpace(expected))
        {
            Assert.Inconclusive("No expected value for this puzzle.");
        }

        var input = DataUtilities.GetPuzzleInput(configuration.Value.InputDirectoryPath, Year, day, part, useExample);
        var result = part == 1
            ? solver.SolvePartOne(input)
            : solver.SolvePartTwo(input);

        Assert.AreEqual(expected.ToString(), result.ToString());
    }
}
