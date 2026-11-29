from tests.solution_verifier import SolutionVerifier

class TestSolver202211(SolutionVerifier):
    def test_solver11_part1_example(self):
        self.solve(2022, 11, 1, True)

    def test_solver11_part1(self):
        self.solve(2022, 11, 1, False)

    def test_solver11_part2_example(self):
        self.solve(2022, 11, 2, True)

    def test_solver11_part2(self):
        self.solve(2022, 11, 2, False)
