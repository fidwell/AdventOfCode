using System.Text.RegularExpressions;

namespace AdventOfCode.Solvers._2026;

public partial class Puzzle08Solver : PuzzleSolver
{
    public override object SolvePartOne(string input)
    {
        var (seed, start, length) = ParseInput(input);

        var answer = new char[length];
        for (var i = 0; i < length; i++)
        {
            var c = GetCharAt(seed, start - 1 + i);
            Console.WriteLine($"Found {c}");
            answer[i] = c;
        }
        return new string(answer);
    }

    public override object SolvePartTwo(string input)
    {
        throw new NotImplementedException();
    }

    private static char GetCharAt(string seed, int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);

        if (index < seed.Length)
        {
            return seed[index];
        }

        // position of the character in the extended
        // seed, excluding the seed itself.
        var actualIndex = index - seed.Length;

        // chunks (strings created at each step)
        // are of length 1, 2, 3, 4, etc. ...
        // so which chunk are we in?
        // https://oeis.org/A003056
        // 0-indexed id of the chunk we're inspecting
        var chunkId = (int)((Math.Sqrt(1 + 8 * actualIndex) - 1) / 2);

        // find which substring this chunk was derived from

        // position in extended seed that this chunk's first character is in
        var chunkStart = chunkId * (chunkId + 1) / 2;
        var charIndexWithinChunk = actualIndex - chunkStart;
        var reversedId = chunkId - charIndexWithinChunk; // chunkId + 1 == chunk length

        // original source of string is chunkId + reversed
        return GetCharAt(seed, chunkId + reversedId);
    }

    private static (string, int, int) ParseInput(string input)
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
