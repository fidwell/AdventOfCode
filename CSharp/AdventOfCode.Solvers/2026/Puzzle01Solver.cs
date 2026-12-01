using AdventOfCode.Core.StringUtilities;

namespace AdventOfCode.Solvers._2026;

public class Puzzle01Solver : PuzzleSolver
{
    public override object SolvePartOne(string input) =>
        input.SplitByNewline()
            .GroupBy(id => id)
            .OrderByDescending(g => g.Count())
            .Take(3)
            .Select(g => int.Parse(g.Key))
            .Aggregate(1, (a, b) => a * b)
            .ToString();

    public override object SolvePartTwo(string input) =>
        input.SplitByNewline()
            .GroupBy(id => id)
            .OrderBy(g => g.Count())
            .Take(3)
            .Select(g => int.Parse(g.Key))
            .Aggregate(1, (a, b) => a * b)
            .ToString();
}
