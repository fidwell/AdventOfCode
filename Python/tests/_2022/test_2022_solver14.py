from tests.solution_verifier import SolutionVerifier

class TestSolver202214(SolutionVerifier):
    def test_solver14_part1_example(self):
        self.solve(2022, 14, 1, True)

    def test_solver14_part1(self):
        self.solve(2022, 14, 1, False)

    def test_solver14_part2_example(self):
        self.solve(2022, 14, 2, True)

    def test_solver14_part2(self):
        self.solve(2022, 14, 2, False)
