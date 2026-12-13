# TP1-03 · Befunde und Entscheidungen / Findings and decisions

## Textwege / Text paths

[Instruction](../../src/Pl0.Core/Instruction.cs) trägt Opcode, Ebene und Argument.
[PCodeSerializer](../../src/Pl0.Core/PCodeSerializer.cs) schreibt mit `ToAsm` Namen und mit
`ToCod` Zahlen. `Parse(string)` delegiert an `Parse(TextReader, …)`. Beide lesen beide
Textformen, Kommentare und `Inc`. Die Grenzen bleiben bei 4 096 Zeichen je Zeile,
1 048 576 Zeichen insgesamt und 10 000 Befehlen als Standard (einstellbar von 1 bis 100 000).
Die [CLI](../../src/Pl0.Cli/Program.cs) prüft zusätzlich die Suchfähigkeit und höchstens
4 MiB. `--out` schreibt ASM, `--emit cod` schreibt auf die Standardausgabe.
Die [IDE](../../src/Pl0.Ide/IdeMainView.cs) exportiert Text und startet die letzte Übersetzung.

An instruction holds an opcode, level and argument. The two writers emit names and numbers.
The string parser calls the reader overload. Both accept either text form, comments and
`Inc`. Keep 4,096 characters per line, 1,048,576 overall and 10,000 instructions by
default (configurable from 1 to 100,000). The CLI also requires seekable input up to
4 MiB. File output is ASM and COD goes to standard output. The IDE exports text and
runs the last compilation.

## Entwurfswahl / Design choice

Eine eigene Dateischnittstelle in Core trennt den neuen Vertrag vom Textparser.
Automatische Erkennung könnte beschädigte Daten als Text lesen. Ein breiteres
`Instruction.Argument` würde bestehende Aufrufer treffen. Die interne typisierte
[VM-Ein-/Ausgabe](../../docs/architecture/adr/0004-vm-numeric.md) ist kein Dateileser.
Feste Feldbreiten erlauben genaue Fehlerorte. Rohe Bits erhalten auch negative Null
und unterschiedliche NaN-Bitmuster (keine Zahl). Dezimaltext kann diese Unterschiede verlieren.
Ein zweiter, begrenzter Datenbestand kostet Speicher, verhindert aber Teilergebnisse.

Use a separate Core file interface. Detection could read damaged data as text.
Widening the instruction argument would affect callers. Internal typed VM input and
output does not load files. Fixed widths give exact error locations. Raw bits preserve
negative zero and different NaN (not a number) patterns that decimal text may lose.
A separate bounded snapshot costs memory and prevents partial results.
