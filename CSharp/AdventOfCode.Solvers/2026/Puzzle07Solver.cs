using System.Text.RegularExpressions;
using AdventOfCode.Core.Geometry;
using AdventOfCode.Core.StringUtilities;
using AdventOfCode.Solvers.Common;
using Microsoft.Z3;

namespace AdventOfCode.Solvers._2026;

public partial class Puzzle07Solver : PuzzleSolver
{
    public override object SolvePartOne(string input) => JustZ3It("SHOVEL", input.SplitByNewline());

    public override object SolvePartTwo(string input) => JustZ3It("X", input.SplitByNewline());

    private static string JustZ3It(string goal, IEnumerable<string> directions)
    {
        var contextX = new Context();
        var contextY = new Context();
        var solverX = contextX.MkSolver();
        var solverY = contextY.MkSolver();

        var varsX = new Dictionary<string, RealExpr>();
        RealExpr VarX(string name)
        {
            if (!varsX.TryGetValue(name, out var v))
            {
                varsX[name] = v = contextX.MkRealConst(name);
            }
            return v;
        }
        var varsY = new Dictionary<string, RealExpr>();
        RealExpr VarY(string name)
        {
            if (!varsY.TryGetValue(name, out var v))
            {
                varsY[name] = v = contextY.MkRealConst(name);
            }
            return v;
        }

        foreach (var direction in directions)
        {
            var parts = direction.Split(" ");
            if (direction.Contains("is at"))
            {
                var variable = parts[0];
                var coordinate = FromOffset(parts[3]);

                solverX.Assert(contextX.MkEq(VarX(variable), contextX.MkInt(coordinate.X)));
                solverY.Assert(contextY.MkEq(VarY(variable), contextY.MkInt(coordinate.Y)));
            }
            else if (direction.Contains("from"))
            {
                var reference = parts[4];
                var target = parts[0];
                var offset = FromOffset(parts[2]);
                solverX.Assert(contextX.MkEq(VarX(target), contextX.MkAdd(VarX(reference), contextX.MkInt(offset.X))));
                solverY.Assert(contextY.MkEq(VarY(target), contextY.MkAdd(VarY(reference), contextY.MkInt(offset.Y))));
            }
            else if (direction.Contains("between"))
            {
                // A is between B and C ->
                // A = (B + C) / 2 ->
                // A * 2 = B + C
                var target = parts[0];
                var refOne = parts[3];
                var refTwo = parts[5];
                solverX.Assert(contextX.MkEq(contextX.MkMul(contextX.MkInt(2), VarX(target)),
                    contextX.MkAdd(VarX(refOne), VarX(refTwo))));
                solverY.Assert(contextY.MkEq(contextY.MkMul(contextY.MkInt(2), VarY(target)),
                    contextY.MkAdd(VarY(refOne), VarY(refTwo))));
            }
            else
            {
                throw new NotSupportedException();
            }
        }

        if (solverX.Check() == Status.SATISFIABLE &&
            solverY.Check() == Status.SATISFIABLE)
        {
            var resultX = (RatNum)solverX.Model.Evaluate(VarX(goal), true);
            var resultY = (RatNum)solverY.Model.Evaluate(VarY(goal), true);
            return $"{resultX.Double},{resultY.Double}";
        }

        throw new SolutionNotFoundException();
    }

    private static Coord FromOffset(string direction)
    {
        var offsets = NumberRegex.Matches(direction).Select(m => int.Parse(m.Value)).ToArray();
        return (offsets[0], offsets[1]);
    }

    [GeneratedRegex(@"((\+|\-|)\d+)")]
    private static partial Regex NumberRegex { get; }
}
