from tests.solution_verifier import SolutionVerifier

class TestSolver202205(SolutionVerifier):
    def test_solver05_part1_example(self):
        self.solve(2022, 5, 1, True)

    def test_solver05_part1(self):
        self.solve(2022, 5, 1, False)

    def test_solver05_part2_example(self):
        self.solve(2022, 5, 2, True)

    def test_solver05_part2(self):
        self.solve(2022, 5, 2, False)
