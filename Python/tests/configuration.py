import json
import pathlib


def get_input_directory():
    return pathlib.Path(get_config()["InputDirectoryPath"])


def get_answer(year: int, puzzle: int, day: int, use_example: bool):
    answers = read_answer_file()
    answer = answers[str(year)][str(puzzle)][str(day)]["example" if use_example else "problem"]
    return answer


def read_answer_file():
    answer_file_path = get_config()["AnswerFilePath"]
    with open(answer_file_path, "r", encoding="utf-8") as file:
        return json.loads(file.read())


def get_config():
    config_path = pathlib.Path(__file__).resolve().parents[1] / "appsettings.json"
    with open(config_path, "r", encoding="utf-8") as file:
        jsonconfig = json.loads(file.read())
        return jsonconfig["AdventOfCode"]
