from tests.solution_verifier import SolutionVerifier

class TestSolver202206(SolutionVerifier):
    def test_solver06_part1_example(self):
        self.solve(2022, 6, 1, True)

    def test_solver06_part1(self):
        self.solve(2022, 6, 1, False)

    def test_solver06_part2_example(self):
        self.solve(2022, 6, 2, True)

    def test_solver06_part2(self):
        self.solve(2022, 6, 2, False)
