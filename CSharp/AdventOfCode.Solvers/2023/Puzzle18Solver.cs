using AdventOfCode.Core.Geometry;
using AdventOfCode.Core.StringUtilities;

namespace AdventOfCode.Solvers._2023;

public class Puzzle18Solver : PuzzleSolver
{
    public override string SolvePartOne(string input) =>
        Solve(input.SplitByNewline().Select(l => new Instruction(l, true))).ToString();

    public override string SolvePartTwo(string input) =>
        Solve([.. input.SplitByNewline().Select(l => new Instruction(l, false))]).ToString();

    private static long Solve(IEnumerable<Instruction> instructions) =>
        Shoelace(FindVertices(instructions)) + instructions.Sum(i => i.Amount) / 2 + 1;

    private static List<CoordLong> FindVertices(IEnumerable<Instruction> instructions)
    {
        var vertices = new List<CoordLong>();
        _ = instructions.Aggregate(new CoordLong(0, 0), (current, instruction) =>
        {
            var next = current.Go(instruction.Dir, instruction.Amount);
            vertices.Add(next);
            return next;
        });
        return vertices;
    }

    private static long Shoelace(List<CoordLong> vertices) =>
        Enumerable.Range(0, vertices.Count)
            .Select(i => Determinant(vertices[i], vertices[i == vertices.Count - 1 ? 0 : i + 1])).Sum() / 2;

    private static long Determinant(CoordLong p1, CoordLong p2) => p1.X * p2.Y - p2.X * p1.Y;

    private class Instruction
    {
        public Direction Dir { get; }
        public int Amount { get; }

        public Instruction(string input, bool isPartOne)
        {
            var split = input.Split(' ');
            if (isPartOne)
            {
                Dir = split[0][0].ToDirection();
                Amount = int.Parse(split[1]);
            }
            else
            {
                var colorString = split[2];
                Amount = Convert.ToInt32($"0x{colorString.Substring(2, 5)}", 16);
                Dir = colorString.Substring(7, 1)[0] switch
                {
                    '0' => Direction.Right,
                    '1' => Direction.Down,
                    '2' => Direction.Left,
                    '3' => Direction.Up,
                    _ => Direction.Undefined
                };
            }
        }
    }
}
