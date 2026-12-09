using AdventOfCode.Core.Geometry;
using AdventOfCode.Core.StringUtilities;
using AdventOfCode.Solvers.Common;

namespace AdventOfCode.Solvers._2026;

public class Puzzle09Solver : PuzzleSolver
{
    public override object SolvePartOne(string input)
    {
        var grid = new CharacterMatrix(input);
        ApplyKnownTraces(grid);
        return CostOf(grid, ShouldPrint);
    }

    public override object SolvePartTwo(string input)
    {
        var grid = new CharacterMatrix(input);
        ApplyKnownTraces(grid);

        if (ShouldPrint)
        {
            PrintGrid(grid);
        }

        var targetLoopSize = grid.Width * grid.Height - grid.FindAllCharacters('#').Count();
        var allPeriods = grid.FindAllCharacters('.');
        var candidates = allPeriods.ToDictionary(c => c, c => PotentialValues(grid, c));
        while (allPeriods.Any())
        {

            foreach (var period in allPeriods)
            {
                foreach (var candidate in candidates[period])
                {
                    var result = CheckValidity(grid, period, candidate, targetLoopSize);
                    if (result.Item1 == ValidityCheckResult.SolutionFound)
                    {
                        return CostOf(result.Item2!, ShouldPrint);
                    }
                    if (result.Item1 == ValidityCheckResult.Invalid)
                    {
                        candidates[period] = candidates[period].Except([candidate]);
                    }
                }

                if (!candidates[period].Any())
                {
                    throw new SolutionNotFoundException();
                }

                if (candidates[period].Count() == 1)
                {
                    grid.SetCharacter(period, candidates[period].Single());
                    candidates.Remove(period);
                    if (ShouldPrint)
                    {
                        PrintGrid(grid);
                    }
                }
            }
            allPeriods = grid.FindAllCharacters('.');
        }

        throw new SolutionNotFoundException();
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

    private static void PrintGrid(CharacterMatrix grid)
    {
        var copy = new CharacterMatrix(grid.Width, grid.Height, '\0');
        foreach (var coordinate in copy.AllCoordinates)
        {
            copy.SetCharacter(coordinate, PrintChar(grid.CharAt(coordinate)));
        }

        Console.WriteLine();
        Console.WriteLine(copy.DisplayString);
    }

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

    private static void ApplyKnownTraces(CharacterMatrix grid)
    {
        bool somethingChanged;
        do
        {
            somethingChanged = SinglePass(grid);
        } while (somethingChanged);
    }

    private static bool SinglePass(CharacterMatrix grid)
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
        return somethingChanged;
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

    private static (ValidityCheckResult, CharacterMatrix?) CheckValidity(
        CharacterMatrix grid, Coord coord, char newValue, int targetLoopSize)
    {
        var copy = new CharacterMatrix(grid);
        copy.SetCharacter(coord, newValue);
        ApplyKnownTraces(copy);

        // Check for bad connections
        // Might be redundant with part 1's algorithm
        foreach (var neighbor in copy.CoordinatesOfNeighbors(coord, allEight: false))
        {
            var neighborValue = copy.CharAt(neighbor);

            if (neighbor.X < coord.X && MisconnectedWestEast(neighborValue, newValue))
                return (ValidityCheckResult.Invalid, null);
            if (coord.X < neighbor.X && MisconnectedWestEast(newValue, neighborValue))
                return (ValidityCheckResult.Invalid, null);
            if (neighbor.Y < coord.Y && MisconnectedNorthSouth(neighborValue, newValue))
                return (ValidityCheckResult.Invalid, null);
            if (coord.Y < neighbor.Y && MisconnectedNorthSouth(newValue, neighborValue))
                return (ValidityCheckResult.Invalid, null);
        }

        var loopSize = FindLoopAt(copy, coord, newValue);

        if (loopSize == targetLoopSize)
            return (ValidityCheckResult.SolutionFound, copy);

        if (loopSize > 0)
            return (ValidityCheckResult.Invalid, null);

        return (ValidityCheckResult.PotentiallyValid, null);
    }

    private enum ValidityCheckResult
    {
        Invalid,
        PotentiallyValid,
        SolutionFound
    }

    private static bool MisconnectedWestEast(char west, char east) =>
        (west == '|' && east == '7') ||
        (west == '|' && east == 'J') ||
        (west == '|' && east == '-') ||
        (west == 'J' && east == '7') ||
        (west == 'J' && east == 'J') ||
        (west == 'J' && east == '-') ||
        (west == '7' && east == '7') ||
        (west == '7' && east == 'J') ||
        (west == '7' && east == '-') ||
        (west == '-' && east == 'F') ||
        (west == '-' && east == 'L') ||
        (west == '-' && east == '|') ||
        (west == 'F' && east == 'F') ||
        (west == 'F' && east == 'L') ||
        (west == 'F' && east == '|') ||
        (west == 'L' && east == 'F') ||
        (west == 'L' && east == 'L') ||
        (west == 'L' && east == '|');

    private static bool MisconnectedNorthSouth(char north, char south) =>
        (north == '-' && south == '|') ||
        (north == '-' && south == 'J') ||
        (north == '-' && south == 'L') ||
        (north == 'J' && south == '|') ||
        (north == 'J' && south == 'J') ||
        (north == 'J' && south == 'L') ||
        (north == 'F' && south == '-') ||
        (north == 'F' && south == '7') ||
        (north == 'F' && south == 'F') ||
        (north == '7' && south == '7') ||
        (north == '7' && south == 'F') ||
        (north == '7' && south == '-') ||
        (north == 'L' && south == '|') ||
        (north == 'L' && south == 'J') ||
        (north == 'L' && south == 'L') ||
        (north == '|' && south == 'F') ||
        (north == '|' && south == '7') ||
        (north == '|' && south == '-');

    private static int FindLoopAt(CharacterMatrix grid, Coord start, char startChar)
    {
        var loopSize = 0;
        foreach (var startDir in DefaultDirection(startChar))
        {
            Coord coord = start;
            var direction = startDir;
            do
            {
                coord = coord.Go(direction);
                loopSize++;
                if (coord == start)
                    return loopSize;
                direction = NextDirection(direction, grid.CharAt(coord));
            } while (direction != Direction.Undefined);
        }
        return 0;
    }

    private static Direction[] DefaultDirection(char value) => value switch
    {
        '-' => [Direction.West, Direction.East],
        '|' => [Direction.North, Direction.South],
        'F' => [Direction.South, Direction.East],
        'J' => [Direction.West, Direction.North],
        'L' => [Direction.North, Direction.East],
        '7' => [Direction.West, Direction.South],
        _ => throw new NotSupportedException()
    };

    private static Direction NextDirection(Direction direction, char value) => value switch
    {
        '-' when direction == Direction.Undefined => Direction.East,
        '-' when direction == Direction.East => Direction.East,
        '-' when direction == Direction.West => Direction.West,
        '|' when direction == Direction.Undefined => Direction.South,
        '|' when direction == Direction.South => Direction.South,
        '|' when direction == Direction.North => Direction.North,
        'F' when direction == Direction.Undefined => Direction.East,
        'F' when direction == Direction.North => Direction.East,
        'F' when direction == Direction.West => Direction.South,
        'J' when direction == Direction.Undefined => Direction.North,
        'J' when direction == Direction.East => Direction.North,
        'J' when direction == Direction.South => Direction.West,
        'L' when direction == Direction.Undefined => Direction.East,
        'L' when direction == Direction.South => Direction.East,
        'L' when direction == Direction.West => Direction.North,
        '7' when direction == Direction.Undefined => Direction.South,
        '7' when direction == Direction.East => Direction.South,
        '7' when direction == Direction.North => Direction.West,
        _ => Direction.Undefined
    };

    private enum NeighborStatus
    {
        Unknown,
        Unobstructed,
        Obstructed
    }
}
