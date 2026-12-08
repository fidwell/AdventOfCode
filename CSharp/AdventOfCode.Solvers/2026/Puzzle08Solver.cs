using System.Text.RegularExpressions;

namespace AdventOfCode.Solvers._2026;

public partial class Puzzle08Solver : PuzzleSolver
{
    public override object SolvePartOne(string input) => Solve(input, 0);

    public override object SolvePartTwo(string input) => Solve(input, 100000000000000);

    private static string Solve(string input, long offset)
    {
        var (seed, start, length) = ParseInput(input);
        start += offset;

        var answer = new char[length];
        for (var i = 0; i < length; i++)
        {
            answer[i] = GetCharAt(seed, start - 1 + i);
        }
        return new string(answer);
    }

    private static char GetCharAt(string seed, long index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);

        if (index < seed.Length)
        {
            return seed[(int)index];
        }

        // position of the character in the extended
        // seed, excluding the seed itself.
        long actualIndex = index - seed.Length;

        // chunks (strings created at each step)
        // are of length 1, 2, 3, 4, etc. ...
        // so which chunk are we in?
        // https://oeis.org/A003056
        // 0-indexed id of the chunk we're inspecting
        var chunkId = (long)((Math.Sqrt(1 + 8 * actualIndex) - 1) / 2);

        // find which substring this chunk was derived from

        // position in extended seed that this chunk's first character is in
        var chunkStart = chunkId * (chunkId + 1) / 2;
        var charIndexWithinChunk = actualIndex - chunkStart;
        var reversedId = chunkId - charIndexWithinChunk; // chunkId + 1 == chunk length

        // original source of string is chunkId + reversed
        return GetCharAt(seed, chunkId + reversedId);
    }

    private static (string, long, int) ParseInput(string input)
    {
        var matches = InputRegex.Match(input);
        var seed = matches.Groups[1].Value;
        var start = int.Parse(matches.Groups[2].Value);
        var length = int.Parse(matches.Groups[3].Value);
        return (seed, start, length);
    }

    [GeneratedRegex(@"Seed: (\w+)\s+Password start: (\d+)\s+Password length: (\d+)")]
    private static partial Regex InputRegex { get; }
}
