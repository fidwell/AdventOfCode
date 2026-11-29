from tests.solution_verifier import SolutionVerifier

class TestSolver202204(SolutionVerifier):
    def test_solver04_part1_example(self):
        self.solve(2022, 4, 1, True)

    def test_solver04_part1(self):
        self.solve(2022, 4, 1, False)

    def test_solver04_part2_example(self):
        self.solve(2022, 4, 2, True)

    def test_solver04_part2(self):
        self.solve(2022, 4, 2, False)
