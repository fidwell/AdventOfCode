using AdventOfCode.Core.ArrayUtilities;
using AdventOfCode.Core.StringUtilities;
using AdventOfCode.Solvers.Common;

namespace AdventOfCode.Solvers._2026;

public class Puzzle06Solver : PuzzleSolver
{
    public override object SolvePartOne(string input)
    {
        var connections = ParseInput(input);
        var allIDs = AllIDs(connections);

        // Remove all edges and corners until only one node is left.
        while (allIDs.Count > 1)
        {
            var allCorners = allIDs.Where(id => connections.Count(c => c.Item1 == id || c.Item2 == id) == 2).ToList();
            var allEdges = allIDs.Where(id => connections.Count(c => c.Item1 == id || c.Item2 == id) == 3).ToList();
            foreach (var id in allCorners.Union(allEdges))
            {
                allIDs.Remove(id);
                connections.RemoveWhere(c => c.Item1 == id || c.Item2 == id);
            }
        }

        return allIDs.Single();
    }

    public override object SolvePartTwo(string input)
    {
        var connections = ParseInput(input);
        var isExample = connections.Count == 12;
        var (grid, xOffset, yOffset) = FindAlignedGrid(connections, isExample);
        var gridSize = grid.GetLength(0);
        var coord = FindCoordinateOf(grid, gridSize, isExample ? 7 : 2026);
        return $"{coord.Item1 + xOffset},{coord.Item2 + yOffset}";
    }

    private static HashSet<(int, int)> ParseInput(string input)
    {
        // Parse input. Create a list of all connections.
        // Connections are defined where the lowest ID is first.
        var connections = new HashSet<(int, int)>();
        foreach (var line in input.SplitByNewline())
        {
            var parts = line.Split(['-', ',']).Select(int.Parse).ToList();
            for (var i = 1; i < parts.Count; i++)
            {
                var first = parts[0] < parts[i] ? parts[0] : parts[i];
                var last = parts[0] > parts[i] ? parts[0] : parts[i];
                connections.Add((first, last));
            }
        }

        return connections;
    }

    private static HashSet<int> AllIDs(HashSet<(int, int)> connections) =>
        [.. connections.SelectMany(c => new[] { c.Item1, c.Item2 })];

    private static (int[,], int, int) FindAlignedGrid(HashSet<(int, int)> connections, bool isExample)
    {
        /** Hard-coded in problem definition.
         * 
         * Real input:
         * The light with ID 1 goes at coordinates 47,30.
         * The light with ID 2 goes at coordinates 29,59.
         * The light with ID 3 goes at coordinates 56,35.
         * 
         * Example:
         * The light with ID 1 goes at coordinates 11,20.
         * The light with ID 2 goes at coordinates 10,22.
         * The light with ID 3 goes at coordinates 12,20.
         * 
         * (Light 3 is redundant information.)
         */

        var expectedOne = isExample ? (11, 20) : (47, 30);
        var allIDs = AllIDs(connections);
        var gridSize = (int)Math.Sqrt(allIDs.Count);
        var allCorners = allIDs.Where(id => connections.Count(c => c.Item1 == id || c.Item2 == id) == 2).ToList();

        // Create grid and rotate/flip it until the reference coordinates match up.
        var anyCorner = allCorners.First();
        var anyNeighborConnection = connections.First(c => c.Item1 == anyCorner || c.Item2 == anyCorner);
        var anyCornerNeighbor = anyNeighborConnection.Item1 == anyCorner ? anyNeighborConnection.Item2 : anyNeighborConnection.Item1;

        var grid = CreateGrid(connections, anyCorner, anyCornerNeighbor, isExample);

        for (var rotations = 0; rotations < 4; rotations++)
        {
            var localLocationOfOne = FindCoordinateOf(grid, gridSize, 1);
            var xOffset = expectedOne.Item1 - localLocationOfOne.Item1;
            var yOffset = expectedOne.Item2 - localLocationOfOne.Item2;

            if (IsCorrectOrientation(grid, gridSize, xOffset, yOffset, isExample))
            {
                return (grid, xOffset, yOffset);
            }

            grid = grid.RotateCW();
        }

        grid = grid.FlipHorizontal();

        for (var rotations = 0; rotations < 4; rotations++)
        {
            var localLocationOfOne = FindCoordinateOf(grid, gridSize, 1);
            var xOffset = expectedOne.Item1 - localLocationOfOne.Item1;
            var yOffset = expectedOne.Item2 - localLocationOfOne.Item2;

            if (IsCorrectOrientation(grid, gridSize, xOffset, yOffset, isExample))
            {
                return (grid, xOffset, yOffset);
            }

            grid = grid.RotateCW();
        }

        throw new SolutionNotFoundException();
    }

    private static bool IsCorrectOrientation(int[,] grid, int gridSize, int xOffset, int yOffset, bool isExample)
    {
        var expectedTwo = isExample ? (10, 22) : (29, 59);
        var localTwo = FindCoordinateOf(grid, gridSize, 2);
        var actualTwo = (xOffset + localTwo.Item1, yOffset + localTwo.Item2);
        return expectedTwo.Item1 == actualTwo.Item1 && expectedTwo.Item2 == actualTwo.Item2;
    }

    private static int[,] CreateGrid(HashSet<(int, int)> connections, int topLeft, int topLeftToRight, bool isExample)
    {
        var allIDs = AllIDs(connections);
        var gridSize = (int)Math.Sqrt(allIDs.Count);
        var result = new int[gridSize, gridSize];

        result[0, 0] = topLeft;
        result[0, 1] = topLeftToRight;

        // from here, find cells that can only be fulfilled in one possible way
        // keep finding and filling until all IDs are used

        // the most convoluted algorithm ever.
        // it's also very slow for real puzzle input.
        // it works, but it needs optimization badly.

        // go in a spiral -- should be O(n)!

        var allCorners = allIDs.Where(id => connections.Count(c => c.Item1 == id || c.Item2 == id) == 2).ToList();
        var allEdges = allIDs.Where(id => connections.Count(c => c.Item1 == id || c.Item2 == id) == 3).ToList();
        var allInteriors = allIDs.Where(id => connections.Count(c => c.Item1 == id || c.Item2 == id) == 4).ToList();

        var added1 = false;
        var added2 = false;
        var addedTarget = false;

        allCorners.Remove(topLeft);
        allEdges.Remove(topLeftToRight);

        while (true)
        {
            for (var y = 0; y < gridSize; y++)
            {
                for (var x = 0; x < gridSize; x++)
                {
                    if (result[x, y] > 0)
                    {
                        continue;
                    }

                    var isCorner = (x == gridSize - 1 && y == 0) ||
                        (x == gridSize - 1 && y == gridSize - 1) ||
                        (x == 0 && y == gridSize - 1);
                    if (isCorner)
                    {
                        foreach (var candidate in allCorners)
                        {
                            var neighborCoords = NeighborsOf(x, y, gridSize);
                            var neighborValues = neighborCoords.Select(c => result[c.Item1, c.Item2]);
                            var filledNeighborValues = neighborValues.Where(v => v > 0);
                            if (filledNeighborValues.Any())
                            {
                                var n = filledNeighborValues.First();
                                var connectionsToNeighbor = connections.Where(c => c.Item1 == n || c.Item2 == n);
                                var c = connectionsToNeighbor.FirstOrDefault(c => c.Item1 == candidate || c.Item2 == candidate);
                                if (c.Item1 != 0)
                                {
                                    // Found a match; fill in
                                    allCorners.Remove(candidate);
                                    result[x, y] = candidate;
                                    break;
                                }
                            }
                        }
                    }

                    if (result[x, y] > 0)
                    {
                        continue;
                    }

                    var isEdge = x == 0 || y == 0 || x == gridSize - 1 || y == gridSize - 1;
                    if (isEdge)
                    {
                        foreach (var candidate in allEdges)
                        {
                            var neighborCoords = NeighborsOf(x, y, gridSize);
                            var neighborValues = neighborCoords.Select(c => result[c.Item1, c.Item2]);
                            var filledNeighborValues = neighborValues.Where(v => v > 0);
                            if (filledNeighborValues.Any())
                            {
                                var candidateConnections = connections.Where(c => c.Item1 == candidate || c.Item2 == candidate);
                                var candidateNeighborIDs = candidateConnections.Select(c => c.Item1 == candidate ? c.Item2 : c.Item1);
                                if (candidateNeighborIDs.Any(id => filledNeighborValues.Contains(id)))
                                {
                                    // Found a match; fill in
                                    allEdges.Remove(candidate);
                                    result[x, y] = candidate;
                                    break;
                                }
                            }
                        }
                    }

                    if (result[x, y] > 0)
                    {
                        continue;
                    }

                    // In the middle of the grid; can't fill out unless there is only 1 possibility
                    // so we need at least 2 neighbors filled in
                    foreach (var candidate in allInteriors)
                    {
                        var neighborCoords = NeighborsOf(x, y, gridSize);
                        var neighborValues = neighborCoords.Select(c => result[c.Item1, c.Item2]);
                        var filledNeighborValues = neighborValues.Where(v => v > 0);
                        if (filledNeighborValues.Count() >= 2)
                        {
                            var candidateConnections = connections.Where(c => c.Item1 == candidate || c.Item2 == candidate);
                            var candidateNeighborIDs = candidateConnections.Select(c => c.Item1 == candidate ? c.Item2 : c.Item1);
                            if (candidateNeighborIDs.Count(id => filledNeighborValues.Contains(id)) >= 2)
                            {
                                // Found a match; fill in
                                allInteriors.Remove(candidate);
                                result[x, y] = candidate;

                                if (candidate == 1)
                                {
                                    added1 = true;
                                }
                                else if (candidate == 2)
                                {
                                    added2 = true;
                                }
                                else if ((isExample && candidate == 7) || candidate == 2026)
                                {
                                    addedTarget = true;
                                }

                                // We can stop once we've found locations
                                // for the three ids we actually care about.
                                if (added1 && added2 && addedTarget)
                                {
                                    return result;
                                }

                                break;
                            }
                        }
                    }
                }
            }
        }
    }

    private static IEnumerable<(int, int)> NeighborsOf(int x, int y, int gridSize)
    {
        if (x > 0) yield return (x - 1, y);
        if (x < gridSize - 1) yield return (x + 1, y);
        if (y > 0) yield return (x, y - 1);
        if (y < gridSize - 1) yield return (x, y + 1);
    }

    private static (int, int) FindCoordinateOf(int[,] grid, int gridSize, int value)
    {
        for (var y = 0; y < gridSize; y++)
        {
            for (var x = 0; x < gridSize; x++)
            {
                if (grid[x, y] == value)
                {
                    return (x, y);
                }
            }
        }

        throw new SolutionNotFoundException();
    }
}
