using AdventOfCode.Solvers;

namespace AdventOfCode.Tests.SolutionVerifiers;

[TestClass]
public class SolutionVerifier2026() : SolutionVerifier(2026)
{
    [TestMethod]
    [DataRow(1, 1, true, DisplayName = "2026.01.1-example")]
    [DataRow(1, 1, false, DisplayName = "2026.01.1-problem")]
    [DataRow(1, 2, true, DisplayName = "2026.01.2-example")]
    [DataRow(1, 2, false, DisplayName = "2026.01.2-problem")]
    [DataRow(2, 1, true, DisplayName = "2026.02.1-example")]
    [DataRow(2, 1, false, DisplayName = "2026.02.1-problem")]
    [DataRow(2, 2, true, DisplayName = "2026.02.2-example")]
    [DataRow(2, 2, false, DisplayName = "2026.02.2-problem")]
    [DataRow(3, 1, true, DisplayName = "2026.03.1-example")]
    [DataRow(3, 1, false, DisplayName = "2026.03.1-problem")]
    [DataRow(3, 2, true, DisplayName = "2026.03.2-example")]
    [DataRow(3, 2, false, DisplayName = "2026.03.2-problem")]
    [DataRow(4, 1, true, DisplayName = "2026.04.1-example")]
    [DataRow(4, 1, false, DisplayName = "2026.04.1-problem")]
    [DataRow(4, 2, true, DisplayName = "2026.04.2-example")]
    [DataRow(4, 2, false, DisplayName = "2026.04.2-problem")]
    [DataRow(5, 1, true, DisplayName = "2026.05.1-example")]
    [DataRow(5, 1, false, DisplayName = "2026.05.1-problem")]
    [DataRow(5, 2, true, DisplayName = "2026.05.2-example")]
    [DataRow(5, 2, false, DisplayName = "2026.05.2-problem")]
    [DataRow(6, 1, true, DisplayName = "2026.06.1-example")]
    [DataRow(6, 1, false, DisplayName = "2026.06.1-problem")]
    [DataRow(6, 2, true, DisplayName = "2026.06.2-example")]
    [DataRow(6, 2, false, DisplayName = "2026.06.2-problem")]
    [DataRow(7, 1, true, DisplayName = "2026.07.1-example")]
    [DataRow(7, 1, false, DisplayName = "2026.07.1-problem")]
    [DataRow(7, 2, false, DisplayName = "2026.07.2-problem")]
    [DataRow(8, 1, true, DisplayName = "2026.08.1-example")]
    [DataRow(8, 1, false, DisplayName = "2026.08.1-problem")]
    [DataRow(8, 2, true, DisplayName = "2026.08.2-example")]
    [DataRow(8, 2, false, DisplayName = "2026.08.2-problem")]
    [DataRow(9, 1, true, DisplayName = "2026.09.1-example")]
    [DataRow(9, 1, false, DisplayName = "2026.09.1-problem")]
    [DataRow(9, 2, true, DisplayName = "2026.09.2-example")]
    [DataRow(9, 2, false, DisplayName = "2026.09.2-problem")]
    [DataRow(10, 1, true, DisplayName = "2026.10.1-example")]
    [DataRow(10, 1, false, DisplayName = "2026.10.1-problem")]
    [DataRow(10, 2, true, DisplayName = "2026.10.2-example")]
    [DataRow(10, 2, false, DisplayName = "2026.10.2-problem")]
    [DataRow(11, 1, true, DisplayName = "2026.11.1-example")]
    [DataRow(11, 1, false, DisplayName = "2026.11.1-problem")]
    [DataRow(11, 2, true, DisplayName = "2026.11.2-example")]
    [DataRow(11, 2, false, DisplayName = "2026.11.2-problem")]
    public void Solve_2026(int day, int part, bool useExample)
    {
        var solver = PuzzleSolverFactory.Create(Year, day);
        if (solver is null)
        {
            Assert.Fail("Couldn't create solver.");
        }

        Solve(solver, day, part, useExample);
    }
}
