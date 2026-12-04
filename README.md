# Advent of Code

My implementations for the yearly Advent of Code puzzle series.

> Advent of Code is an Advent calendar of small programming puzzles for a
> variety of skill sets and skill levels that can be solved in any programming
> language you like.

See details at [https://adventofcode.com/](https://adventofcode.com/).

## Puzzle input

All of my C\# solutions read puzzle input from a [common `input`
directory](input/) that can be stored wherever you like.
The C\# solution will determine the location of this folder with the
`InputDirectoryPath` value in each `appsettings.json` file. (Python not
implemented yet.)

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
