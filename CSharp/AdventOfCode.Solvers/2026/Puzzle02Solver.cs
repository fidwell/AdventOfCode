namespace AdventOfCode.Solvers._2026;

public class Puzzle02Solver : PuzzleSolver
{
    public override object SolvePartOne(string input)
    {
        var current = 0; // roygbv index 0, or 'r'
        var total = 0;

        foreach (var waypoint in input.ToCharArray())
        {
            var target = ToWaypointIndex(waypoint);

            if (target == -1)
            {
                break;
            }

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
        // Pretty naive. Could be optimized.

        var options = input.ToCharArray().Select(ToWaypointIndex).Where(w => w >= 0).ToList();
        var current = 0; // roygbv index 0, or 'r'
        var total = 0;

        while (options.Count != 0)
        {
            var distances = options.Select(w => DistanceTo(current, w));
            var max = distances.Max();
            var firstIndex = distances.TakeWhile(d => d != max).Count();

            total += max;
            current = options[firstIndex];

            options.RemoveAt(firstIndex);
        }

        return total;
    }

    private static int DistanceTo(int from, int to)
    {
        if (from >= to)
        {
            from -= 6;
        }
        return to - from;
    }

    private static int ToWaypointIndex(char w) => w switch
    {
        'r' => 0,
        'o' => 1,
        'y' => 2,
        'g' => 3,
        'b' => 4,
        'v' => 5,
        _ => -1,
    };
}
