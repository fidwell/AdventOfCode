using System.Diagnostics;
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
        var (grid, xOffset, yOffset) = FormGrid(connections, isExample);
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
        connections.SelectMany(c => new[] { c.Item1, c.Item2 }).ToHashSet();

    private static (int[,], int, int) FormGrid(HashSet<(int, int)> connections, bool isExample)
    {
        // Hard-coded in problem definition.
        /** Real input:
         * The light with ID 1 goes at coordinates 47,30.
         * The light with ID 2 goes at coordinates 29,59.
         * The light with ID 3 goes at coordinates 56,35.
         */
        /** Example:
         * The light with ID 1 goes at coordinates 11,20.
         * The light with ID 2 goes at coordinates 10,22.
         * The light with ID 3 goes at coordinates 12,20.
         */

        // 8 possible orientations:
        // - which corner ID is in the top-left
        // - which edge ID is to its immediate right

        var allIDs = AllIDs(connections);
        var gridSize = (int)Math.Sqrt(allIDs.Count);
        var allCorners = allIDs.Where(id => connections.Count(c => c.Item1 == id || c.Item2 == id) == 2).ToList();
        foreach (var corner in allCorners)
        {
            var neighborConnections = connections.Where(c => c.Item1 == corner || c.Item2 == corner);
            foreach (var neighborConnection in neighborConnections)
            {
                var sw = new Stopwatch();
                sw.Start();
                Console.WriteLine("Attempting to form grid...");

                var otherID = neighborConnection.Item1 == corner ? neighborConnection.Item2 : neighborConnection.Item1;
                var grid = CreateGrid(connections, corner, otherID, isExample);

                // Need to account for horizontal/vertical offset.
                var locOfOne = FindCoordinateOf(grid, gridSize, 1);
                var xOffset = (isExample ? 11 : 47) - locOfOne.Item1;
                var yOffset = (isExample ? 20 : 30) - locOfOne.Item2;

                try
                {
                    if (isExample)
                    {
                        if (grid[11 - xOffset, 20 - yOffset] == 1 &&
                            grid[10 - xOffset, 22 - yOffset] == 2 &&
                            grid[12 - xOffset, 20 - yOffset] == 3)
                        {

                            sw.Stop();
                            Console.WriteLine($"Grid is good! (Took {sw.Elapsed.TotalSeconds:0.00} s)");
                            return (grid, xOffset, yOffset);
                        }
                    }
                    else
                    {
                        if (grid[47 - xOffset, 30 - yOffset] == 1 &&
                            grid[29 - xOffset, 59 - yOffset] == 2 &&
                            grid[56 - xOffset, 35 - yOffset] == 3)
                        {
                            sw.Stop();
                            Console.WriteLine($"Grid is good! (Took {sw.Elapsed.TotalSeconds:0.00} s)");
                            return (grid, xOffset, yOffset);
                        }
                    }
                }
                catch (IndexOutOfRangeException)
                {
                    sw.Stop();
                    Console.WriteLine($"Grid is no good (OOB). (Took {sw.Elapsed.TotalSeconds:0.00} s)");
                    continue;
                }
                sw.Stop();
                Console.WriteLine($"Grid is no good. (Took {sw.Elapsed.TotalSeconds:0.00} s)");
            }
        }

        throw new SolutionNotFoundException();
    }

    private static int[,] CreateGrid(HashSet<(int, int)> connections, int topLeft, int topLeftToRight, bool isExample)
    {
        var allIDs = AllIDs(connections);
        var gridSize = (int)Math.Sqrt(allIDs.Count);
        var result = new int[gridSize, gridSize];

        var addedIDs = new HashSet<int>
        {
            topLeft,
            topLeftToRight
        };

        result[0, 0] = topLeft;
        result[0, 1] = topLeftToRight;

        // from here, find cells that can only be fulfilled in one possible way
        // keep finding and filling until all IDs are used

        // the most convoluted algorithm ever.
        // it's also very slow for real puzzle input.
        // it works, but it needs optimization badly.

        var allCorners = allIDs.Where(id => connections.Count(c => c.Item1 == id || c.Item2 == id) == 2).ToList();
        var allEdges = allIDs.Where(id => connections.Count(c => c.Item1 == id || c.Item2 == id) == 3).ToList();
        var allInteriors = allIDs.Where(id => connections.Count(c => c.Item1 == id || c.Item2 == id) == 4).ToList();

        allCorners.Remove(topLeft);
        allEdges.Remove(topLeftToRight);

        while (!(addedIDs.Contains(1) &&
            addedIDs.Contains(2) &&
            addedIDs.Contains(3) &&
            addedIDs.Contains(isExample ? 7 : 2026)))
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
                                    addedIDs.Add(candidate);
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
                                    addedIDs.Add(candidate);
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
                                addedIDs.Add(candidate);
                                break;
                            }
                        }
                    }
                }
            }
        }

        return result;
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
