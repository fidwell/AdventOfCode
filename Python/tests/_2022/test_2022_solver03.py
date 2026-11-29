from tests.solution_verifier import SolutionVerifier

class TestSolver202203(SolutionVerifier):
    def test_solver03_part1_example(self):
        self.solve(2022, 3, 1, True)

    def test_solver03_part1(self):
        self.solve(2022, 3, 1, False)

    def test_solver03_part2_example(self):
        self.solve(2022, 3, 2, True)

    def test_solver03_part2(self):
        self.solve(2022, 3, 2, False)
