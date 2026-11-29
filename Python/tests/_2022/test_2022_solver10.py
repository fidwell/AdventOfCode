from tests.solution_verifier import SolutionVerifier

class TestSolver202210(SolutionVerifier):
    def test_solver10_part1_example(self):
        self.solve(2022, 10, 1, True)

    def test_solver10_part1(self):
        self.solve(2022, 10, 1, False)

    def test_solver10_part2_example(self):
        self.solve(2022, 10, 2, True)

    def test_solver10_part2(self):
        self.solve(2022, 10, 2, False)
