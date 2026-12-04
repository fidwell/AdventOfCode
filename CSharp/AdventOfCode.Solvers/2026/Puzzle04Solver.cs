using AdventOfCode.Core.ArrayUtilities;
using AdventOfCode.Core.StringUtilities;

namespace AdventOfCode.Solvers._2026;

public class Puzzle04Solver : PuzzleSolver
{
    // Padding / chunk size to test for.
    // If these are too low, your answer is wrong.
    // If these are too high, it takes longer for no benefit.
    // My magic number might not be ideal for your input.
    const int MagicMaxNumber1 = 14;
    const int MagicMaxNumber2 = 3690;

    public override object SolvePartOne(string input) =>
        input.SplitByNewline().Sum(b => InstructionsPerBarcode(b, MagicMaxNumber1));

    public override object SolvePartTwo(string input) =>
        InstructionsPerBarcode(input.Replace("\n", "").Replace("\r", "").Trim(), MagicMaxNumber2);

    private static int InstructionsPerBarcode(string input, int maxChunkSize, bool shouldPrint = false)
    {
        // Pad out every code with extra '?' for optimal chunking.
        var paddedInput = $"{input}{new string('?', maxChunkSize)}"[..maxChunkSize];

        for (var i = 1; i <= maxChunkSize; i++)
        {
            if (CanStringBeFulfilledWithXCharacters(paddedInput, i))
            {
                if (shouldPrint)
                {
                    Console.WriteLine($"{input} => {i}");
                }
                return i;
            }
        }

        throw new Exception($"No solution found for {input}");
    }

    private static bool CanStringBeFulfilledWithXCharacters(string input, int length)
    {
        var chunksOfX = input.ToCharArray().SplitArray(length)
            .Where(c => c.Count() == length)
            .Select(c => new string([.. c])).ToList();
        // Verify chars at all positions are the same (or '?') for each chunk.
        for (var i = 0; i < length; i++)
        {
            var charsAtIndex = chunksOfX.Select(c => c[i]);
            if (charsAtIndex.Distinct().Count(c => c != '?') > 1)
            {
                return false;
            }
        }

        return true;
    }
}
