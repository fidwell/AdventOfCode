using AdventOfCode.Core.StringUtilities;

namespace AdventOfCode.Solvers._2026;

public class Puzzle01Solver : PuzzleSolver
{
    public override object SolvePartOne(string input)
    {
        var ids = input.SplitByNewline();
        var groups = ids.GroupBy(id => id);
        var sorted = groups.OrderByDescending(g => g.Count());
        var topThree = sorted.Take(3).Select(g => int.Parse(g.Key));
        return topThree.Aggregate(1, (a, b) => a * b).ToString();
    }

    public override object SolvePartTwo(string input)
    {
        var ids = input.SplitByNewline();
        var groups = ids.GroupBy(id => id);
        var sorted = groups.OrderBy(g => g.Count());
        var bottomThree = sorted.Take(3).Select(g => int.Parse(g.Key));
        return bottomThree.Aggregate(1, (a, b) => a * b).ToString();
    }
}
