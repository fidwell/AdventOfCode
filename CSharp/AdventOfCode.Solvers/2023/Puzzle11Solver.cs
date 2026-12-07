using AdventOfCode.Core.ArrayUtilities;
using AdventOfCode.Core.Geometry;
using AdventOfCode.Core.MathUtilities;
using AdventOfCode.Core.StringUtilities;

namespace AdventOfCode.Solvers._2023;

public class Puzzle11Solver : PuzzleSolver
{
    public override string SolvePartOne(string input)
        => Solve(input, 1);

    public override string SolvePartTwo(string input)
        => Solve(input, 999999);

    private static string Solve(string input, long gapSize)
    {
        var data = new CharacterMatrix(input);
        var galaxyCoordinates = data.FindAllCharacters('#').ToArray();
        var columnsWithNoGalaxies = data.ColumnsWhere(col => col.All(c => c != '#')).ToList();
        var rowsWithNoGalaxies = data.RowsWhere(row => row.All(c => c != '#')).ToList();
        return galaxyCoordinates
            .Pairs()
            .Sum(pair =>
            {
                var (bigX, smallX) = pair[0].X > pair[1].X
                    ? (pair[0].X, pair[1].X)
                    : (pair[1].X, pair[0].X);
                var (bigY, smallY) = pair[0].Y > pair[1].Y
                    ? (pair[0].Y, pair[1].Y)
                    : (pair[1].Y, pair[0].Y);

                var emptyColumnsBetween = columnsWithNoGalaxies.Count(c => c < bigX && c > smallX) * gapSize;
                var emptyRowsBetween = rowsWithNoGalaxies.Count(c => c < bigY && c > smallY) * gapSize;

                return new CoordLong(bigX, bigY).ManhattanDistance((smallX, smallY))
                    + emptyColumnsBetween + emptyRowsBetween;
            })
            .ToString();
    }
}
