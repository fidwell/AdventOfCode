from tests.solution_verifier import SolutionVerifier

class TestSolver202207(SolutionVerifier):
    def test_solver07_part1_example(self):
        self.solve(2022, 7, 1, True)

    def test_solver07_part1(self):
        self.solve(2022, 7, 1, False)

    def test_solver07_part2_example(self):
        self.solve(2022, 7, 2, True)

    def test_solver07_part2(self):
        self.solve(2022, 7, 2, False)
