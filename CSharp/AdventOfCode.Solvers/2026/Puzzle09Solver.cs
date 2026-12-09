using AdventOfCode.Core.Geometry;
using AdventOfCode.Core.StringUtilities;

namespace AdventOfCode.Solvers._2026;

public class Puzzle09Solver : PuzzleSolver
{
    public override object SolvePartOne(string input) =>
        CostOf(WithKnownTraces(new CharacterMatrix(input)), ShouldPrint);

    public override object SolvePartTwo(string input)
    {
        var grid = WithKnownTraces(new CharacterMatrix(input));
        Console.WriteLine(grid.DisplayString);
        var targetLoopSize = grid.Width * grid.Height - grid.FindAllCharacters('#').Count();
        var (_, solution) = TrySolve(grid, targetLoopSize);
        return CostOf(solution!, ShouldPrint);
    }

    private static (bool, CharacterMatrix? grid) TrySolve(CharacterMatrix grid, int targetLoopSize)
    {
        var loopSize = LoopSize(grid);
        if (loopSize == targetLoopSize)
            return (true, grid);

        var allPeriods = grid.FindAllCharacters('.');

        if (!allPeriods.Any())
            return (false, null);

        var firstPeriod = allPeriods.First();
        var candidates = PotentialValues(grid, firstPeriod);
        foreach (var candidate in candidates)
        {
            var newGrid = new CharacterMatrix(grid);
            newGrid.SetCharacter(firstPeriod, candidate);
            var (couldSolve, solution) = TrySolve(newGrid, targetLoopSize);
            if (couldSolve)
                return (true, solution);
        }
        return (false, null);
    }

    private static long CostOf(CharacterMatrix grid, bool shouldPrint = false)
    {
        var answerTotal = 0L;
        foreach (var coord in grid.AllCoordinates)
        {
            var charHere = grid.CharAt(coord);
            var printTime = PrintTime(charHere);
            var printFactor = 1L + 1000 * coord.X + coord.Y;
            var totalPrintTime = printTime * printFactor;
            answerTotal += totalPrintTime;

            if (shouldPrint)
            {
                grid.SetCharacter(coord, PrintChar(charHere));
            }
        }

        if (shouldPrint)
        {
            Console.WriteLine(grid.DisplayString);
        }
        return answerTotal;
    }

    private static int PrintTime(char c) => c switch
    {
        '|' => 2,
        '-' => 3,
        'F' => 5,
        '7' => 7,
        'L' => 11,
        'J' => 13,
        _ => 0
    };

    private static char PrintChar(char c) => c switch
    {
        '|' => '│',
        '-' => '─',
        'F' => '┌',
        '7' => '┐',
        'L' => '└',
        'J' => '┘',
        '#' => ' ',
        _ => c
    };

    private static CharacterMatrix WithKnownTraces(CharacterMatrix grid)
    {
        bool somethingChanged;
        do
        {
            (grid, somethingChanged) = SinglePass(grid);
        } while (somethingChanged);
        return grid;
    }

    private static (CharacterMatrix, bool) SinglePass(CharacterMatrix grid)
    {
        var somethingChanged = false;
        foreach (var coord in grid.AllCoordinates)
        {
            var charAt = grid.CharAt(coord);

            if (charAt == '#')
            {
                continue;
            }
            else if (charAt == '.')
            {
                // All '.' are traces. They cannot be obstructions.
                var east = GetNeighborOf(grid, coord, Direction.East);
                var south = GetNeighborOf(grid, coord, Direction.South);
                var west = GetNeighborOf(grid, coord, Direction.West);
                var north = GetNeighborOf(grid, coord, Direction.North);
                var newChar = DeterminedKind(east, south, west, north);

                if (newChar != '.')
                {
                    // Set on grid
                    grid.SetCharacter(coord, newChar);
                    somethingChanged = true;
                }
            }
        }
        return (grid, somethingChanged);
    }

    private static NeighborStatus GetNeighborOf(CharacterMatrix grid, Coord coord, Direction direction)
    {
        var neighborCoord = coord.Go(direction);
        if (!grid.IsInBounds(neighborCoord))
        {
            return NeighborStatus.Obstructed;
        }

        var neighborChar = grid.CharAt(neighborCoord);
        if (neighborChar == '#')
            return NeighborStatus.Obstructed;

        if (neighborChar == '.')
            return NeighborStatus.Unknown;

        if (direction == Direction.North)
        {
            if (neighborChar == 'L' || neighborChar == 'J' || neighborChar == '-')
                return NeighborStatus.Obstructed;
            if (neighborChar == 'F' || neighborChar == '7' || neighborChar == '|')
                return NeighborStatus.Unobstructed;
            throw new NotSupportedException();
        }

        if (direction == Direction.South)
        {
            if (neighborChar == '7' || neighborChar == 'F' || neighborChar == '-')
                return NeighborStatus.Obstructed;
            if (neighborChar == 'L' || neighborChar == 'J' || neighborChar == '|')
                return NeighborStatus.Unobstructed;
            throw new NotSupportedException();
        }

        if (direction == Direction.East)
        {
            if (neighborChar == 'L' || neighborChar == 'F' || neighborChar == '|')
                return NeighborStatus.Obstructed;
            if (neighborChar == '7' || neighborChar == 'J' || neighborChar == '-')
                return NeighborStatus.Unobstructed;
            throw new NotSupportedException();
        }

        if (direction == Direction.West)
        {
            if (neighborChar == '7' || neighborChar == 'J' || neighborChar == '|')
                return NeighborStatus.Obstructed;
            if (neighborChar == 'L' || neighborChar == 'F' || neighborChar == '-')
                return NeighborStatus.Unobstructed;
            throw new NotSupportedException();
        }

        throw new NotSupportedException();
    }

    private static char DeterminedKind(NeighborStatus east, NeighborStatus south, NeighborStatus west, NeighborStatus north)
    {
        // Two edges are definitely unobstructed, so it can only be one thing
        if (north == NeighborStatus.Unobstructed && south == NeighborStatus.Unobstructed)
            return '|';

        if (east == NeighborStatus.Unobstructed && west == NeighborStatus.Unobstructed)
            return '-';

        if (east == NeighborStatus.Unobstructed && north == NeighborStatus.Unobstructed)
            return 'L';

        if (east == NeighborStatus.Unobstructed && south == NeighborStatus.Unobstructed)
            return 'F';

        if (west == NeighborStatus.Unobstructed && north == NeighborStatus.Unobstructed)
            return 'J';

        if (west == NeighborStatus.Unobstructed && south == NeighborStatus.Unobstructed)
            return '7';

        // Two edges are definitely obstructed, so it can only be one thing
        if (north == NeighborStatus.Obstructed && south == NeighborStatus.Obstructed)
            return '-';

        if (east == NeighborStatus.Obstructed && west == NeighborStatus.Obstructed)
            return '|';

        if (west == NeighborStatus.Obstructed && north == NeighborStatus.Obstructed)
            return 'F';

        if (east == NeighborStatus.Obstructed && north == NeighborStatus.Obstructed)
            return '7';

        if (west == NeighborStatus.Obstructed && south == NeighborStatus.Obstructed)
            return 'L';

        if (east == NeighborStatus.Obstructed && south == NeighborStatus.Obstructed)
            return 'J';

        // Still unknown
        return '.';
    }

    private static IEnumerable<char> PotentialValues(CharacterMatrix grid, Coord coord)
    {
        var east = GetNeighborOf(grid, coord, Direction.East);
        var south = GetNeighborOf(grid, coord, Direction.South);
        var west = GetNeighborOf(grid, coord, Direction.West);
        var north = GetNeighborOf(grid, coord, Direction.North);

        if (east != NeighborStatus.Obstructed && north != NeighborStatus.Obstructed &&
            west != NeighborStatus.Unobstructed && south != NeighborStatus.Unobstructed)
            yield return 'L';
        if (west != NeighborStatus.Obstructed && north != NeighborStatus.Obstructed &&
            east != NeighborStatus.Unobstructed && south != NeighborStatus.Unobstructed)
            yield return 'J';
        if (east != NeighborStatus.Obstructed && south != NeighborStatus.Obstructed &&
            west != NeighborStatus.Unobstructed && north != NeighborStatus.Unobstructed)
            yield return 'F';
        if (west != NeighborStatus.Obstructed && south != NeighborStatus.Obstructed &&
            east != NeighborStatus.Unobstructed && north != NeighborStatus.Unobstructed)
            yield return '7';
        if (north != NeighborStatus.Obstructed && south != NeighborStatus.Obstructed &&
            east != NeighborStatus.Unobstructed && west != NeighborStatus.Unobstructed)
            yield return '|';
        if (east != NeighborStatus.Obstructed && west != NeighborStatus.Obstructed &&
            north != NeighborStatus.Unobstructed && south != NeighborStatus.Unobstructed)
            yield return '-';
    }

    // Find the loop in the grid, if one exists; return its size. If not, return 0.
    private static int LoopSize(CharacterMatrix grid)
    {
        var coordsToCheck = new HashSet<Coord>(grid.AllCoordinates);
        while (coordsToCheck.Count != 0)
        {
            var firstCoord = coordsToCheck.First();
            var currentCoord = firstCoord;
            coordsToCheck.Remove(currentCoord);
            var charHere = grid.CharAt(firstCoord);
            if (charHere == '.' || charHere == '#')
                continue;

            var direction = Direction.Undefined;
            var loopSize = 0;
            do
            {
                coordsToCheck.Remove(currentCoord);
                direction = NextDirection(charHere, direction);
                currentCoord = currentCoord.Go(direction);
                charHere = grid.CharAt(currentCoord);
                loopSize++;
            } while (currentCoord != firstCoord && charHere != '.');

            if (currentCoord == firstCoord)
                return loopSize;
        }

        return 0;
    }

    private static Direction NextDirection(char c, Direction startingDirection) => c switch
    {
        '-' when startingDirection == Direction.Undefined => Direction.East,
        '-' when startingDirection == Direction.West => Direction.West,
        '-' when startingDirection == Direction.East => Direction.East,

        '|' when startingDirection == Direction.Undefined => Direction.South,
        '|' when startingDirection == Direction.North => Direction.North,
        '|' when startingDirection == Direction.South => Direction.South,

        'F' when startingDirection == Direction.Undefined => Direction.East,
        'F' when startingDirection == Direction.North => Direction.East,
        'F' when startingDirection == Direction.West => Direction.South,

        'J' when startingDirection == Direction.Undefined => Direction.West,
        'J' when startingDirection == Direction.South => Direction.West,
        'J' when startingDirection == Direction.East => Direction.North,

        '7' when startingDirection == Direction.Undefined => Direction.West,
        '7' when startingDirection == Direction.North => Direction.West,
        '7' when startingDirection == Direction.East => Direction.South,

        'L' when startingDirection == Direction.Undefined => Direction.East,
        'L' when startingDirection == Direction.South => Direction.East,
        'L' when startingDirection == Direction.West => Direction.North,

        _ => throw new NotSupportedException(),
    };

    private enum NeighborStatus
    {
        Unknown,
        Unobstructed,
        Obstructed
    }
}
