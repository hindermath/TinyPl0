# TP1-03 · Übungen / Quickstart

## AC 1 · Vorhandene Textwege / Existing text paths

Nutze im Projektordner eine gebaute Release-Version (.NET 11) und freie Dateinamen.
Die [Quelle](../../tests/data/pl0/valid/feature_output_bangstmt.pl0) gibt im Standarddialekt
Extended die Zahl 42 aus. ASM zeigt Namen, COD Nummern. Beides ist Text.

From the repository root use a Release build (.NET 11) and unused file names.
The source prints 42 in the default Extended dialect. ASM uses names and COD
uses numbers. Both are text.

### Kommandozeile / CLI

Führe in PowerShell 7 diese vier Aufrufe aus. `--out` speichert jeweils ASM.
Ohne diese Angabe würde [compile](../../src/Pl0.Cli/Cli/CliOptionsParser.cs)
auch bei `--emit cod` eine `.pcode`-Datei neben der Quelle schreiben.
`>` leitet die COD-Ausgabe in eine Datei. Nur die letzten zwei Aufrufe
laden die Dateien und starten die virtuelle Maschine (VM). Erwarte je `42`.

Run these four calls in PowerShell 7. Both compile calls name an ASM file to
avoid writing a default `.pcode` file beside the source. The second also redirects
COD output to a file. Only the last two load files and start the virtual machine
(VM). Expect `42` from each.

```powershell
$source = 'tests/data/pl0/valid/feature_output_bangstmt.pl0'
$cli = 'src/Pl0.Cli/bin/Release/net11.0/Pl0.Cli.dll'
dotnet $cli compile $source --out demo.asm
dotnet $cli compile $source --emit cod --out demo-copy.asm > demo.cod
dotnet $cli run-pcode demo.asm
dotnet $cli run-pcode demo.cod
```

### Entwicklungsumgebung / IDE

Öffne dieselbe Quelle. Wähle **Kompilieren → Build**, dann **Ausfuehren → Run**.
`IdeMainView.RunCompiledCode` nutzt die Übersetzung im Speicher. Erwarte `42`.
Wähle unter **Kompilieren** erst **Export Asm**, dann **Export Cod**
(`ExportCompiledCode`). Speichere als `ide.asm` und `ide.cod`.
Prüfe beide mit den letzten zwei CLI-Aufrufen und den neuen Namen.

Open the same source. Choose Build and then Run as shown above. The IDE runs
the in-memory compilation. Expect `42`. Use both export commands and save as
`ide.asm` and `ide.cod`. Repeat the last two CLI calls with these file names.

### Textschnittstelle / Text API

Nimm im Test `Pl0Compiler.Compile` mit der Quelle und nutze nach Erfolg
`Instructions`. Erzeuge mit `PCodeSerializer.ToAsm` und `ToCod` je einen Text.
Lies jeden mit `Parse(string)` und mit `Parse(TextReader, …)` über einen neuen
`StringReader`. Vergleiche viermal Reihenfolge, Opcode, Ebene und Argument.
Ersetze im ASM `int` durch `Inc`. Das Ergebnis bleibt `Opcode.Int`. Kein VM-Start.

Compile the source in a test and take the successful instruction list. Write both
texts. Read each as a string and with a fresh reader. Compare order, opcode, level
and argument four times. Replace `int` with `Inc` in ASM. It still reads as
`Opcode.Int`. The serializer runs no instructions.

## AC 2–3 · Dateitest / File test

Öffne in Rider die Tests im Projekt Pl0.Tests. Starte zuerst
`PCodeFormatTests.FirstFormatRoundTrip`, dann
`PCodeValidationTests.FiveIndependentFaults`. Beide müssen bestehen.
Der erste Test prüft die gespeicherten Werte, der zweite die Ablehnung
jeder fehlerhaften Kopie. Alternativ nach einem aktuellen Release-Build
aus der Projektwurzel in PowerShell ausführen.

In Rider, open the Pl0.Tests project and run the two tests named above.
Expect both to pass. The first checks stored values, the second checks
rejection of each damaged copy. Alternatively, after a current Release
build, use PowerShell from the repository root.

```powershell
dotnet test tests/Pl0.Tests/Pl0.Tests.csproj -c Release --no-build --filter 'FullyQualifiedName~FirstFormatRoundTrip|FullyQualifiedName~FiveIndependentFaults'
```

Der folgende Ablauf erklärt die beiden Tests. Die Eingabe `3.75` ist
ein gespeicherter Wert. Die IDE exportiert Text und `run-pcode` liest Text.
Das [C#-Beispiel](../../docs/VM_INSTRUCTION_SET.md) zeigt die Dateiaufrufe.

The steps below explain the two tests. The value `3.75` is stored as data.
The IDE exports text and `run-pcode` reads text. The linked C# example
shows the file calls.

1. Wähle im Test `SaveV1` für das Modell Float64. Trage der Reihe nach
   `Jmp 0 1`, `Lit 0 1`, `Sto 0 3`, `Lit 0 1` als Dateibefehle ein.
   Speichere die Konstanten `1.5` und `3.75` in dieser Reihenfolge.
2. Schließe die Datei und öffne sie mit `LoadV1`. Erwarte 68 Bytes, Version 1,
   Float64, dieselbe Folge und identische 64 Bits je Wert. Beide Lit-Verweise
   zeigen auf Eintrag 1 (`3.75`). Sto meint Platz 3, Jmp Befehl 1.
3. Prüfe auch die Höchstgröße und die fünf Einzeländerungen in [Dateivertrag](contracts/pcode.md).
   Vergleiche Code und Byteposition. Brich einen Schreibversuch vor dem Ersetzen ab.
   Vergleiche Zielbytes und Einstellungen mit dem Zustand davor. Prüfe erneut AC 1.

1. In a test select SaveV1 for Float64. Use the four file instructions above in
   order and store the constants `1.5` and `3.75`.
2. Close and reopen with LoadV1. Expect 68 bytes, version 1, Float64, the same
   sequence and all 64 bits unchanged per value. Both literals point to entry 1
   (`3.75`). The store uses slot 3 and the jump targets instruction 1.
3. Test the maximum size and each of the five contract faults separately. Compare
   code and byte offset. Cancel a save before replacement. Compare target bytes
   and settings with their original state. Repeat AC 1.

Nur die neue Dateischnittstelle verarbeitet diese Daten. Null VM-Schritte, auch
bei Erfolg. / Only the new file interface handles these data. Zero VM steps,
even on success.
