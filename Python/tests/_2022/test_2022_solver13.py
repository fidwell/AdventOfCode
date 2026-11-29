from tests.solution_verifier import SolutionVerifier

class TestSolver202213(SolutionVerifier):
    def test_solver13_part1_example(self):
        self.solve(2022, 13, 1, True)

    def test_solver13_part1(self):
        self.solve(2022, 13, 1, False)

    def test_solver13_part2_example(self):
        self.solve(2022, 13, 2, True)

    def test_solver13_part2(self):
        self.solve(2022, 13, 2, False)
