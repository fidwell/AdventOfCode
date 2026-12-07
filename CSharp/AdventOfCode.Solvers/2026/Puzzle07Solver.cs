using System.Text.RegularExpressions;
using AdventOfCode.Core.StringUtilities;
using AdventOfCode.Solvers.Common;

namespace AdventOfCode.Solvers._2026;

public partial class Puzzle07Solver : PuzzleSolver
{
    public override object SolvePartOne(string input) => ExpectedCoordFormat(ParseAllLocations("SHOVEL", input.SplitByNewline()));

    public override object SolvePartTwo(string input) => ExpectedCoordFormat(ParseAllLocations("X", input.SplitByNewline()));

    private readonly Dictionary<string, Coord> foundLocations = [];

    private Coord ParseAllLocations(string goal, IEnumerable<string> directions)
    {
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
                foundLocations.Add(parts[0], asCoord);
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
                    foundLocations.Add(target, targetCoord);
                    continue;
                }
                else if (foundLocations.TryGetValue(target, out (int, int) targetLoc))
                {
                    var offset = FromOffset(direction);
                    var sourceCoord = (targetLoc.Item1 + offset.Item1, targetLoc.Item2 + offset.Item2);
                    foundLocations.Add(source, sourceCoord);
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
                    foundLocations.Add(center, centerLoc);
                    continue;
                }
                else if (foundLocations.TryGetValue(leftEnd, out (int, int) leftEndLoc2) &&
                    foundLocations.TryGetValue(center, out (int, int) centerLoc2))
                {
                    var diff2 = (centerLoc2.Item1 - leftEndLoc2.Item1, centerLoc2.Item2 - leftEndLoc2.Item2);
                    var rightEndLoc = (centerLoc2.Item1 + diff2.Item1, centerLoc2.Item2 + diff2.Item2);
                    foundLocations.Add(rightEnd, rightEndLoc);
                    continue;
                }
                else if (foundLocations.TryGetValue(center, out (int, int) centerLoc3) &&
                    foundLocations.TryGetValue(rightEnd, out (int, int) rightEndLoc3))
                {
                    var diff3 = (centerLoc3.Item1 - rightEndLoc3.Item1, centerLoc3.Item2 - rightEndLoc3.Item2);
                    var leftEndLoc = (centerLoc3.Item1 + diff3.Item1, centerLoc3.Item2 + diff3.Item2);
                    foundLocations.Add(leftEnd, leftEndLoc);
                    continue;
                }
            }

            // Not found yet; re-enqueue for another pass
            queue.Enqueue(direction);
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
