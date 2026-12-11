# Advent of Code: C# solutions

I've been writing C#/.NET for work and school since around 2009–10 or so. It's
my daily driver and what I know best, so it's my go-to language for trying to
solve AoC problems on-the-day. I prefer to try writing clean, readable,
re-usable code, with an architecture that makes starting each new puzzle simple.

## Solution architecture overview

- `AdventOfCode.ConsoleApp`: Command-line utility for downloading input, running
  solvers individually, and benchmarking suites; see below.
- `AdventOfCode.Core`: Common library functions.
- `AdventOfCode.Infrastructure`: Utility functions specific to the Advent of Code event and website.
- `AdventOfCode.Solvers`: Classes for solving each problem. Each solver
  implements the `PuzzleSolver` abstract class, which requires separate
  implementations for both parts of each day's puzzle.
- `AdventOfCode.Tests`: Unit tests for solvers and some library functions.

## Development setup

Prerequisite: .NET SDK with `net11.0` targeting support (.NET 11 or later). Run
all commands from the `CSharp` directory:

```powershell
dotnet build AdventOfCode.slnx
dotnet test AdventOfCode.Tests/AdventOfCode.Tests.csproj
dotnet run --project AdventOfCode.ConsoleApp -- solve --year 2025 --day 1 --part 1
```

The solution targets `net11.0` and `x64`. NuGet packages are restored
automatically by `dotnet build` and `dotnet test`.

## Running the solvers

If you'd like to try this code yourself, put your puzzle input in the configured
`InputDirectoryPath` directory. (See the root README for more info.) Create
`answers.json` (based on `answers.json.example`) with your own personal puzzle
solutions. Then simply run the unit tests in the `SolutionVerifiers` namespace.
If your input and answer files are properly set up, the tests should pass for
any part I've implemented.

Tests will not time out if your solution takes a long time to run.

## Console app

I've created a utility application to download input files automatically, run
solvers on-demand, and perform benchmarks. Run the application in a console with
these arguments. Add `--help` after any command to list its options.

- `run` or `solve` to run a solver.
  - `--year`, `-y`: omit to run for just today.
  - `--day`, `-d`: omit to run every valid day of the year.
  - `--part`, `-p`: `1` or `2`; requires `--day`. Omit to run both parts.
  - `--example`, `-e`: use the example input instead of your puzzle input.
  - `--verbose`, `-v`: print extra output from the solver, if it has any.
- `download` to get puzzle input for a year or day. Existing files are not replaced.
  - No options: today's input.
  - `--year`: every valid day of that year.
  - `--year` and `--day`: that day only.
- `benchmark` to run performance benchmarks for a given year. The application
  will generate a fancy table with some statistics for each solver.
  - No options: this year's input.
  - `--year`: every valid day of that year.
  - `--year` and `--day`: that day only.

If you want to run from Visual Studio, create `launchSettings.json` based on
`launchSettings.json.example` to fill in whichever arguments you prefer.

### Configuration

Create `appsettings.json` based on `appsettings.json.example` with the following
values:
- `SessionKey`: Your session token for the Advent of Code site. To get it, open
  your browser's dev tools, go to Storage (Firefox) or Application (Chrome),
  find the Advent of Code cookie named `session`, and copy its value.
- `InputDirectoryPath`: The full path to a directory containing your inputs as
  text files. See the main README for the file structure convention.
- `AnswerFilePath`: The full path to your `answers.json` file.
- Three items needed for the downloader to download input files:
  - `UserAgentName`: a friendly unique id for your client (e.g. `yourusername-AdventOfCode`)
  - `UserUrl`: your code's public URL
  - `UserEmail`: your contact email

## Progress

| Day | [2015](https://adventofcode.com/2015) | [2016](https://adventofcode.com/2016) | [2017](https://adventofcode.com/2017) | [2018](https://adventofcode.com/2018) | [2019](https://adventofcode.com/2019) | [2020](https://adventofcode.com/2020) | [2021](https://adventofcode.com/2021) | [2022](https://adventofcode.com/2022) | [2023](https://adventofcode.com/2023) | [2024](https://adventofcode.com/2024) | [2025](https://adventofcode.com/2025) | [2026](https://adventofcode.com/2026) |
| --- | ---- | ---- | ---- | ---- | ---- | ---- | ---- | ---- | ---- | ---- | ---- | ---- |
|  1  | ⭐⭐ | ⭐⭐ | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ |
|  2  | ⭐⭐ | ⭐⭐ | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ |
|  3  | ⭐⭐ | ⭐⭐ | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ |
|  4  | ⭐⭐ | ⭐⭐ | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ |
|  5  | ⭐⭐ | ⭐⭐ | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ |
|  6  | ⭐⭐ | ⭐⭐ | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ |
|  7  | ⭐⭐ | ⭐⭐ | | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ |
|  8  | ⭐⭐ | ⭐⭐ | | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ |
|  9  | ⭐⭐ | ⭐⭐ | | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ |
| 10  | ⭐⭐ | ⭐⭐ | | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ |
| 11  | ⭐⭐ | ⭐⭐ | | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ |
| 12  | ⭐⭐ | ⭐⭐ | | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ | |
| 13  | ⭐⭐ | ⭐⭐ | | | | | | | ⭐⭐ | ⭐⭐ | | |
| 14  | ⭐⭐ | ⭐⭐ | | | | | | | ⭐⭐ | ⭐⭐ | | |
| 15  | ⭐⭐ | ⭐⭐ | | | | | | | ⭐⭐ | ⭐⭐ | | |
| 16  | ⭐⭐ | ⭐⭐ | | | | | | | ⭐⭐ | ⭐⭐ | | |
| 17  | ⭐⭐ | ⭐⭐ | | | | | | | ⭐⭐ | ⭐⭐ | | |
| 18  | ⭐⭐ | | | | | | | | ⭐⭐ | ⭐⭐ | | |
| 19  | ⭐⭐ | | | | | | | | ⭐⭐ | ⭐⭐ | | |
| 20  | ⭐⭐ | | | | | | | | ⭐⭐ | ⭐⭐ | | |
| 21  | ⭐⭐ | | | | | | | | ⭐⭐ | ⭐⭐ | | |
| 22  | ⭐⭐ | | | | | | | | ⭐⭐ | ⭐⭐ | | |
| 23  | ⭐⭐ | | | | | | | | ⭐⭐ | ⭐⭐ | | |
| 24  | ⭐⭐ | | | | | | | | ⭐⭐ | ⭐⭐ | | |
| 25  | ⭐⭐ | | | | | | | | ⭐⭐ | ⭐⭐ | | |
