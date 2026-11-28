# Advent of Code

My implementations for the yearly Advent of Code puzzle series.

> Advent of Code is an Advent calendar of small programming puzzles for a
> variety of skill sets and skill levels that can be solved in any programming
> language you like.

See details at [https://adventofcode.com/](https://adventofcode.com/).

## Puzzle input

All of my C\# solutions read puzzle input from a common `input` directory that
can be stored wherever you like. The C\# solution will determine the location of
this folder with the `InputDirectoryPath` value in each `appsettings.json` file.
(Python not implemented yet.)

Expected structure:
```text
input/
  2015/
    puzzle01.txt
    puzzle02.txt
    puzzle03.txt
    puzzle03_example.txt
    ...
  2016/
    puzzle01.txt
    puzzle02.txt
    puzzle02_example.txt
    puzzle03.txt
    puzzle03_example.txt
    ...
    puzzle07.txt
    puzzle07_part1_example.txt
    puzzle07_part2_example.txt
    puzzle08.txt
    ...
  2017/...
  2018/...
  ...
```

Sample data from each puzzle is included, but real input files are not. You will
have to provide your own.

## Puzzle output

All of my solution tests verify their answers from a common `answers.json` file
that can be stored wherever you like. The C\# solution will determine the
location of this folder with the `AnswerFilePath` value in each
`appsettings.json` file. (Python not implemented yet.)

The example answers for each puzzle is included, but real answers are not. You
will have to provide your own. Copy `answers.json.example` and fill in the empty
strings.

## License

This repository is licensed under the GNU General Public License v3.0. See
[LICENSE](LICENSE).

## Other resources

I wrote a custom user style for the AoC website that makes it a bit more
readable. You can download it [here](https://gist.github.com/fidwell/be068bd68deca0445d41cf497ef78773).
I recommend using [Stylus](https://add0n.com/stylus.html) in your browser
to apply the stylesheet.
