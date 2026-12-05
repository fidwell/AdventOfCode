using System.Text.RegularExpressions;

namespace AdventOfCode.Solvers._2026;

public partial class Puzzle05Solver : PuzzleSolver
{
    public override object SolvePartOne(string input) =>
        ReachedWithNPresses("0", GetButtonActions(input), 3)
            .Select(d => d == "0" ? 0 : int.Parse(d))
            .Distinct().Sum();

    public override object SolvePartTwo(string input)
    {
        var possibleInputs = new Queue<string>();
        possibleInputs.Enqueue("0");

        var allOutputs = new HashSet<string>();

        var buttonActions = GetButtonActions(input);
        while (possibleInputs.Count != 0)
        {
            var nextInput = possibleInputs.Dequeue();
            foreach (var button in buttonActions)
            {
                var result = button(nextInput);
                if (result.Length <= 4 &&
                    !allOutputs.Contains(result))
                {
                    possibleInputs.Enqueue(result);
                    allOutputs.Add(result);
                }
            }
        }

        return allOutputs.Sum(int.Parse);
    }

    private static IEnumerable<Func<string, string>> GetButtonActions(string input) =>
        ButtonRegex.Matches(input).Select(bt =>
        {
            var innerText = bt.Groups[1].Value;
            return Microwave.ParseAction(innerText);
        });

    private static IEnumerable<string> ReachedWithNPresses(string display, IEnumerable<Func<string, string>> buttons, int presses)
    {
        if (presses == 0)
        {
            yield return display;
            yield break;
        }

        foreach (var button in buttons)
        {
            var result = button(display);
            if (result != display)
            {
                var results = ReachedWithNPresses(result, buttons, presses - 1);
                foreach (var result2 in results)
                {
                    yield return result2;
                }
            }
        }
    }

    private static class Microwave
    {
        private static int DisplayAsInt(string d) => d == "" ? 0 : int.Parse(d);

        public static Func<string, string> ParseAction(string innerText)
        {
            if (innerText == "oct")
            {
                return d => Convert.ToString(DisplayAsInt(d), 8);
            }

            if (innerText == "bksp")
            {
                return d => d.Length > 1 ? d[..^1] : "0";
            }

            if (innerText.Contains("->"))
            {
                return d => d.Replace(innerText[0], innerText[3]);
            }

            if (innerText[0] == '/')
            {
                // Divisors are always 1 digit long
                var divisor = int.Parse(innerText[1].ToString());
                return d => (DisplayAsInt(d) / divisor).ToString();
            }

            if (innerText[0] == '*')
            {
                // Multipliers are always 1 digit long
                var multiplier = int.Parse(innerText[1].ToString());
                return d => (DisplayAsInt(d) * multiplier).ToString();
            }

            // Appenders are always 1 digit long
            return d => d == "0" ? $"{innerText[0]}" : $"{d}{innerText[0]}";
        }
    }

    [GeneratedRegex(@"\[([^\]]+)\]")]
    private static partial Regex ButtonRegex { get; }
}
