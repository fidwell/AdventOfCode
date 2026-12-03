using AdventOfCode.Solvers;

namespace AdventOfCode.Tests.SolutionVerifiers;

[TestClass]
public class SolutionVerifier2015() : SolutionVerifier(2015)
{
    [TestMethod]
    [DataRow(1, 1, false, DisplayName = "2015.01.1-problem")]
    [DataRow(1, 2, false, DisplayName = "2015.01.2-problem")]
    [DataRow(2, 1, false, DisplayName = "2015.02.1-problem")]
    [DataRow(2, 2, false, DisplayName = "2015.02.2-problem")]
    [DataRow(3, 1, false, DisplayName = "2015.03.1-problem")]
    [DataRow(3, 2, false, DisplayName = "2015.03.2-problem")]
    [DataRow(4, 1, false, DisplayName = "2015.04.1-problem")]
    [DataRow(4, 2, false, DisplayName = "2015.04.2-problem")]
    [DataRow(5, 1, false, DisplayName = "2015.05.1-problem")]
    [DataRow(5, 2, true, DisplayName = "2015.05.2-example")]
    [DataRow(5, 2, false, DisplayName = "2015.05.2-problem")]
    [DataRow(6, 1, false, DisplayName = "2015.06.1-problem")]
    [DataRow(6, 2, false, DisplayName = "2015.06.2-problem")]
    [DataRow(7, 1, false, DisplayName = "2015.07.1-problem")]
    [DataRow(7, 2, false, DisplayName = "2015.07.2-problem")]
    [DataRow(8, 1, true, DisplayName = "2015.08.1-example")]
    [DataRow(8, 1, false, DisplayName = "2015.08.1-problem")]
    [DataRow(8, 2, true, DisplayName = "2015.08.2-example")]
    [DataRow(8, 2, false, DisplayName = "2015.08.2-problem")]
    [DataRow(9, 1, true, DisplayName = "2015.09.1-example")]
    [DataRow(9, 1, false, DisplayName = "2015.09.1-problem")]
    [DataRow(9, 2, true, DisplayName = "2015.09.2-example")]
    [DataRow(9, 2, false, DisplayName = "2015.09.2-problem")]
    [DataRow(10, 1, false, DisplayName = "2015.10.1-problem")]
    [DataRow(10, 2, false, DisplayName = "2015.10.2-problem")]
    [DataRow(11, 1, false, DisplayName = "2015.11.1-problem")]
    [DataRow(11, 2, false, DisplayName = "2015.11.2-problem")]
    [DataRow(12, 1, false, DisplayName = "2015.12.1-problem")]
    [DataRow(12, 2, false, DisplayName = "2015.12.2-problem")]
    [DataRow(13, 1, true, DisplayName = "2015.13.1-example")]
    [DataRow(13, 1, false, DisplayName = "2015.13.1-problem")]
    [DataRow(13, 2, false, DisplayName = "2015.13.2-problem")]
    [DataRow(14, 1, false, DisplayName = "2015.14.1-problem")]
    [DataRow(14, 2, false, DisplayName = "2015.14.2-problem")]
    [DataRow(15, 1, true, DisplayName = "2015.15.1-example")]
    [DataRow(15, 1, false, DisplayName = "2015.15.1-problem")]
    [DataRow(15, 2, true, DisplayName = "2015.15.2-example")]
    [DataRow(15, 2, false, DisplayName = "2015.15.2-problem")]
    [DataRow(16, 1, false, DisplayName = "2015.16.1-problem")]
    [DataRow(16, 2, false, DisplayName = "2015.16.2-problem")]
    [DataRow(17, 1, true, DisplayName = "2015.17.1-example")]
    [DataRow(17, 1, false, DisplayName = "2015.17.1-problem")]
    [DataRow(17, 2, true, DisplayName = "2015.17.2-example")]
    [DataRow(17, 2, false, DisplayName = "2015.17.2-problem")]
    [DataRow(18, 1, true, DisplayName = "2015.18.1-example")]
    [DataRow(18, 1, false, DisplayName = "2015.18.1-problem")]
    [DataRow(18, 2, true, DisplayName = "2015.18.2-example")]
    [DataRow(18, 2, false, DisplayName = "2015.18.2-problem")]
    [DataRow(19, 1, true, DisplayName = "2015.19.1-example")]
    [DataRow(19, 1, false, DisplayName = "2015.19.1-problem")]
    [DataRow(19, 2, true, DisplayName = "2015.19.2-example")]
    [DataRow(19, 2, false, DisplayName = "2015.19.2-problem")]
    [DataRow(20, 1, false, DisplayName = "2015.20.1-problem")]
    [DataRow(20, 2, false, DisplayName = "2015.20.2-problem")]
    [DataRow(21, 1, false, DisplayName = "2015.21.1-problem")]
    [DataRow(21, 2, false, DisplayName = "2015.21.2-problem")]
    [DataRow(22, 1, true, DisplayName = "2015.22.1-example")]
    [DataRow(22, 1, false, DisplayName = "2015.22.1-problem")]
    [DataRow(22, 2, false, DisplayName = "2015.22.2-problem")]
    [DataRow(23, 1, false, DisplayName = "2015.23.1-problem")]
    [DataRow(23, 2, false, DisplayName = "2015.23.2-problem")]
    [DataRow(24, 1, true, DisplayName = "2015.24.1-example")]
    [DataRow(24, 1, false, DisplayName = "2015.24.1-problem")]
    [DataRow(24, 2, true, DisplayName = "2015.24.2-example")]
    [DataRow(24, 2, false, DisplayName = "2015.24.2-problem")]
    [DataRow(25, 1, false, DisplayName = "2015.25.1-problem")]
    public void Solve_2015(int day, int part, bool useExample)
    {
        var solver = PuzzleSolverFactory.Create(Year, day);
        if (solver is null)
        {
            Assert.Fail("Couldn't create solver.");
        }

        Solve(solver, day, part, useExample);
    }
}
