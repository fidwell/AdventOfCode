# Advent of Code: C# solutions

I've been writing C#/.NET for work and school since around 2009–10 or so. It's
my daily driver and what I know best, so it's my go-to language for trying to
solve AoC problems on-the-day. I prefer to try writing clean, readable,
re-usable code, with an architecture that makes starting each new puzzle simple.

## Solution architecture overview

- `AdventOfCode.ConsoleApp`: Command-line utility for downloading input, running
  solvers individually, and benchmarking suites; see below.
- `AdventOfCode.Core`: Common library functions.
- `AdventOfCode.Solvers`: Classes for solving each problem. Each solver
  implements the `PuzzleSolver` abstract class, which requires separate
  implementations for both parts of each day's puzzle.
- `AdventOfCode.Tests`: Unit tests for solvers and some library functions.

## Development setup

Prerequisite: .NET SDK with `net11.0` targeting support (.NET 11 or later). Run all commands from the `CSharp` directory:

```powershell
dotnet build AdventOfCode.slnx
dotnet test AdventOfCode.Tests/AdventOfCode.Tests.csproj
dotnet run --project AdventOfCode.ConsoleApp --action run --year 2025 --day 1 --part 1
```

The solution targets `net11.0` and `x64`. NuGet packages are restored
automatically by `dotnet build` and `dotnet test`.

Input lookup currently walks up from the current directory until it finds a
folder named `AdventOfCode`, so keep that repository folder name until the path
handling is made configurable.

## Running the solvers

If you'd like to try this code yourself, put your puzzle input in the `input`
directory at the repository root. (See the root README for more info.)

Unit tests for puzzle solvers are in the `SolutionVerifiers` namespace. Before
running the tests, change the values in each `DataRow` attribute to match what
your solution ought to be. Then simply run the unit tests. If your input files
are properly set up, they should pass for any part I've implemented.

Solution verifier tests use explicit timeouts defined in `SolutionVerifier.cs`:
2 seconds normally, 5 seconds where `LongTimeout` is used, and no timeout for
some solutions that can run very long. Utility tests also have no timeout.

## Console app

I've created a utility application to download input files automatically, run
solvers on-demand, and perform benchmarks. Run the application in a console with
these arguments. Options prefixed with `--` require a value, for example
`--year 2025`. Single-dash flags such as `-example` do not take values.

- `--action`
  - `download-today` to get today's puzzle input;
  - `download-day` to get an older day's input;
  - `download-year` to get a whole year's inputs at once;
  - `benchmark` to run performance benchmarks for a given year. The application
    will generate a fancy table with some statistics for each solver.
  - `run` or `solve` to run the solver for a specific year, day, and part.
    - `--part` is optional; if omitted, the application will run both.
    - `-example`: Set this flag if you want to test against the example input
    and output, if it exists.
    - `-verbose`: Set this flag to get extra printed console output, if
      applicable.
- `--year` and `--day`: Pretty self-explanatory.
- `-wait-to-exit` to wait for a keypress before exiting, in case you are running
  in a loose console window.

### Configuration

Update `appsettings.json` with the following values:
- `SessionKey`: Your session token for the Advent of Code site. To get it, open
  your browser's dev tools, go to Storage (Firefox) or Application (Chrome),
  find the Advent of Code cookie named `session`, and copy its value.
- `InputDirectoryPath`: The full path to a directory containing your inputs as
  text files. See the main README for the file structure convention.
- `AnswerFilePath`: The full path to your `answers.json` file. (Not implemented
  yet.)

## Progress

| Day | [2015](https://adventofcode.com/2015) | [2016](https://adventofcode.com/2016) | [2017](https://adventofcode.com/2017) | [2018](https://adventofcode.com/2018) | [2019](https://adventofcode.com/2019) | [2020](https://adventofcode.com/2020) | [2021](https://adventofcode.com/2021) | [2022](https://adventofcode.com/2022) | [2023](https://adventofcode.com/2023) | [2024](https://adventofcode.com/2024) | [2025](https://adventofcode.com/2025) |
| --- | ---- | ---- | ---- | ---- | ---- | ---- | ---- | ---- | ---- | ---- | ---- |
|  1  | ⭐⭐ | ⭐⭐ | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ |
|  2  | ⭐⭐ | ⭐⭐ | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ |
|  3  | ⭐⭐ | ⭐⭐ | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ |
|  4  | ⭐⭐ | ⭐⭐ | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ |
|  5  | ⭐⭐ | ⭐⭐ | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ |
|  6  | ⭐⭐ | ⭐⭐ | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ | ⭐⭐ |
|  7  | ⭐⭐ | ⭐⭐ | | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ |
|  8  | ⭐⭐ | ⭐⭐ | | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ |
|  9  | ⭐⭐ | ⭐⭐ | | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ |
| 10  | ⭐⭐ | ⭐⭐ | | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ |
| 11  | ⭐⭐ | ⭐⭐ | | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ |
| 12  | ⭐⭐ | ⭐⭐ | | | | | | | ⭐⭐ | ⭐⭐ | ⭐⭐ |
| 13  | ⭐⭐ | ⭐⭐ | | | | | | | ⭐⭐ | ⭐⭐ | |
| 14  | ⭐⭐ | ⭐⭐ | | | | | | | ⭐⭐ | ⭐⭐ | |
| 15  | ⭐⭐ | ⭐⭐ | | | | | | | ⭐⭐ | ⭐⭐ | |
| 16  | ⭐⭐ | | | | | | | | ⭐⭐ | ⭐⭐ | |
| 17  | ⭐⭐ | | | | | | | | ⭐⭐ | ⭐⭐ | |
| 18  | ⭐⭐ | | | | | | | | ⭐⭐ | ⭐⭐ | |
| 19  | ⭐⭐ | | | | | | | | ⭐⭐ | ⭐⭐ | |
| 20  | ⭐⭐ | | | | | | | | ⭐⭐ | ⭐⭐ | |
| 21  | ⭐⭐ | | | | | | | | ⭐⭐ | ⭐⭐ | |
| 22  | ⭐⭐ | | | | | | | | ⭐⭐ | ⭐⭐ | |
| 23  | ⭐⭐ | | | | | | | | ⭐⭐ | ⭐⭐ | |
| 24  | ⭐⭐ | | | | | | | | ⭐⭐ | ⭐⭐ | |
| 25  | ⭐⭐ | | | | | | | | ⭐⭐ | ⭐⭐ | |

(Apparently I've solved 2016 days 16 and 17, but solutions are not in this repo
yet. I don't know where they are.)
