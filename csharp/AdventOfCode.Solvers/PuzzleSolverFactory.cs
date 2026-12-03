namespace AdventOfCode.Solvers;

public static class PuzzleSolverFactory
{
    public static PuzzleSolver? Create(int? year, int? day, bool shouldPrint = false)
    {
        var type = typeof(PuzzleSolver).Assembly.GetType($"AdventOfCode.Solvers._{year}.Puzzle{day:00}Solver");

        if (type is null)
        {
            return null;
        }

        if (Activator.CreateInstance(type) is not PuzzleSolver solver)
        {
            return null;
        }

        solver.ShouldPrint = shouldPrint;
        return solver;
    }
}
