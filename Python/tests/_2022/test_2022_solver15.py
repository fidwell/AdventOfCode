from tests.solution_verifier import SolutionVerifier

class TestSolver202215(SolutionVerifier):
    def test_solver15_part1_example(self):
        self.solve(2022, 8, 1, True)

    def test_solver15_part1(self):
        self.solve(2022, 8, 1, False)

    def test_solver15_part2_example(self):
        self.fail()

    def test_solver15_part2(self):
        self.fail()
