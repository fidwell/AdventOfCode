using AdventOfCode.Core.StringUtilities;

namespace AdventOfCode.Solvers._2026;

public class Puzzle06Solver : PuzzleSolver
{
    public override object SolvePartOne(string input)
    {
        // Parse input. Create a list of all connections.
        // Connections are defined where the lowest ID is first.
        var connections = new HashSet<(int, int)>();
        var allIDs = new HashSet<int>();
        foreach (var line in input.SplitByNewline())
        {
            var parts = line.Split(['-', ',']).Select(int.Parse).ToList();
            for (var i = 1; i < parts.Count; i++)
            {
                var first = parts[0] < parts[i] ? parts[0] : parts[i];
                var last = parts[0] > parts[i] ? parts[0] : parts[i];
                connections.Add((first, last));
                allIDs.Add(first);
                allIDs.Add(last);
            }
        }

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

    public override object SolvePartTwo(string input) => throw new NotImplementedException();
}
