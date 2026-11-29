from tests.solution_verifier import SolutionVerifier

class TestSolver202209(SolutionVerifier):
    def test_solver09_part1_example(self):
        self.solve(2022, 9, 1, True)

    def test_solver09_part1(self):
        self.solve(2022, 9, 1, False)

    def test_solver09_part2_example(self):
        self.solve(2022, 9, 2, True)

    def test_solver09_part2(self):
        self.solve(2022, 9, 2, False)
