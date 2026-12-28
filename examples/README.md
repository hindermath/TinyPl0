# Beispiele

[Erste Übung – Programmablauf und Bedingungen](../docs/lernweg.md) · [First exercise – Program flow and conditions](../docs/lernweg.en.md)

Diese Sammlung enthaelt alle PL/0- und P-Code-Beispiele aus Handbuch und Anhang.

## Struktur

- `appendix/` Programme aus dem Anhang
- `handbook/pl0/` Beispiele aus dem PL0-Handbuch
- `handbook/pcode/` Beispiele aus dem P-Code-Handbuch
- `handbook/tutorial/` Beispiele aus dem P-Code-Tutorial
- `usage/` Beispiele aus der CLI-Dokumentation

## Ausführen / Run examples

Starte in der Wurzel von `TinyPl0` mit dem .NET SDK 11. Gib für beide Aufrufe jeweils `7` ein. PL/0 ist der Quelltext. P-Code enthält bereits übersetzte Befehle. Beide Wege geben die Zahl dreimal aus.

Start at the root of `TinyPl0` with the .NET 11 SDK. Enter `7` for each command. PL/0 is the source. P-code contains compiled instructions. Both paths print the number three times.

PL/0:

```bash
dotnet run --project src/Pl0.Cli -- run tests/data/pl0/valid/feature_io_q_bang_relops.pl0
```

P-Code:

```bash
dotnet run --project src/Pl0.Cli -- run-pcode tests/data/expected/code/feature_io_q_bang_relops.pcode.txt
```
