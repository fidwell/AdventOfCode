using AdventOfCode.Core.StringUtilities;

namespace AdventOfCode.Core.Geometry;

public static class GeometryAlgorithms
{
    /// <summary>
    /// Returns a list of coordinates in a CharacterMatrix where the values are in a continuous
    /// region that satisfies a given condition.
    /// </summary>
    /// <param name="matrix">The character matrix to search.</param>
    /// <param name="start">The coordinate from which to start the fill.</param>
    /// <param name="includeFunc">A function to determine which coordinates to include in the result.</param>
    /// <returns>All coordinates in a continuous region from the start.</returns>
    public static List<Coord> FloodFill(CharacterMatrix matrix, Coord start, Func<char, bool> includeFunc)
    {
        var result = new HashSet<Coord>();
        var queue = new Queue<Coord>();
        queue.Enqueue(start);

        while (queue.Count != 0)
        {
            var coord = queue.Dequeue();
            if (result.Add(coord))
            {
                foreach (var neighbor in matrix.CoordinatesOfNeighbors(coord, allEight: false)
                    .Where(n => includeFunc(matrix.CharAt(n))))
                    queue.Enqueue(neighbor);
            }
        }
        return [.. result.OrderBy(c => c)];
    }

    /// <summary>
    /// Returns the Manhattan distance between two coordinate points.
    /// </summary>
    public static int ManhattanDistance(this Coord a, Coord b) => Math.Abs(b.X - a.X) + Math.Abs(b.Y - a.Y);
}
