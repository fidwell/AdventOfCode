import importlib
import unittest

from tests import configuration, datareader


class SolutionVerifier(unittest.TestCase):
    def solve(self, year: int, day: int, part: int, use_example: bool):
        expected = configuration.get_answer(year, day, part, use_example)
        if expected == "":
            self.skipTest("No expected value for this puzzle.")
        else:
            data = datareader.read_lines(year, day, part, use_example)
            solver = get_solver_module(year, day)
            solve = getattr(solver, "solve", None)
            actual = solve(data, part) if callable(solve) else getattr(solver, f"solve_part{part}")(data)
            self.assertEqual(actual, expected)


def get_solver_module(year: int, day: int):
    module_name = f"solvers._{year}.solver{day:02}"
    return importlib.import_module(module_name)
