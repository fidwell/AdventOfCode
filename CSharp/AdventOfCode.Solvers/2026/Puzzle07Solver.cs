using System.Text.RegularExpressions;
using AdventOfCode.Core.StringUtilities;
using AdventOfCode.Solvers.Common;

namespace AdventOfCode.Solvers._2026;

public partial class Puzzle07Solver : PuzzleSolver
{
    public override object SolvePartOne(string input) => ExpectedCoordFormat(ParseAllLocations("SHOVEL", input.SplitByNewline().ToList()));

    public override object SolvePartTwo(string input) => ExpectedCoordFormat(ParseAllLocations("X", input.SplitByNewline().ToList()));

    private readonly Dictionary<string, Coord> foundLocations = [];

    private Coord ParseAllLocations(string goal, List<string> directions)
    {
        // Also get info from "duplicate" directions:
        //
        // A is between B and C
        // D is between B and C
        // therefore A = D
        //
        // A is 2,3 from B
        // C is 2,3 from B
        // therefore A = C

        // This is still not sufficient for part 2.
        // Might need to solve as a giant system of equations.

        var betweens = directions.Where(d => d.Contains("between"));
        var betweenGroups = betweens.GroupBy(b => b.Substring(b.IndexOf(" "))).Where(g => g.Count() > 1);
        foreach (var group in betweenGroups)
        {
            for (var i = 0; i < group.Count(); i++)
            {
                for (var j = i + 1; j < group.Count(); j++)
                {
                    var first = group.ElementAt(i).Split(" ").First();
                    var second = group.ElementAt(j).Split(" ").First();
                    directions.Add($"{first} equals {second}");
                }
            }
        }

        var froms = directions.Where(d => d.Contains("from"));
        var fromGroups = froms.GroupBy(b => b.Substring(b.IndexOf(" "))).Where(g => g.Count() > 1);
        foreach (var group in fromGroups)
        {
            for (var i = 0; i < group.Count(); i++)
            {
                for (var j = i + 1; j < group.Count(); j++)
                {
                    var first = group.ElementAt(i).Split(" ").First();
                    var second = group.ElementAt(j).Split(" ").First();
                    directions.Add($"{first} equals {second}");
                }
            }
        }

        var queue = new Queue<string>(directions);
        while (queue.Count != 0)
        {
            if (foundLocations.TryGetValue(goal, out (int, int) goalLocation))
            {
                return goalLocation;
            }

            var direction = queue.Dequeue();
            var parts = direction.Split(' ');

            if (direction.Contains("is at"))
            {
                var coords = NumberRegex.Matches(parts[3]).Select(m => int.Parse(m.Value)).ToArray();
                Coord asCoord = (coords[0], coords[1]);
                foundLocations.TryAdd(parts[0], asCoord);
                continue;
            }

            if (direction.Contains("from"))
            {
                var source = parts[0];
                var target = parts[4];

                if (foundLocations.TryGetValue(source, out (int, int) sourceLoc))
                {
                    var offset = FromOffset(direction);
                    var targetCoord = (sourceLoc.Item1 - offset.Item1, sourceLoc.Item2 - offset.Item2);
                    foundLocations.TryAdd(target, targetCoord);
                    continue;
                }
                else if (foundLocations.TryGetValue(target, out (int, int) targetLoc))
                {
                    var offset = FromOffset(direction);
                    var sourceCoord = (targetLoc.Item1 + offset.Item1, targetLoc.Item2 + offset.Item2);
                    foundLocations.TryAdd(source, sourceCoord);
                    continue;
                }
            }

            if (direction.Contains("between"))
            {
                var leftEnd = parts[3];
                var rightEnd = parts[5];
                var center = parts[0];

                if (foundLocations.TryGetValue(leftEnd, out (int, int) leftEndLoc1) &&
                    foundLocations.TryGetValue(rightEnd, out (int, int) rightEndLoc1))
                {
                    var centerLoc = ((leftEndLoc1.Item1 + rightEndLoc1.Item1) / 2, (leftEndLoc1.Item2 + rightEndLoc1.Item2) / 2);
                    foundLocations.TryAdd(center, centerLoc);
                    continue;
                }
                else if (foundLocations.TryGetValue(leftEnd, out (int, int) leftEndLoc2) &&
                    foundLocations.TryGetValue(center, out (int, int) centerLoc2))
                {
                    var diff2 = (centerLoc2.Item1 - leftEndLoc2.Item1, centerLoc2.Item2 - leftEndLoc2.Item2);
                    var rightEndLoc = (centerLoc2.Item1 + diff2.Item1, centerLoc2.Item2 + diff2.Item2);
                    foundLocations.TryAdd(rightEnd, rightEndLoc);
                    continue;
                }
                else if (foundLocations.TryGetValue(center, out (int, int) centerLoc3) &&
                    foundLocations.TryGetValue(rightEnd, out (int, int) rightEndLoc3))
                {
                    var diff3 = (centerLoc3.Item1 - rightEndLoc3.Item1, centerLoc3.Item2 - rightEndLoc3.Item2);
                    var leftEndLoc = (centerLoc3.Item1 + diff3.Item1, centerLoc3.Item2 + diff3.Item2);
                    foundLocations.TryAdd(leftEnd, leftEndLoc);
                    continue;
                }
            }

            if (direction.Contains("equals"))
            {
                var first = parts[0];
                var second = parts[2];
                if (foundLocations.TryGetValue(first, out (int, int) firstLoc))
                {
                    foundLocations.TryAdd(second, firstLoc);
                    continue;
                }
                else if (foundLocations.TryGetValue(second, out (int, int) secondLoc))
                {
                    foundLocations.TryAdd(first, secondLoc);
                    continue;
                }
            }

            // Not found yet; re-enqueue for another pass
            queue.Enqueue(direction);
            Console.WriteLine($"{foundLocations.Count} found, {queue.Count} in queue");
        }

        throw new SolutionNotFoundException();
    }

    private static Coord FromOffset(string direction)
    {
        var offsets = Regex.Matches(direction, @"((\+|\-)\d+)").Select(m => int.Parse(m.Value)).ToArray();
        return (offsets[0], offsets[1]);
    }

    private static string ExpectedCoordFormat(Coord c) => $"{c.Item1},{c.Item2}";

    [GeneratedRegex(@"(\d+)")]
    private static partial Regex NumberRegex { get; }
}
