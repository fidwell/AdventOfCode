using System.Text.RegularExpressions;
using AdventOfCode.Core.StringUtilities;

namespace AdventOfCode.Solvers._2026;

public partial class Puzzle11Solver : PuzzleSolver
{
    public override object SolvePartOne(string input)
        => input.SplitByNewline()
        .Select(l => new Instruction(l))
        .Aggregate(2026L, (acc, i) => i.Execute(acc));

    public override object SolvePartTwo(string input)
    {
        var instructions = input.SplitByNewline().Select(l => new Instruction(l));

        const int target = 2026;
        var startingRange = (target, target);
        var ranges = new HashSet<(long, long)>
        {
            startingRange
        };

        foreach (var instruction in instructions.Reverse())
        {
            var newRanges = new HashSet<(long, long)>();
            foreach (var range in ranges)
            {
                var instructionRanges = instruction.Reverse(range);
                foreach (var i in instructionRanges)
                {
                    newRanges.Add(i);
                }
            }

            ranges = [.. MergeNeighboringRanges(newRanges)];
        }

        return ranges.Sum(r => r.Item2 - r.Item1 + 1);
    }

    [GeneratedRegex(@"acc = (-?\d+|acc) (\+|-) (-?\d+|acc)")]
    private static partial Regex OperationRegex { get; }

    [GeneratedRegex(@"if acc (<|>) (-?\d+)")]
    private static partial Regex ComparisonRegex { get; }

    private sealed class Instruction
    {
        public Instruction(string definition)
        {
            Definition = definition;

            var operationMatches = OperationRegex.Match(definition);
            var operand1 = operationMatches.Groups[1].Value;
            var operation = operationMatches.Groups[2].Value;
            var operand2 = operationMatches.Groups[3].Value;

            Operand = operand1 == "acc" ? long.Parse(operand2) : long.Parse(operand1);
            Operand = operation == "-" && operand1 == "acc"
                ? -Operand
                : Operand;
            NegateAccumulator = operation == "-" && operand2 == "acc";

            var conditionMatches = ComparisonRegex.Match(definition);
            if (conditionMatches.Success)
            {
                HasCondition = true;
                // Only < and > appear in example and input
                var comparator = conditionMatches.Groups[1].Value;
                ConditionIsLessThan = comparator == "<";
                Comparand = long.Parse(conditionMatches.Groups[2].Value);
            }
        }

        public readonly string Definition;

        public readonly long Operand;
        public readonly bool NegateAccumulator;

        public readonly bool HasCondition;
        public readonly bool ConditionIsLessThan;
        public readonly long Comparand;

        public long Execute(long accumulator) => ConditionFulfilled(accumulator)
            ? accumulator * (NegateAccumulator ? -1 : 1) + Operand
            : accumulator;

        private bool ConditionFulfilled(long value) =>
            !HasCondition ||
            (ConditionIsLessThan && value < Comparand) ||
            (!ConditionIsLessThan && value > Comparand);

        public IEnumerable<(long, long)> Reverse((long, long) range)
        {
            if (HasCondition)
            {
                var valuesThatFailCondition = ConditionIsLessThan
                    ? (Comparand, long.MaxValue)
                    : (long.MinValue, Comparand);
                var intersection = Intersection(range, valuesThatFailCondition);
                if (IsValidRange(intersection))
                    yield return intersection;
            }

            var mappedRange = (
                NegateAccumulator ? Operand - range.Item1 : range.Item1 - Operand,
                NegateAccumulator ? Operand - range.Item2 : range.Item2 - Operand);
            if (NegateAccumulator)
            {
                mappedRange = (mappedRange.Item2, mappedRange.Item1);
            }

            if (HasCondition)
            {
                var valuesThatPassCondition = ConditionIsLessThan
                    ? (long.MinValue, Comparand - 1)
                    : (Comparand + 1, long.MaxValue);
                var intersection = Intersection(mappedRange, valuesThatPassCondition);
                if (IsValidRange(intersection))
                    yield return intersection;
            }
            else
            {
                yield return mappedRange;
            }
        }
    }

    private static List<(long, long)> MergeNeighboringRanges(IEnumerable<(long, long)> input)
    {
        var sorted = input.OrderBy(r => r.Item1).ToList();

        for (var i = 0; i < sorted.Count - 1;)
        {
            if (sorted[i].Item2 + 1 == sorted[i + 1].Item1)
            {
                sorted[i] = (sorted[i].Item1, sorted[i + 1].Item2);
                sorted.RemoveAt(i + 1);
            }
            else
            {
                i++;
            }
        }

        return sorted;
    }

    private static (long, long) Intersection((long, long) left, (long, long) right)
    {
        var intersectionStart = Math.Max(left.Item1, right.Item1);
        var intersectionEnd = Math.Min(left.Item2, right.Item2);
        return (intersectionStart, intersectionEnd);
    }

    private static bool IsValidRange((long, long) range) => range.Item1 <= range.Item2;
}
