# TinyPl0

[Deutsche Einführung](https://github.com/hindermath/TinyPl0/blob/main/README.md) · [First exercise in English](docs/lernweg.en.md)

A compiler translates source code into instructions. A virtual machine runs them. Follow a PL/0 program to see how two separate conditions can print the same number.

## Program flow and conditions

1. Open a local copy of `TinyPl0` in a terminal.
2. Follow the [exercise and troubleshooting steps](docs/lernweg.en.md).
3. Compare your observation with the [source](https://github.com/hindermath/TinyPl0/blob/main/tests/data/pl0/valid/feature_io_q_bang_relops.pl0).

Enter `7` and press Enter. `? x` reads the number. The first `! x` always prints it. Both `x <= 10` and `x >= 0` hold, so the program prints 7 three times.

## Take the next step

Run the example again with `11`. Which condition still holds? Only the second. Together with the first print statement this gives two outputs. Now check the boundary value 10.

- [More PL/0 examples](https://github.com/hindermath/TinyPl0/blob/main/examples/README.md)
- [Project reference and maintenance history (German and English)](https://github.com/hindermath/TinyPl0/blob/main/README.md)
