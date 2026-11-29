from tests.solution_verifier import SolutionVerifier

class TestSolver202202(SolutionVerifier):
    def test_solver02_part1_example(self):
        self.solve(2022, 2, 1, True)

    def test_solver02_part1(self):
        self.solve(2022, 2, 1, False)

    def test_solver02_part2_example(self):
        self.solve(2022, 2, 2, True)

    def test_solver02_part2(self):
        self.solve(2022, 2, 2, False)
