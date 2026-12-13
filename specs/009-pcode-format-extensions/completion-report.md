# TP1-03 · Abschlussbericht zum P-Code-Format / P-code format completion report

> **Abschlussbericht / Completion report** · 2026-12-13, 19:08 UTC · `6d70b39` mit lokalen Änderungen vor der Retrospektive / with local changes before the retrospective.

## Ergebnis / Outcome

Die neue Dateischnittstelle in Core erhält alle 64 Bits einer Float64-Konstante
beim Speichern und erneuten Öffnen. Sprache, Ganzzahlrechnung und bestehende
öffentliche Aufrufe bleiben unverändert.

The new Core file API preserves all 64 bits of each Float64 constant across
save and reopen. The language, integer arithmetic and existing public calls stay unchanged.

| Bereich / Area | Ergebnis und Grenze / Outcome and boundary |
|---|---|
| [PCodeFile](../../src/Pl0.Core/PCodeFile.cs) | `SaveV1` und `LoadV1` wählen Version 1 pro Aufruf. Keine Gleitkommarechnung, kein Start der virtuellen Maschine (VM). / Each call selects version 1. No floating-point arithmetic or virtual machine (VM) execution. |
| [PCodeSerializer](../../src/Pl0.Core/PCodeSerializer.cs) | `ToAsm` und `ToCod` schreiben Text. `Parse(string)` und `Parse(TextReader, …)` lesen beide Formen, einschließlich `Inc` für `Int`. / Both writers produce text. Both readers accept either form and the alias. |
| [CLI](../../src/Pl0.Cli/Program.cs) und / and [IDE](../../src/Pl0.Ide/IdeMainView.cs) | `run-pcode` liest Text und startet die VM. `ExportCompiledCode` schreibt Text. `RunCompiledCode` nutzt den Speicher. / The CLI loads text and runs it. The IDE exports text and runs its in-memory compilation. |

## Implementierung und Prüfung / Implementation and validation

[Spezifikation / Specification](spec.md) · [Dateivertrag / Contract](contracts/pcode.md) · [Übungen / Quickstart](quickstart.md) · [Prüfplan / Gate plan](gate-requirements.json)

Alle zehn Prüfungen gelten auf macOS arm64. **K** bezeichnet den unabhängigen
Koordinatorlauf laut Phasenauftrag. Nach gesperrter Paketwiederherstellung
mit `dotnet restore TinyPl0.sln --locked-mode` folgten Release-Build und Tests
mit .NET 11, C# 15, Zähler 216–223. Null Buildwarnungen, CS1591 aktiv.
G01–G04 zeigen Kurzformen der [Testfilter](plan.md). Keine neuen Läufe in dieser Phase.

All ten checks apply on macOS arm64. **K** denotes the independent coordinator
rerun reported in the phase input. Locked restore, Release build and tests used
.NET 11, C# 15 and counters 216–223. Zero build warnings with CS1591 active.
G01–G04 use short filter names. This phase ran no tests.

| Prüfung und Befehl / Check and command | Plattform / Platform | Ergebnis / Result | Nachweis / Evidence |
|---|---|---|---|
| G01 `dotnet test` · `FirstFormatRoundTrip` | macOS arm64 | Pass · .202 Datei fehlt, .203 68 Bytes korrekt / missing file then 68 correct bytes | [Rot und Grün / Red and green](evidence.md), K |
| G02 `dotnet test` · `PCodeValidationTests` | macOS arm64 | Pass · 5/5 | [Fehlerorte / Error offsets](evidence.md), K |
| G03 `dotnet test` · `PCodeFormatTests` | macOS arm64 | Pass · 5/5 einschließlich G01 / including G01 | [Bitmuster / Bit patterns](evidence.md), K |
| G04 `dotnet test` · `CatalogCasesTests`, `VmCompatibilityTests`, `PCodeCompatibilityTests` | macOS arm64 | Pass · 44/44, 2/2, 3/3 | [Abgleich / Comparison](evidence.md), K |
| G05 `dotnet test TinyPl0.sln --collect:"XPlat Code Coverage"` | macOS arm64 | Pass · 436/436 | K |
| G06 `docfx metadata`, `docfx build docfx.json --warningsAsErrors` | macOS arm64 | Pass · 16 Warnungen / warnings `ReferencesNewerCompiler` in metadata, 0 in build | K |
| G07 `npm run test:docs:a11y` | macOS arm64 | Pass · Playwright, axe, lynx 15/15. VoiceOver NotRun | K, [Prüfumfang / Scope](../../docs/accessibility/009-pcode.md) |
| G08 `scan-agent-secrets.ps1 -FailOnHigh` | macOS arm64 | Pass · lokal / local | K |
| G09 `Test-NuGetPackages.ps1` | macOS arm64 | Pass · 1.0.0 lokal / local | K |
| G10 `gh pr checks` | macOS arm64 | Pass · 35 erfolgreich, zwei Pages-Schritte übersprungen / 35 passed, two Pages steps skipped | [Laufzustand / Run state](autonomous-run-state.json) |

**Abdeckung in Prozent / Coverage in percent** · K

| Bereich / Scope | Zeilen / Lines | Zweige / Branches |
|---|---:|---:|
| Lösung / Solution | 77.52 | 75.99 |
| Core | 95.77 | 88.01 |
| PCodeFile | 98.44 | 89.79 |
| IDE | 64.18 | 63.41 |
| CLI | 68.82 | 68.30 |

Die Lösung erfüllt 70 %, das Ziel 80 % bleibt offen. IDE und CLI liegen unter
den Release-Zielen. [Zusatzfälle](../../tests/Pl0.Tests/PCodeValidationTests.cs)
prüfen Werte unter Int32-Minimum, negativen Opcode und ungültige Pfade.
Ein vorkompilierter Aufrufer bestätigte alle 41 Fälle bytegenau
(20 erwartete Übersetzungsfehler, 21 Läufe). Ein separater Verbraucher prüfte
die fest vorgegebenen 68 Bytes, alle Kürzungen auf 0–67 Bytes, vier weitere
Fehler und angehängte Daten.

The solution clears 70% and remains below 80%. IDE and CLI miss release targets.
Added checks cover values below the Int32 minimum, a negative opcode and invalid paths.
A precompiled caller matched all 41 cases byte for byte (20 expected compile errors,
21 runs). A separate consumer checked the literal 68-byte vector, all prefixes of
length 0–67, four other faults and trailing data.

## Dokumentation und Governance / Documentation and governance

[T001–T006](tasks.md) erledigt, 11/11 Prüfpunkte. Öffentliche XML-Hilfe,
[Anleitung](../../docs/VM_INSTRUCTION_SET.md) und [Zuordnung](../../docs/TRACEABILITY_MATRIX.md)
betreffen die neue Schnittstelle. Zusätzlich zu G07 prüfte K Tastaturfokus,
ARIA-Ansicht für Hilfstechnik sowie Quickstart und PCodeSerializer mit axe und lynx.
Keine VoiceOver-Geräteprüfung oder Aussage zur vollständigen WCAG-2.2-AA-Konformität.

All six tasks and 11 checklist items are complete. Public XML help, the guide and
traceability cover the new API. K also checked keyboard focus, an ARIA accessibility
snapshot and both Quickstart and PCodeSerializer with axe and lynx.
No VoiceOver device verification or claim of full WCAG 2.2 AA conformance.

[NIST SSDF und CWE Top 25](../../docs/security/adr/0004-pcode-format.md) verlangen hier
begrenzte Eingaben und sicheres Ersetzen. Abbruch vor dem Ersetzen erhält das Ziel.
Vorlagen lokal geprüft. [Weitere Standards](plan.md) bleiben wie geplant.
ASVS und Zero Trust N/A für lokale Dateien ohne Dienst, AI-SBOM N/A bei reiner Werkzeugnutzung.

NIST SSDF and CWE Top 25 guide input limits and safe replacement. Cancellation before
replacement preserves the target. Templates were checked locally. Other standards
follow the plan. ASVS and Zero Trust are N/A for local files without services.
AI-SBOM is N/A for development tooling only.

## Lieferumfang in Zahlen / Delivery volume

`be3d280` → temporärer Git-Index / temporary Git index · 19:08 UTC ·
`git diff --cached --numstat be3d280` · `git log --no-merges be3d280..6d70b39`

| Nettovergleich / Net diff | Dateien / Files | Hinzu / Added | Entfernt / Deleted |
|---|---:|---:|---:|
| src/Pl0.Core | 2 | 318 | 0 |
| Tests / Tests | 4 | 428 | 0 |
| Übrige Dateien einschließlich Nachweisen / Remaining files including evidence | 52 | 3083 | 79 |
| Gesamt / Total | 58 | 3829 | 79 |

Ein Nicht-Merge-Commit, davon null Statistik-Commits. Die Differenz enthält
lokale Änderungen und schließt beide Berichte aus. Adapter, Dokumentation und
generierte Nachweise sind im Rest nicht einzeln erfasst. Dieser Rest ist keine
Kennzahl für Programmlogik. Bruttovolumen erst nach den Inhaltscommits bestimmbar.

One non-merge commit, zero statistics commits. The diff includes local changes
and excludes both reports. Adapter, documentation and generated evidence counts
are unavailable separately. The remainder cannot measure program logic.
Gross commit volume awaits content commits.

## Verlauf und Aufwand / Delivery history and effort

Erster Review-Commit `6d70b39` um 18:30 UTC, Messstand 19:08 UTC.
38 Minuten vergangen, aktive Arbeitszeit nicht gemessen. Build .200 abgebrochen.
Die Sandbox blockierte .202 und .207 vor Teststart. Der lokale Test im selben
Prozess belegte Rot und Grün. Seine .207-Zweigabdeckung von 75,70 % ist ein
früherer Stand als der unabhängige erfolgreiche Lauf K.

First review commit at 18:30 UTC, cutoff at 19:08 UTC. Elapsed time was 38 minutes.
Active time was unmeasured. Build .200 stopped. The sandbox blocked .202 and .207
before test execution. In-process tests established red and green. The .207 branch
coverage of 75.70% predates the successful independent rerun K.

**[L1](analysis.md) und Release-Übung / L1 and Release exercise.**
K verwendete `src/Pl0.Cli/bin/Release/net11.0/Pl0.Cli.dll` mit freien Zielen.
`compile SOURCE --out demo.asm` schreibt ASM. `compile SOURCE --emit cod --out demo-copy.asm > demo.cod`
vermeidet eine implizite Datei neben der Quelle. Die echte IDE-Komponente exportierte
ASM und COD mit simuliertem Dialog. `run-pcode` gab für alle vier Texte je 42 aus.

K used the Release CLI with unused paths. The first call writes ASM. The second
redirects COD and names the extra ASM output to avoid an implicit file beside the
source. The real IDE component exported ASM and COD through a simulated dialog.
The CLI loaded all four text files and printed 42 each time.

## Abschluss und Restpunkte / Closeout and remaining work

MergeAndSync · [Retrospektive / Retrospective](retrospective.md) · [PR #165](https://github.com/hindermath/TinyPl0/pull/165) · [Prüfung vor dem Merge](evidence/pre-merge.json) · [Nachweis nach dem Merge](evidence/post-merge.json)

Feature-PR ab be3d280 einschließlich Statistik und Nachweisen, 66 Dateien (+4292/−104). Windows, WSL2 und Linux wurden lokal nicht geprüft.

Am Stand 6cc626f4461575b8c1b554472748df2238de79aa bestanden die zehn Prüfungen. Die beiden Statistiken basieren auf de9e395. Nach der Hashprüfung wurde der CLI-Aufruf mit expliziter Ausgabedatei ergänzt und der Quickstart auf Release abgestimmt. Beide Beispieltests bestanden. Alle vier Textdateien aus CLI und IDE lieferten 42. Das unabhängige 68-Byte-Muster und alle Kürzungen stimmten. Fokus, ARIA, axe und lynx wurden auf acht Seiten geprüft. VoiceOver war nicht aktiv. Die 80-%-Grenze je Projekt gilt für Releases. Für diesen PR gilt das 70-%-Kriterium. Siehe Sicherheitscheckliste zum offenen Risiko. Copilot hatte kein Kontingent. Der genehmigte Admin-Merge ersetzte die fehlende Fremdfreigabe. Der Hauptzweig wurde auf faeec9b6fb5eeeaebe7c091b3f9527f489df7414 synchronisiert. Die Archivierung folgt in einem gesonderten PR. Keine Paketveröffentlichung.

Feature PR since be3d280 including statistics and evidence, 66 files (+4292/−104). No local Windows, WSL2 or Linux tests.

All ten gates passed at the head above. Both statistics use de9e395. After hash verification the CLI command gained a separate output path and the walkthrough was aligned with Release. Both example tests passed. All four CLI and IDE text exports printed 42. Independent byte and truncation checks passed. Focus, ARIA, axe and lynx checked on eight pages. VoiceOver was inactive. The 80% per-project threshold applies at release. The PR requires 70%. See the security checklist for the outstanding risk. Copilot had no quota. The approved admin merge covered the missing external approval. The main branch was synchronised to the merge commit above. Archival follows in a separate PR. No package release.
