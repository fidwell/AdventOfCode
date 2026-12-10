using AdventOfCode.Core.ArrayUtilities;
using AdventOfCode.Core.Geometry;
using AdventOfCode.Core.StringUtilities;
using AdventOfCode.Solvers.Common;

namespace AdventOfCode.Solvers._2026;

public class Puzzle10Solver : PuzzleSolver
{
    public override object SolvePartOne(string input) => Solve(input, false);

    public override object SolvePartTwo(string input) => Solve(input, true);

    private static long Solve(string input, bool isPartTwo) =>
        input.Chunk()
        .Select(r => new CharacterMatrix(r))
        .Select(g => CountForRegion(g, isPartTwo))
        .Aggregate(1L, (a, b) => a * b);

    private static int CountForRegion(CharacterMatrix grid, bool isPartTwo)
    {
        SingleRobotDistanceToGoalCache.Clear();
        Coord[] robotStarts = [.. grid.FindAllCharacters('@')];

        for (var i = 0; i < robotStarts.Length; i++)
        {
            SingleRobotDistanceToGoalCache.Add(i, []);
        }

        return isPartTwo
            ? MinInstructionCountForSeveralRobots(grid, robotStarts)
            : robotStarts.Sum(r => MinInstructionCountForOneRobot(grid, r));
    }

    private static int MinInstructionCountForOneRobot(CharacterMatrix grid, Coord startingRobot)
    {
        var path = new HashSet<Coord>(GeometryAlgorithms.FloodFill(grid, startingRobot, c => c != '#'));
        var goal = grid.FindAllCharacters('S').Single(path.Contains);
        return AStarOneRobot(0, path, startingRobot, goal);
    }

    private static int MinInstructionCountForSeveralRobots(CharacterMatrix grid, Coord[] startingRobots)
    {
        var robotCount = startingRobots.Length;

        var paths = new IEnumerable<Coord>[robotCount];
        var goals = new Coord[robotCount];

        for (var i = 0; i < robotCount; i++)
        {
            var robotStart = startingRobots[i];
            paths[i] = new HashSet<Coord>(GeometryAlgorithms.FloodFill(grid, robotStart, c => c != '#'));
            goals[i] = grid.FindAllCharacters('S').Single(paths[i].Contains);
            PrecacheDistancesToGoal(i, paths[i], goals[i]);
        }

        return AStarSeveralRobots(paths, startingRobots, goals);
    }

    private static void PrecacheDistancesToGoal(int robotIndex, IEnumerable<Coord> validCoords, Coord start)
    {
        SingleRobotDistanceToGoalCache[robotIndex].Clear();
        var queue = new Queue<PathfindState>();
        var initialState = new PathfindState(start, 0);
        queue.Enqueue(initialState);
        var visitedCoords = new HashSet<Coord>();

        while (queue.Count > 0)
        {
            var thisState = queue.Dequeue();
            visitedCoords.Add(thisState.Coord);
            SingleRobotDistanceToGoalCache[robotIndex].Add(thisState.Coord, thisState.InstructionCount);

            var nextStates = GetNextStates(validCoords, thisState.Coord, thisState.InstructionCount);
            var validStates = nextStates.Where(s => !visitedCoords.Contains(s.Coord));
            foreach (var nextState in validStates)
            {
                queue.Enqueue(nextState);
            }
        }
    }

    private static int AStarOneRobot(int robotIndex, IEnumerable<Coord> validCoords, Coord start, Coord goal)
    {
        var initialState = new PathfindState(start, 0);
        var queue = new PriorityQueue<PathfindState, int>();
        queue.Enqueue(initialState, 0);

        var visitedCoords = new HashSet<Coord>();

        while (queue.Count > 0)
        {
            var thisState = queue.Dequeue();
            if (thisState.Coord == goal)
            {
                SingleRobotDistanceToGoalCache[robotIndex].Add(start, thisState.InstructionCount);
                return thisState.InstructionCount;
            }

            visitedCoords.Add(thisState.Coord);
            var nextStates = GetNextStates(validCoords, thisState.Coord, thisState.InstructionCount);
            var unvisited = nextStates.Where(s => !visitedCoords.Contains(s.Coord));
            foreach (var nextState in unvisited)
            {
                queue.Enqueue(nextState, nextState.InstructionCount);
            }
        }

        throw new SolutionNotFoundException("Couldn't find end state");
    }

    private static int AStarSeveralRobots(IEnumerable<Coord>[] validCoords, Coord[] start, Coord[] end)
    {
        var initialState = new MultiPathfindState(start, 0);
        var queue = new PriorityQueue<MultiPathfindState, int>();
        queue.Enqueue(initialState, 0);
        var robotCount = start.Length;

        // Each set of all robot's coordinates.
        // This ensures we never reach a state we haven't already been in.
        var visitedStates = new HashSet<MultiPathfindState>();

        while (queue.Count > 0)
        {
            var thisState = queue.Dequeue();
            if (thisState.Coords.SequenceEqual(end))
                return thisState.InstructionCount;

            // Skip over any state we've already visited before
            // (it already had a lower instruction count)
            if (visitedStates.Contains(thisState))
                continue;

            visitedStates.Add(thisState);
            var nextStates = GetNextStates(validCoords, thisState.Coords, thisState.InstructionCount);
            var unvisited = nextStates.Where(s => !visitedStates.Contains(s));

            foreach (var nextState in unvisited)
            {
                var nextDistances = nextState.Coords.Select((c, i) =>
                    SingleRobotDistanceToGoalCache[i][c]);
                var furthestDistance = nextDistances.Max();

                // For priority queue: sort by minimum possible moves.
                var weight = nextState.InstructionCount + furthestDistance;

                queue.Enqueue(nextState, weight);
            }
        }

        throw new SolutionNotFoundException("Couldn't find end state");
    }

    // For one robot: Find all the next possible states it could have, given one more instruction.
    private static IEnumerable<PathfindState> GetNextStates(IEnumerable<Coord> validCoords, Coord here, int instructionCount)
    {
        Coord east = (here.X + 1, here.Y);
        Coord south = (here.X, here.Y + 1);
        Coord west = (here.X - 1, here.Y);
        Coord north = (here.X, here.Y - 1);
        foreach (var n in new Coord[] { east, south, west, north })
        {
            if (validCoords.Contains(n))
                yield return new PathfindState(n, instructionCount + 1);
        }
    }

    // For multiple robots: Find all the next possible states they could be in, given one more instruction.
    private static IEnumerable<MultiPathfindState> GetNextStates(
        IEnumerable<Coord>[] validCoords,
        Coord[] here, int instructionCount)
    {
        var robotCount = here.Length;

        foreach (var direction in DirectionExtensions.All4)
        {
            var resultingCoordsDown = new Coord[robotCount];
            for (var i = 0; i < robotCount; i++)
            {
                var thisRobotLocation = here[i];
                var potentialNextRobotLocation = thisRobotLocation.Go(direction);
                // If that next location isn't valid, nothing happens
                var nextRobotLocation = validCoords[i].Contains(potentialNextRobotLocation)
                    ? potentialNextRobotLocation
                    : thisRobotLocation;
                resultingCoordsDown[i] = nextRobotLocation;
            }
            yield return new MultiPathfindState(resultingCoordsDown, instructionCount + 1);
        }
    }

    private record struct PathfindState(Coord Coord, int InstructionCount);

    private record struct MultiPathfindState(Coord[] Coords, int InstructionCount)
    {
        public readonly bool Equals(MultiPathfindState other) => Coords.SequenceEqual(other.Coords);
        public override readonly int GetHashCode() => ArrayExtensions.GetHashCode(Coords.Select(c => c.GetHashCode()));
    }

    // Cache A* distance values for part 2.
    // Outer dictionary's key is the index for a single robot.
    // Inner dictionary's key is any coordinate that robot could land on.
    // Return value is the distance from that coordinate to the goal.
    // Must clear before calculating each region.
    private static readonly Dictionary<int, Dictionary<Coord, int>> SingleRobotDistanceToGoalCache = [];
}
