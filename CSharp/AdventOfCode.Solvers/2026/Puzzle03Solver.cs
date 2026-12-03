using AdventOfCode.Core.StringUtilities;

namespace AdventOfCode.Solvers._2026;

public class Puzzle03Solver : PuzzleSolver
{
    public override object SolvePartOne(string input)
    {
        // Naive checking. Pretty slow.

        var grid = new CharacterMatrix(input);
        IEnumerable<Coord> trees = grid.FindAllCharacters('#');

        var count = 0;
        foreach (var treeNW in trees)
        {
            var treesToEast = trees.Where(t => treeNW.Item2 == t.Item2 && treeNW.Item1 < t.Item1);

            // These two trees would create a square if and only if there
            // is a matching tree the same distance away in the y direction,
            // and there is also a tree at the opposite corner.
            foreach (var treeNE in treesToEast)
            {
                var squareSideLength = treeNE.Item1 - treeNW.Item1;
                Coord treeSW = (treeNW.Item1, treeNW.Item2 + squareSideLength);
                Coord treeSE = (treeNW.Item1 + squareSideLength, treeNW.Item2 + squareSideLength);

                if (trees.Any(t => t == treeSW) && trees.Any(t => t == treeSE))
                {
                    count++;
                }
            }
        }

        return count;
    }

    public override object SolvePartTwo(string input)
    {
        // Naive checking. Really very slow.

        var grid = new CharacterMatrix(input);
        IEnumerable<Coord> trees = grid.FindAllCharacters('#');

        var count = 0;
        foreach (Coord treeOne in trees)
        {
            // Only check for the second tree by traveling east, then south.
            // This should eliminate duplicates. (It works for me, anyway.)
            foreach (Coord treeTwo in trees.Where(t => treeOne.Item1 < t.Item1 && treeOne.Item2 <= t.Item2))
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
