from tests.solution_verifier import SolutionVerifier

class TestSolver202212(SolutionVerifier):
    def test_solver12_part1_example(self):
        self.solve(2022, 12, 1, True)

    def test_solver12_part1(self):
        self.solve(2022, 12, 1, False)

    def test_solver12_part2_example(self):
        self.solve(2022, 12, 2, True)

    def test_solver12_part2(self):
        self.solve(2022, 12, 2, False)
