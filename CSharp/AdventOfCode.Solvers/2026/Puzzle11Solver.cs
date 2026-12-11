using System.Text.RegularExpressions;
using AdventOfCode.Core.StringUtilities;

namespace AdventOfCode.Solvers._2026;

public partial class Puzzle11Solver : PuzzleSolver
{
    public override object SolvePartOne(string input)
        => input.SplitByNewline()
        .Select(Instruction)
        .Aggregate(2026L, (acc, i) => i(acc));

    public override object SolvePartTwo(string input) => throw new NotImplementedException();

    private Func<long, long> Instruction(string input)
    {
        var operationMatches = OperationRegex.Match(input);
        var operand1 = operationMatches.Groups[1].Value;
        var operation = operationMatches.Groups[2].Value;
        var operand2 = operationMatches.Groups[3].Value;

        var operandValue = operand1 == "acc" ? long.Parse(operand2) : long.Parse(operand1);
        operandValue = operation == "-" && operand1 == "acc"
            ? -operandValue
            : operandValue;

        var invertAcc = operation == "-" && operand2 == "acc";

        long returnValue(long acc) => acc * (invertAcc ? -1 : 1) + operandValue;

        var conditionMatches = ComparisonRegex.Match(input);
        if (conditionMatches.Success)
        {
            var comparator = conditionMatches.Groups[1].Value;
            var comparand = long.Parse(conditionMatches.Groups[2].Value);
            return acc => comparator == ">" && acc > comparand
                ? returnValue(acc)
                : comparator == "<" && acc < comparand
                    ? returnValue(acc)
                    : acc;
        }
        return returnValue;
    }

    [GeneratedRegex(@"acc = (-?\d+|acc) (\+|-) (-?\d+|acc)")]
    private static partial Regex OperationRegex { get; }

    [GeneratedRegex(@"if acc (<|>) (-?\d+)")]
    private static partial Regex ComparisonRegex { get; }
}
