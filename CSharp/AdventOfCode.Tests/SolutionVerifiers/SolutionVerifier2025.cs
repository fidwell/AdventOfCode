using AdventOfCode.Solvers;

namespace AdventOfCode.Tests.SolutionVerifiers;

[TestClass]
public class SolutionVerifier2025() : SolutionVerifier(2025)
{
    [TestMethod]
    [DataRow(1, 1, true, DisplayName = "2025.01.1-example")]
    [DataRow(1, 1, false, DisplayName = "2025.01.1-problem")]
    [DataRow(1, 2, true, DisplayName = "2025.01.2-example")]
    [DataRow(1, 2, false, DisplayName = "2025.01.2-problem")]
    [DataRow(2, 1, true, DisplayName = "2025.02.1-example")]
    [DataRow(2, 1, false, DisplayName = "2025.02.1-problem")]
    [DataRow(2, 2, true, DisplayName = "2025.02.2-example")]
    [DataRow(2, 2, false, DisplayName = "2025.02.2-problem")]
    [DataRow(3, 1, true, DisplayName = "2025.03.1-example")]
    [DataRow(3, 1, false, DisplayName = "2025.03.1-problem")]
    [DataRow(3, 2, true, DisplayName = "2025.03.2-example")]
    [DataRow(3, 2, false, DisplayName = "2025.03.2-problem")]
    [DataRow(4, 1, true, DisplayName = "2025.04.1-example")]
    [DataRow(4, 1, false, DisplayName = "2025.04.1-problem")]
    [DataRow(4, 2, true, DisplayName = "2025.04.2-example")]
    [DataRow(4, 2, false, DisplayName = "2025.04.2-problem")]
    [DataRow(5, 1, true, DisplayName = "2025.05.1-example")]
    [DataRow(5, 1, false, DisplayName = "2025.05.1-problem")]
    [DataRow(5, 2, true, DisplayName = "2025.05.2-example")]
    [DataRow(5, 2, false, DisplayName = "2025.05.2-problem")]
    [DataRow(6, 1, true, DisplayName = "2025.06.1-example")]
    [DataRow(6, 1, false, DisplayName = "2025.06.1-problem")]
    [DataRow(6, 2, true, DisplayName = "2025.06.2-example")]
    [DataRow(6, 2, false, DisplayName = "2025.06.2-problem")]
    [DataRow(7, 1, true, DisplayName = "2025.07.1-example")]
    [DataRow(7, 1, false, DisplayName = "2025.07.1-problem")]
    [DataRow(7, 2, true, DisplayName = "2025.07.2-example")]
    [DataRow(7, 2, false, DisplayName = "2025.07.2-problem")]
    [DataRow(8, 1, true, DisplayName = "2025.08.1-example")]
    [DataRow(8, 1, false, DisplayName = "2025.08.1-problem")]
    [DataRow(8, 2, true, DisplayName = "2025.08.2-example")]
    [DataRow(8, 2, false, DisplayName = "2025.08.2-problem")]
    [DataRow(9, 1, true, DisplayName = "2025.09.1-example")]
    [DataRow(9, 1, false, DisplayName = "2025.09.1-problem")]
    [DataRow(9, 2, true, DisplayName = "2025.09.2-example")]
    [DataRow(9, 2, false, DisplayName = "2025.09.2-problem")]
    [DataRow(10, 1, true, DisplayName = "2025.10.1-example")]
    [DataRow(10, 1, false, DisplayName = "2025.10.1-problem")]
    [DataRow(10, 2, true, DisplayName = "2025.10.2-example")]
    [DataRow(10, 2, false, DisplayName = "2025.10.2-problem")]
    [DataRow(11, 1, true, DisplayName = "2025.11.1-example")]
    [DataRow(11, 1, false, DisplayName = "2025.11.1-problem")]
    [DataRow(11, 2, true, DisplayName = "2025.11.2-example")]
    [DataRow(11, 2, false, DisplayName = "2025.11.2-problem")]
    [DataRow(12, 1, true, DisplayName = "2025.12.1-example")]
    [DataRow(12, 1, false, DisplayName = "2025.12.1-problem")]
    public void Solve_2025(int day, int part, bool useExample)
    {
        var solver = PuzzleSolverFactory.Create(Year, day);
        if (solver is null)
        {
            Assert.Fail("Couldn't create solver.");
        }

        Solve(solver, day, part, useExample);
    }
}
