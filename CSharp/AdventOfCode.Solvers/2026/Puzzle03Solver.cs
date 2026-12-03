using AdventOfCode.Core.StringUtilities;

namespace AdventOfCode.Solvers._2026;

public class Puzzle03Solver : PuzzleSolver
{
    public override object SolvePartOne(string input) => Solve(input, false);
    public override object SolvePartTwo(string input) => Solve(input, true);

    private static int Solve(string input, bool allowSkewed)
    {
        var grid = new CharacterMatrix(input);
        var trees = grid.FindAllCharacters('#').ToList();

        var count = 0;
        foreach (var treeOne in trees)
        {
            // Only check for the second tree by traveling east, then south.
            // This should eliminate duplicates. (It works for me, anyway.)
            var treeTwos = (allowSkewed
                ? trees.Where(t => treeOne.Item1 < t.Item1 && treeOne.Item2 <= t.Item2)
                : trees.Where(t => treeOne.Item1 < t.Item1 && treeOne.Item2 == t.Item2))
                .ToList();
            foreach (var treeTwo in treeTwos)
            {
                var diff = Minus(treeOne, treeTwo);
                var dirToTreeThree = Rotate90CW(diff);
                var treeThree = Plus(treeTwo, dirToTreeThree);
                if (trees.Any(t => t == treeThree))
                {
                    // Find fourth tree
                    var dirToTreeFour = Rotate90CW(dirToTreeThree);
                    var treeFour = Plus(treeThree, dirToTreeFour);
                    if (trees.Any(t => t == treeFour))
                    {
                        count++;
                    }
                }
            }
        }

        return count;
    }


    // Todo - why don't I have core utility extension methods for these yet??
    private static Coord Plus(Coord a, Coord b) => (a.Item1 + b.Item1, a.Item2 + b.Item2);
    private static Coord Minus(Coord a, Coord b) => (b.Item1 - a.Item1, b.Item2 - a.Item2);
    private static Coord Rotate90CW(Coord c) => (-c.Item2, c.Item1);
}
