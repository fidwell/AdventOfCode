from tests.solution_verifier import SolutionVerifier

class TestSolver202208(SolutionVerifier):
    def test_solver08_part1_example(self):
        self.solve(2022, 8, 1, True)

    def test_solver08_part1(self):
        self.solve(2022, 8, 1, False)

    def test_solver08_part2_example(self):
        self.solve(2022, 8, 2, True)

    def test_solver08_part2(self):
        self.solve(2022, 8, 2, False)
