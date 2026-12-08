using System.Text.RegularExpressions;
using AdventOfCode.Core.StringUtilities;

namespace AdventOfCode.Solvers._2026;

public class Puzzle08Solver : PuzzleSolver
{
    public override object SolvePartOne(string input)
    {
        var seed = Regex.Match(input, @"Seed: (\w+)").Groups[1].Value;
        var start = int.Parse(Regex.Match(input, @"start: (\d+)").Groups[1].Value);
        var length = int.Parse(Regex.Match(input, @"length: (\d+)").Groups[1].Value);

        // Naive algorithm. Surely this will be insufficient for part 2...

        var step = 1;
        while (seed.Length < start + length)
        {
            string subString = seed.Substring(step - 1, step);
            subString = subString.Reverse();
            seed = $"{seed}{subString}";
            step++;
        }

        return seed.Substring(start - 1, length);
    }

    public override object SolvePartTwo(string input) => throw new NotImplementedException();
}
