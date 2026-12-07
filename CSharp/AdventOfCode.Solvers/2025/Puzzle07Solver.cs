using AdventOfCode.Core.Geometry;
using AdventOfCode.Core.Optimization;
using AdventOfCode.Core.StringUtilities;

namespace AdventOfCode.Solvers._2025;

public class Puzzle07Solver : PuzzleSolver
{
    public override object SolvePartOne(string input)
    {
        var grid = new CharacterMatrix(input);

        var beams = new HashSet<Coord>
        {
            grid.SingleMatch('S')
        };

        var splits = 0;
        while (beams.All(b => b.Y < grid.Height))
        {
            var nextBeams = new HashSet<Coord>();
            foreach (var beam in beams)
            {
                if (grid.CharAt((beam.X, beam.Y + 1)) == '^')
                {
                    nextBeams.Add((beam.X - 1, beam.Y + 1));
                    nextBeams.Add((beam.X + 1, beam.Y + 1));
                    splits++;
                }
                else
                {
                    nextBeams.Add((beam.X, beam.Y + 1));
                }
            }

            beams = nextBeams;
        }

        return splits;
    }

    public override object SolvePartTwo(string input)
    {
        var grid = new CharacterMatrix(input);
        return PossibleStatesAfter(grid, grid.SingleMatch('S'));
    }

    public static long PossibleStatesAfter(CharacterMatrix grid, Coord beam) =>
        Memoizer.Memoize<Coord, long>((c, func) =>
        {
            if (c.Y >= grid.Height)
                return 1;

            return grid.CharAt((c.X, c.Y + 1)) switch
            {
                '^' => func((c.X - 1, c.Y + 1)) +
                    func((c.X + 1, c.Y + 1)),
                _ => func((c.X, c.Y + 1))
            };
        })(beam);
}
