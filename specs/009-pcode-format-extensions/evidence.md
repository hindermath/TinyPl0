# TP1-03 · Prüfnachweise / Evidence

## Ausgangspunkt / Baseline

Vor der ersten Logikänderung auf macOS arm64, .NET 11.0.101 und C# 15, Revision
`6d70b39` mit Buildzählern 198–199. `dotnet restore TinyPl0.sln --locked-mode`,
Release-Build und 423 von 423 Tests bestanden. Zeilen 74,66 %, Zweige 72,71 %.
Ein vorher kompilierter Aufrufer verglich alle 41 Katalogfälle mit TP1-02.
Die 20 erwarteten Übersetzungsfehler und 21 vollständigen Läufe stimmen
bytegenau überein. Lokaler SHA-256 `cf52e3f3797caa33c0ec7ee6ec4fe5d5aa87fc08f35a47b828517425b238bccd`.

Before implementation at the revision above, locked restore, Release build and
423 tests passed. An independently compiled caller matched all 41 historical
cases including 20 expected compile errors and 21 complete runs byte for byte.

## Lieferung / Delivery

Die Nachweise zum geprüften PR-Stand folgen nach dem Merge unter
`evidence/pre-merge.json` und `evidence/post-merge.json`.
Keine Paketveröffentlichung. / The coordinator records the reviewed revision
at those paths during post-merge closeout. No package publication.

## TP1-03 · Phasennachweis / Phase evidence · implement

2026-12-13 · macOS arm64 · .NET SDK 11.0.101 · C# 15 · xUnit 2.9.3 · Coverlet 10.1.1
· `6d70b391399de29520ec6452d27fbf2f8d1b8436` mit lokalen Änderungen / with local changes.

T001–T006 umgesetzt. 11/11 Prüfpunkte, 9/9 akzeptierte Eingaben unverändert.
Nach Rücknahme nur der sechs Häkchen im Speicher stimmt der Aufgaben-Hash.
Alle drei IDE-Versionsfelder vor jedem Build- und Testbefehl von
`1.9.1001.199` bis `1.9.1001.207` fortgeschrieben. Lokale Phasenprüfung
mit gespeichertem Paketbestand. Keine Änderung an Locks oder Laufstatus.

All six tasks implemented. All eleven checklist items and nine accepted
hashes verified. Reversing only the six marks in memory matches the task
hash. All three IDE version fields advanced once per build or test command.
Local checks used cached dependencies. Locks and run state are unchanged.

### Befehle und Grenzen / Commands and limits

```powershell
# .200
dotnet build TinyPl0.sln --no-restore
# .201, .203, .204, .205, .206
dotnet build TinyPl0.sln -c Release --no-restore -warnaserror:CS1591 -m:1 -p:UseSharedCompilation=false --disable-build-servers
# .202
dotnet test tests/Pl0.Tests/Pl0.Tests.csproj --no-restore --filter "FullyQualifiedName~FirstFormatRoundTrip" -c Release -m:1 -p:UseSharedCompilation=false --disable-build-servers
# .207
dotnet test TinyPl0.sln -c Release --no-restore --collect:"XPlat Code Coverage" -m:1 -p:UseSharedCompilation=false --disable-build-servers
```

Soll jeweils Exit 0. .200 nach fehlendem MSBuild-Server und Stillstand
abgebrochen (Exit 1). Die fünf seriellen Release-Builds bestanden je mit
Exit 0, null Warnungen und null Fehlern. .202 und .207 bauten die Tests,
brachen vor Ausführung mit `Socket.Bind`, Fehler 13, Exit 1 ab.
Diese Infrastrukturfehler zählen nicht als fachliches Rot. Kein XPlat-Erfolg.

Expected exit 0 each time. Stopped the stalled .200 build after an unavailable
MSBuild server (exit 1). All five serial Release builds passed without warnings
or errors. Both test commands built successfully but the sandbox denied the
VSTest socket before execution (exit 1). Neither counts as red or as XPlat proof.

Der vorhandene lokale Aufrufer nutzt xUnit im selben Prozess. Argumente
filtern Anzeigenamen. Die Buildnummer bindet jeden Aufruf an den Teststand.
Der letzte Befehl nutzt eine lokale Kopie von `Measure.ps1` aus demselben
Ausgabeordner mit eigenem Messordner und Filter für die Detailanzeige.
Er instrumentiert Core, VM, CLI und IDE, dann läuft `Local.dll` ohne Filter.

The existing local runner executes xUnit in process by display name. Build
numbers identify the tested binaries. The last command uses the output
directory's measurement helper with a fresh folder and changed detail
display filter. It instruments all four product assemblies and runs every test.

```powershell
Push-Location tests/Pl0.Tests/bin/Release/net11.0
# .202, .203, .205
dotnet exec --depsfile Pl0.Tests.deps.json --runtimeconfig Pl0.Tests.runtimeconfig.json Local.dll FirstFormatRoundTrip
# .204, .205
dotnet exec --depsfile Pl0.Tests.deps.json --runtimeconfig Pl0.Tests.runtimeconfig.json Local.dll PCodeValidationTests
dotnet exec --depsfile Pl0.Tests.deps.json --runtimeconfig Pl0.Tests.runtimeconfig.json Local.dll PCodeFormatTests
# .206
dotnet exec --depsfile Pl0.Tests.deps.json --runtimeconfig Pl0.Tests.runtimeconfig.json Local.dll CatalogCasesTests VmCompatibilityTests PCodeCompatibilityTests
dotnet exec --depsfile Pl0.Tests.deps.json --runtimeconfig Pl0.Tests.runtimeconfig.json Local.dll CatalogCasesTests
dotnet exec --depsfile Pl0.Tests.deps.json --runtimeconfig Pl0.Tests.runtimeconfig.json Local.dll VmCompatibilityTests
dotnet exec --depsfile Pl0.Tests.deps.json --runtimeconfig Pl0.Tests.runtimeconfig.json Local.dll PCodeCompatibilityTests
dotnet exec --depsfile Pl0.Tests.deps.json --runtimeconfig Pl0.Tests.runtimeconfig.json Local.dll Catalog_Case_Behavior_Matches_Expectations
Pop-Location
# .207
& /private/tmp/tp103-d6df-measure-207.ps1
```

### Testgetriebene Entwicklung / Test-driven development

| Stand / Build | Soll / Expected | Ist / Actual | Exit |
|---|---|---|---|
| .202 G01 | Fehlende Speicherung / Missing save | 1/1 rot / red · `SaveV1 must write the exercise file.` | 1 |
| .203 G01 | 68 Bytes, alle Felder gleich / all fields equal | 1/1 bestanden / passed | 0 |
| .204 G02 | Fehlende Prüfungen / Missing checks | 5/5 fehlgeschlagen / failed | 1 |
| .204 G03 | Fehlende Grenzen und Ersetzung / Missing bounds and replacement | 3/5 fehlgeschlagen / failed | 1 |
| .205 G01–G03 | Alle unverändert grün / All unchanged tests pass | 1/1, 5/5, 5/5 | 0, 0, 0 |
| .206 G04 | Alle drei Klassen / All three classes | 49/49 · einzeln / separately 44/44, 2/2, 3/3 | 0 je Lauf / each |
| .206 Katalog / Catalog | Ausgaben und Diagnosen / Outputs and diagnostics | 41/41 · 20 Übersetzungsfehler, 21 Läufe / 20 compile errors, 21 runs | 0 |
| .207 G05 lokal / local | Gesamte Lösung, mindestens 70 % / Whole solution, minimum 70% | 436/436, 0 übersprungen / skipped | 0 |

G01 · Zuerst Test und kompilierbare Signaturen ohne Dateifunktion.
SHA-256 der Testdatei bei Rot und Grün identisch
`1cf7e52f5b82e5a96ba5f19f7822023733e97620574a2b8e767ce8f4e8fc0108`.
Nach erneutem Öffnen Version 1, Float64, 1,5 und 3,75 bitgenau, beide
Lit auf Index 1, Platz 3 und Sprungziel 1. Keine VM-Verbindung in Core.

Test first with compilable signatures lacking file behaviour. Same test
file hash on red and green. Reopening preserved version, model, every bit
of both constants, both references, slot and jump. Core has no VM path.

G02–G03 · .204 akzeptierte einen ungültigen Verweis und falsche Vorzeichenbits.
Bei leerer Datei kam PC_MAGIC statt PC_EOF. Abbruch, Größenprüfung beim
Kopieren und sicheres Ersetzen fehlten. .205 mit unveränderten Tests
ergab je Kopie genau `PC_SIZE@6`, `PC_REF@46`, `PC_VERSION@4`,
`PC_EOF@67`, `PC_MODEL@50`. Alle Kürzungen ab Byte 0 bis 67 erkannt.
Maximal 180 014 Bytes, letzter Index 9999, negative Null, doppelte Werte
und zwei NaN-Muster erhalten. Abbruch vor dem Ersetzen und simulierter
Schreibfehler ließen Ziel, fremde Datei und Einstellungen unverändert.

Build .204 accepted a bad reference and sign bits, misreported empty input
and lacked cancellation, snapshot bounds and safe replacement. Unchanged
tests on .205 matched all five locations and every truncated prefix. The
maximum size, last index, negative zero, duplicates and two NaN patterns
passed. Late cancellation and injected write failure preserved destination,
unrelated file and settings.

G04 · Beide Textschreiber mit beiden Lesern nach V1, Opcodes 0–7,
Inc, Int32 und Textgrenzen bestanden. Vier Dateien aus CLI und IDE mit
`run-pcode` sowie IDE aus dem Speicher lieferten je 42. Für COD eigenes
freies `--out demo-copy.asm`. Kein Schreiben neben die Katalogquelle.
Unabhängiger Vergleich durch den Koordinator siehe Ausgangspunkt.

Both writers with both readers passed after V1, including opcode numbers,
alias, integers and limits. Four CLI file runs and the in-memory IDE run
each printed 42. A separate ASM path avoided default output beside the source.
See the baseline for the coordinator's independent comparison.

G05 · Lokale Cobertura-Ausgabe `measure-tp103-d6df-207/coverage.cobertura.xml`
unter dem Release-Ordner. 2 663/3 435 Zeilen (77,52 %), 1 334/1 762 Zweige
(75,70 %). Mindestwert erfüllt, Ziel 80 % offen. Windows, WSL2/Ubuntu und
Linux nicht ausgeführt.

Local Cobertura coverage was 77.52% of lines and 75.70% of branches.
The minimum passed. The 80% target remains open. Optional platforms were not run.

### T006 · Dokumentation und Übergabe / Documentation and handoff

`node --check tests/a11y/docfx-a11y.spec.mjs`, lokaler Abgleich von DocFX-Links,
XML-Typen und acht Seitenpaaren sowie `git diff --check` bestanden (Exit 0).
NIST SSDF und CWE Top 25 siehe [Dateischutz](../../docs/security/adr/0004-pcode-format.md).
[Barrierefreiheit](../../docs/accessibility/009-pcode.md) auf Quellstand geprüft.
Der Koordinator führt die verbindlichen Lieferprüfungen einschließlich
G06–G10 aus. Keine Freigabe, Veröffentlichung oder Git-Änderung durch diese Phase.

Syntax, source links, XML types, eight paired page entries and whitespace
checks passed. See the linked security and accessibility records. The
coordinator owns formal delivery checks including rendered DocFX, axe,
lynx, manual accessibility, secrets, packages and required PR checks.
This implementation phase grants no approval and performs no Git writes or publication.
