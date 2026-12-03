using AdventOfCode.Solvers;

namespace AdventOfCode.Tests.SolutionVerifiers;

[TestClass]
public class SolutionVerifier2016() : SolutionVerifier(2016)
{
    [TestMethod]
    [DataRow(1, 1, false, DisplayName = "2016.01.1-problem")]
    [DataRow(1, 2, false, DisplayName = "2016.01.2-problem")]
    [DataRow(2, 1, true, DisplayName = "2016.02.1-example")]
    [DataRow(2, 1, false, DisplayName = "2016.02.1-problem")]
    [DataRow(2, 2, true, DisplayName = "2016.02.2-example")]
    [DataRow(2, 2, false, DisplayName = "2016.02.2-problem")]
    [DataRow(3, 1, false, DisplayName = "2016.03.1-problem")]
    [DataRow(3, 2, false, DisplayName = "2016.03.2-problem")]
    [DataRow(4, 1, true, DisplayName = "2016.04.1-example")]
    [DataRow(4, 1, false, DisplayName = "2016.04.1-problem")]
    [DataRow(4, 2, false, DisplayName = "2016.04.2-problem")]
    [DataRow(5, 1, true, DisplayName = "2016.05.1-example")]
    [DataRow(5, 1, false, DisplayName = "2016.05.1-problem")]
    [DataRow(5, 2, true, DisplayName = "2016.05.2-example")]
    [DataRow(5, 2, false, DisplayName = "2016.05.2-problem")]
    [DataRow(6, 1, true, DisplayName = "2016.06.1-example")]
    [DataRow(6, 1, false, DisplayName = "2016.06.1-problem")]
    [DataRow(6, 2, true, DisplayName = "2016.06.2-example")]
    [DataRow(6, 2, false, DisplayName = "2016.06.2-problem")]
    [DataRow(7, 1, true, DisplayName = "2016.07.1-example")]
    [DataRow(7, 1, false, DisplayName = "2016.07.1-problem")]
    [DataRow(7, 2, true, DisplayName = "2016.07.2-example")]
    [DataRow(7, 2, false, DisplayName = "2016.07.2-problem")]
    [DataRow(8, 1, true, DisplayName = "2016.08.1-example")]
    [DataRow(8, 1, false, DisplayName = "2016.08.1-problem")]
    [DataRow(8, 2, false, DisplayName = "2016.08.2-problem")]
    [DataRow(9, 1, true, DisplayName = "2016.09.1-example")]
    [DataRow(9, 1, false, DisplayName = "2016.09.1-problem")]
    [DataRow(9, 2, true, DisplayName = "2016.09.2-example")]
    [DataRow(9, 2, false, DisplayName = "2016.09.2-problem")]
    [DataRow(10, 1, true, DisplayName = "2016.10.1-example")]
    [DataRow(10, 1, false, DisplayName = "2016.10.1-problem")]
    [DataRow(10, 2, true, DisplayName = "2016.10.2-example")]
    [DataRow(10, 2, false, DisplayName = "2016.10.2-problem")]
    [DataRow(11, 1, true, DisplayName = "2016.11.1-example")]
    [DataRow(11, 1, false, DisplayName = "2016.11.1-problem")]
    [DataRow(11, 2, false, DisplayName = "2016.11.2-problem")]
    [DataRow(12, 1, true, DisplayName = "2016.12.1-example")]
    [DataRow(12, 1, false, DisplayName = "2016.12.1-problem")]
    [DataRow(12, 2, false, DisplayName = "2016.12.2-problem")]
    [DataRow(13, 1, true, DisplayName = "2016.13.1-example")]
    [DataRow(13, 1, false, DisplayName = "2016.13.1-problem")]
    [DataRow(13, 2, false, DisplayName = "2016.13.2-problem")]
    [DataRow(14, 1, true, DisplayName = "2016.14.1-example")]
    [DataRow(14, 1, false, DisplayName = "2016.14.1-problem")]
    [DataRow(14, 2, true, DisplayName = "2016.14.2-example")]
    [DataRow(14, 2, false, DisplayName = "2016.14.2-problem")]
    [DataRow(15, 1, true, DisplayName = "2016.15.1-example")]
    [DataRow(15, 1, false, DisplayName = "2016.15.1-problem")]
    [DataRow(15, 2, false, DisplayName = "2016.15.2-problem")]
    [DataRow(16, 1, true, DisplayName = "2016.16.1-example")]
    [DataRow(16, 1, false, DisplayName = "2016.16.1-problem")]
    [DataRow(16, 2, false, DisplayName = "2016.16.2-problem")]
    [DataRow(17, 1, true, DisplayName = "2016.17.1-example")]
    [DataRow(17, 1, false, DisplayName = "2016.17.1-problem")]
    [DataRow(17, 2, true, DisplayName = "2016.17.2-example")]
    [DataRow(17, 2, false, DisplayName = "2016.17.2-problem")]
    public void Solve_2016(int day, int part, bool useExample)
    {
        var solver = PuzzleSolverFactory.Create(Year, day);
        if (solver is null)
        {
            Assert.Fail("Couldn't create solver.");
        }

        Solve(solver, day, part, useExample);
    }
}
