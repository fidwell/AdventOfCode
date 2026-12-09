using AdventOfCode.Core.Geometry;
using AdventOfCode.Core.StringUtilities;

namespace AdventOfCode.Solvers._2026;

public class Puzzle09Solver : PuzzleSolver
{
    public override object SolvePartOne(string input)
    {
        var grid = new CharacterMatrix(input);

        bool somethingChanged;
        do
        {
            (grid, somethingChanged) = SinglePass(grid);
        } while (somethingChanged);

        var answerTotal = 0L;
        foreach (var coord in grid.AllCoordinates)
        {
            var charHere = grid.CharAt(coord);
            var printTime = PrintTime(charHere);
            var printFactor = 1L + 1000 * coord.X + coord.Y;
            var totalPrintTime = printTime * printFactor;
            answerTotal += totalPrintTime;
        }
        return answerTotal;
    }

    public override object SolvePartTwo(string input) => throw new NotImplementedException();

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

    private enum NeighborStatus
    {
        Unknown,
        Unobstructed,
        Obstructed
    }
}
