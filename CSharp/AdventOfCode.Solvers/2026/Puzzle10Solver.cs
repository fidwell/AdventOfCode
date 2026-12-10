using AdventOfCode.Core.Geometry;
using AdventOfCode.Core.StringUtilities;
using AdventOfCode.Solvers.Common;

namespace AdventOfCode.Solvers._2026;

public class Puzzle10Solver : PuzzleSolver
{
    public override object SolvePartOne(string input)
    {
        var regions = input.Chunk();
        var grids = regions.Select(r => new CharacterMatrix(r));
        var counts = grids.Select(CountForRegion);
        var product = counts.Aggregate(1L, (a, b) => a * b);
        return product;
    }

    public override object SolvePartTwo(string input) => throw new NotImplementedException();

    private static int CountForRegion(CharacterMatrix grid)
    {
        var robotStarts = grid.FindAllCharacters('@');
        var counts = robotStarts.Select(r => MinInstructionCountFor(grid, r));
        return counts.Sum();
    }

    private static int MinInstructionCountFor(CharacterMatrix grid, Coord startingRobot)
    {
        var path = GeometryAlgorithms.FloodFill(grid, startingRobot, c => c != '#');
        var goal = grid.FindAllCharacters('S').Single(path.Contains);
        return AStar(path, startingRobot, goal);
    }

    private static int AStar(IEnumerable<Coord> validCoords, Coord start, Coord goal)
    {
        var initialState = new PathfindState(start, 0);
        var queue = new PriorityQueue<PathfindState, int>();
        queue.Enqueue(initialState, 0);

        var visitedCoords = new HashSet<Coord>();

        while (queue.Count > 0)
        {
            var thisState = queue.Dequeue();
            if (thisState.Coord == goal)
                return thisState.DistanceTraveled;

            visitedCoords.Add(thisState.Coord);
            var nextStates = GetNextStates(validCoords, thisState.Coord, thisState.DistanceTraveled);
            var unvisited = nextStates.Where(s => !visitedCoords.Contains(s.Coord));
            foreach (var nextState in unvisited)
            {
                queue.Enqueue(nextState, nextState.DistanceTraveled);
            }
        }

        throw new SolutionNotFoundException("Couldn't find end state");
    }

    private static IEnumerable<PathfindState> GetNextStates(IEnumerable<Coord> validCoords, Coord here, int distance)
    {
        Coord east = (here.X + 1, here.Y);
        Coord south = (here.X, here.Y + 1);
        Coord west = (here.X - 1, here.Y);
        Coord north = (here.X, here.Y - 1);
        foreach (var n in new Coord[] { east, south, west, north })
        {
            if (validCoords.Contains(n))
                yield return new PathfindState(n, distance + 1);
        }
    }

    private record struct PathfindState(Coord Coord, int DistanceTraveled);
}
