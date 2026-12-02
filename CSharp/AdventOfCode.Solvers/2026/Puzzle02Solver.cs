namespace AdventOfCode.Solvers._2026;

public class Puzzle02Solver : PuzzleSolver
{
    public override object SolvePartOne(string input)
    {
        var current = 0; // roygbv index 0, or 'r'
        var total = 0;

        foreach (var waypoint in input.Trim().ToCharArray())
        {
            var target = ToWaypointIndex(waypoint);

            if (target <= current)
            {
                current -= 6;
            }
            var diff = target - current;
            total += diff;
            current = target;
        }

        return total;
    }

    public override object SolvePartTwo(string input)
    {
        var dict = input.Trim()
            .ToCharArray()
            .Select(ToWaypointIndex)
            .GroupBy(w => w)
            .ToDictionary(w => w.Key, w => w.Count());
        var current = 0; // roygbv index 0, or 'r'
        var total = 0;

        // Greedy algorithm. Assume it's optimal to always take the farthest waypoint.
        while (dict.Count != 0)
        {
            var distances = dict.Select(w => (Key: w, Distance: DistanceTo(current, w.Key)));
            var max = distances.Max(d => d.Distance);
            var nextWaypoint = distances.First(d => d.Distance == max).Key.Key;

            // One "max" to get us there, then n-1 loops of length 6.
            var loopCount = dict[nextWaypoint] - 1;
            total += max + loopCount * 6;
            current = nextWaypoint;
            dict.Remove(nextWaypoint);
        }

        return total;
    }

    private static int DistanceTo(int from, int to) =>
        from < to
            ? to - from
            : to - from + 6;

    private static int ToWaypointIndex(char w) => w switch
    {
        'r' => 0,
        'o' => 1,
        'y' => 2,
        'g' => 3,
        'b' => 4,
        'v' => 5,
        _ => throw new NotSupportedException(),
    };
}
