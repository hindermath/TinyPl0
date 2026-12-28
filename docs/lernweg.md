# TinyPl0 – Programmablauf und Bedingungen

[English](lernweg.en.md) · [Projektübersicht](https://github.com/hindermath/TinyPl0/blob/main/README.md)

Ein Compiler übersetzt Quelltext in Anweisungen. Eine virtuelle Maschine führt sie aus. Verfolge in PL/0, wie zwei getrennte Bedingungen dieselbe Zahl ausgeben können.

## Wo fange ich an?

Öffne deine lokale Kopie von `TinyPl0`. Gib `git rev-parse --show-toplevel` ein.
Öffne den angezeigten Ordner im Terminal. Er enthält `tests/data/pl0/valid/feature_io_q_bang_relops.pl0`.

Prüfe mit `dotnet --version`, ob das .NET-Entwicklungspaket (SDK) 11 verfügbar ist. Der erste Lauf kann Pakete aus dem Internet laden und lokale Build-Dateien erzeugen.

## Ausprobieren

PowerShell 7 und Bash verwenden hier denselben Befehlssatz.

```powershell
dotnet run --project src/Pl0.Cli -- run tests/data/pl0/valid/feature_io_q_bang_relops.pl0
```

## Ergebnis prüfen

Gib `7` ein und drücke die Eingabetaste. `? x` liest die Zahl. Das erste `! x` gibt sie immer aus. Sowohl `x <= 10` als auch `x >= 0` treffen zu. Daher gibt das Programm die 7 dreimal aus.

Wartet das Programm, gib eine ganze Zahl ein. Fehlt die Datei, prüfe Groß- und Kleinschreibung und den Startordner.

## Beobachtung erklären

Starte das Beispiel erneut mit `11`. Welche Bedingung trifft jetzt noch zu? Nur die zweite. Zusammen mit der festen Ausgabe ergibt das zwei Ausgaben. Prüfe danach selbst den Grenzwert 10.

[Quelle der Übung lesen](https://github.com/hindermath/TinyPl0/blob/main/tests/data/pl0/valid/feature_io_q_bang_relops.pl0) · [Weitere PL/0-Beispiele](https://github.com/hindermath/TinyPl0/blob/main/examples/README.md)
