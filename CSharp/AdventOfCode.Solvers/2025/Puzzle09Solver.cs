using AdventOfCode.Core.Geometry;
using AdventOfCode.Core.StringUtilities;

namespace AdventOfCode.Solvers._2025;

public partial class Puzzle09Solver : PuzzleSolver
{
    public override object SolvePartOne(string input)
    {
        var redTiles = ParseData(input);
        var largestSize = 0L;

        for (var i = 0; i < redTiles.Length - 1; i++)
        {
            for (var j = i + 1; j < redTiles.Length; j++)
            {
                var width = Math.Abs(redTiles[i].X - redTiles[j].X) + 1;
                var height = Math.Abs(redTiles[i].Y - redTiles[j].Y) + 1;
                var size = (long)width * height;
                if (size > largestSize)
                    largestSize = size;
            }
        }
        return largestSize;
    }

    public override object SolvePartTwo(string input)
    {
        // Step 1: Parse data
        var cornerCoordinates = ParseData(input);

        // Step 2: Find edges
        var expandedEdges = new List<List<Coord>>();
        var edgeDefinitions = new List<(Coord, Coord)>();

        var allTiles = new HashSet<Coord>(cornerCoordinates);

        for (var i = 0; i < cornerCoordinates.Length; i++)
        {
            var nextI = i == cornerCoordinates.Length - 1 ? 0 : i + 1;

            var here = cornerCoordinates[i];
            var next = cornerCoordinates[nextI];

            // Precompute "ideal" edge (lower coordinates first)
            var minX = Math.Min(here.X, next.X);
            var maxX = Math.Max(here.X, next.X);
            var minY = Math.Min(here.Y, next.Y);
            var maxY = Math.Max(here.Y, next.Y);
            edgeDefinitions.Add(((minX, minY), (maxX, maxY)));

            // Add to list of all tiles in set
            if (minX == maxX)
            {
                for (var y = minY + 1; y < maxY; y++)
                {
                    allTiles.Add((minX, y));
                }
            }
            else
            {
                for (var x = minX + 1; x < maxX; x++)
                {
                    allTiles.Add((x, minY));
                }
            }
        }

        // Step 3: Iterate over all rectangles
        var biggestX = cornerCoordinates.Max(t => t.X);
        var largestArea = 0L;
        for (var i = 0; i < cornerCoordinates.Length - 1; i++)
        {
            for (var j = i + 1; j < cornerCoordinates.Length; j++)
            {
                var item1 = cornerCoordinates[i];
                var item2 = cornerCoordinates[j];
                var minX = Math.Min(item1.X, item2.X);
                var maxX = Math.Max(item1.X, item2.X);
                var minY = Math.Min(item1.Y, item2.Y);
                var maxY = Math.Max(item1.Y, item2.Y);

                var rectArea = (long)(maxX - minX + 1) * (maxY - minY + 1);
                if (rectArea > largestArea &&
                    !edgeDefinitions.Any(e => DoesEdgeIntersectWithRectangle(item1, item2, e)))
                {
                    largestArea = rectArea;
                }
            }
        }
        return largestArea;
    }

    private static Coord[] ParseData(string input) =>
        [.. input.SplitByNewline().Select((l, i) =>
        {
            var values = l.Split(',').Select(int.Parse).ToArray();
            return new Coord(values[0], values[1]);
        })];

    private static bool DoesEdgeIntersectWithRectangle(Coord item1, Coord item2, (Coord, Coord) edge)
    {
        var minX = Math.Min(item1.X, item2.X);
        var maxX = Math.Max(item1.X, item2.X);
        var minY = Math.Min(item1.Y, item2.Y);
        var maxY = Math.Max(item1.Y, item2.Y);

        return edge.Item1.Y == edge.Item2.Y
            ? edge.Item1.Y > minY && edge.Item1.Y < maxY && edge.Item2.X > minX && edge.Item1.X < maxX
            : edge.Item1.X > minX && edge.Item1.X < maxX && edge.Item2.Y > minY && edge.Item1.Y < maxY;
    }
}
