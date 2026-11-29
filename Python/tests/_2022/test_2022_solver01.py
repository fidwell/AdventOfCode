from tests.solution_verifier import SolutionVerifier

class TestSolver202201(SolutionVerifier):
    def test_solver01_part1_example(self):
        self.solve(2022, 1, 1, True)

    def test_solver01_part1(self):
        self.solve(2022, 1, 1, False)

    def test_solver01_part2_example(self):
        self.solve(2022, 1, 2, True)

    def test_solver01_part2(self):
        self.solve(2022, 1, 2, False)
