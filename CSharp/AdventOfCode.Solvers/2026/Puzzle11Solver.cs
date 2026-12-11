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
        // just run the rules in reverse, of course
        var instructions = input.SplitByNewline().Select(l => new Instruction(l));
        instructions = instructions.Reverse();
        var instructionsParsed = 0;

        var currentValues = new HashSet<long>() { 2026 };
        foreach (var instruction in instructions)
        {
            instructionsParsed++;
            Console.WriteLine($"Calculating instruction {instructionsParsed}; {currentValues.Count} possible values");
            var newValues = new HashSet<long>();
            foreach (var value in currentValues)
            {
                var inputs = instruction.Reverse(value);
                foreach (var i in inputs)
                {
                    newValues.Add(i);
                }
            }
            currentValues = newValues;
        }

        return currentValues.Count;
    }

    [GeneratedRegex(@"acc = (-?\d+|acc) (\+|-) (-?\d+|acc)")]
    private static partial Regex OperationRegex { get; }

    [GeneratedRegex(@"if acc (<|>) (-?\d+)")]
    private static partial Regex ComparisonRegex { get; }

    private sealed class Instruction
    {
        public Instruction(string definition)
        {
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

        public readonly long Operand;
        public readonly bool NegateAccumulator;

        public readonly bool HasCondition;
        public readonly bool ConditionIsLessThan;
        public readonly long Comparand;

        public long Execute(long accumulator)
        {
            if (HasCondition)
            {
                if (ConditionIsLessThan && accumulator >= Comparand)
                    return accumulator;
                if (!ConditionIsLessThan && accumulator <= Comparand)
                    return accumulator;
            }

            return accumulator * (NegateAccumulator ? -1 : 1) + Operand;
        }

        // Returns the zero, one, or two inputs that would give this answer.
        public IEnumerable<long> Reverse(long target)
        {
            if (HasCondition)
            {
                // Case: acc = Operand - acc if acc > Comparand
                if (NegateAccumulator && !ConditionIsLessThan)
                {
                    // Condition fulfilled
                    if (Operand - target > Comparand)
                        yield return Operand - target;

                    // Condition not fulfilled
                    if (target <= Comparand)
                        yield return target;
                }

                // Case: acc = Operand - acc if acc < Comparand
                else if (NegateAccumulator && ConditionIsLessThan)
                {
                    // Condition fulfilled
                    if (Operand - target < Comparand)
                        yield return Operand - target;

                    // Condition not fulfilled
                    if (target >= Comparand)
                        yield return target;
                }

                // Case: acc = Operand + acc if acc > Comparand
                else if (!NegateAccumulator && !ConditionIsLessThan)
                {
                    // Condition fulfilled
                    if (target - Operand > Comparand)
                        yield return target - Operand;

                    // Condition not fulfilled
                    if (target <= Comparand)
                        yield return target;
                }

                // Case: acc = Operand + acc if acc < Comparand
                else if (!NegateAccumulator && ConditionIsLessThan)
                {
                    // Condition fulfilled
                    if (target - Operand < Comparand)
                        yield return target - Operand;

                    // Condition not fulfilled
                    if (target >= Comparand)
                        yield return target;
                }
            }
            else
            {
                yield return (target - Operand) * (NegateAccumulator ? -1 : 1);
            }
        }
    }
}
