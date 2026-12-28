# TinyPl0 – Program flow and conditions

[Deutsch](lernweg.md) · [Project overview](../README.en.md)

A compiler translates source code into instructions. A virtual machine runs them. Follow a PL/0 program to see how two separate conditions can print the same number.

## Where to start

Open your local copy of `TinyPl0`. Run `git rev-parse --show-toplevel` and open the
printed directory in your terminal. It contains `tests/data/pl0/valid/feature_io_q_bang_relops.pl0`.

Use `dotnet --version` to check for the .NET development kit (SDK) 11. The first run may download packages and create local build files.

## Try it

PowerShell 7 and Bash use the same commands here.

```powershell
dotnet run --project src/Pl0.Cli -- run tests/data/pl0/valid/feature_io_q_bang_relops.pl0
```

## Check the result

Enter `7` and press Enter. `? x` reads the number. The first `! x` always prints it. Both `x <= 10` and `x >= 0` hold, so the program prints 7 three times.

If the program waits, enter a whole number. If it cannot find the file, check the spelling, case and starting directory.

## Explain your observation

Run the example again with `11`. Which condition still holds? Only the second. Together with the first print statement this gives two outputs. Now check the boundary value 10.

[Read the source for this exercise](https://github.com/hindermath/TinyPl0/blob/main/tests/data/pl0/valid/feature_io_q_bang_relops.pl0) · [More PL/0 examples](https://github.com/hindermath/TinyPl0/blob/main/examples/README.md)
