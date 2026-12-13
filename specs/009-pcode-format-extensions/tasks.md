# TP1-03 · Aufgaben für versionierten P-Code / Versioned P-code tasks

## Phasennachweis / Phase evidence

`tasks` · [Lauf / Run](autonomous-run-state.json) · `6d70b391399de29520ec6452d27fbf2f8d1b8436`

[Auftrag / Intake](../../requirements/intakes/archive/Lastenheft_PCode_Format_Extensions.009-pcode-format-extensions.md) · [Spezifikation / Specification](spec.md) · [Plan](plan.md) · [Planprüfung / Plan review](plan-review.md) · [Prüfvertrag / Gate contract](gate-requirements.json)

Laufstatus gültig, 8/8 Eingabeprüfsummen bestätigt, 11/11 Prüfpunkte erfüllt.
Die Liste deckt drei Abnahmen und zehn geplante Prüfungen ab. Produktprüfungen
hier N/A, da nur Text entsteht. Nach Aufgabenanalyse T001 bis T006 in Reihenfolge
bearbeiten. Float64 bleibt auf Dateien beschränkt. Sprache und Rechnung bleiben gleich.

Run state valid, all eight input hashes and eleven checklist items verified.
The list covers three acceptance cases and ten planned checks. Product tests are
N/A for this text phase. After task analysis work through T001 to T006 in order.
Float64 is file-only. Language and arithmetic stay unchanged.

## US2 · Datei exakt wieder öffnen / Reopen an exact copy

FR-002, FR-003 · AC 2 · SC-002 · G01, G03 · [Übung / Quickstart](quickstart.md)

- [X] T001 Schreibe in `tests/Pl0.Tests/PCodeFormatTests.cs` zuerst den xUnit-Test `[Fact] FirstFormatRoundTrip`.
  Speichere die vier Übungsbefehle mit 1.5 und 3.75, schließe die echte Datei und öffne sie neu.
  Prüfe 68 Bytes, Version 1, Float64, Reihenfolge, alle Wertbits, beide Lit-Verweise auf Eintrag 1
  (3.75), Speicherplatz 3 und Sprungziel 1. Testgetrieben (TDD) zählt nur das fehlende Verhalten als Rot.
  Write this test first. Save, close and reopen the exercise file. Check length, version, model,
  order, exact bits, both references and integer addresses. The test must build and fail for the intended reason.

- [X] T002 Ergänze in `src/Pl0.Core/PCodeDocument.cs` und `src/Pl0.Core/PCodeFile.cs` nur die für Grün nötige Dateifunktion.
  Wähle `PCodeFile.SaveV1` und `LoadV1` je Aufruf. Trenne unveränderliche Konstanten von ganzzahligen
  Feldern nach [Datenmodell / Data model](data-model.md). Keine Erkennung per Endung, null Schritte der virtuellen Maschine (VM).
  Add the minimum to pass the unchanged test. Opt in per call. Keep immutable value bits separate
  from integer fields. No suffix detection or virtual machine (VM) execution.

## US3 · Fehler vor dem Start erkennen / Detect errors before startup

FR-004, FR-005 · AC 3 · SC-003 · G02, G03 · [Dateivertrag / File contract](contracts/pcode.md)

- [X] T003 Prüfe in `tests/Pl0.Tests/PCodeValidationTests.cs` je Kopie einen Fehler ab Byte 0.
  Erwarte bei Übergröße, falschem Verweis, falscher Version, Kürzung und Modellkonflikt der Reihe nach
  `PC_SIZE@6`, `PC_REF@46`, `PC_VERSION@4`, `PC_EOF@67`, `PC_MODEL@50`.
  Prüfe Abbruch und Schreibfehler. Ergänze vor der Logik in `PCodeFormatTests.cs` Höchstgröße,
  Überlauf, letzten gültigen Index, Int32-Vorzeichen, negative Null und verschiedene NaN-Bitmuster.
  Test one fault per copy against the five codes and offsets in order. Cover cancellation and write
  failure. Test size limits, overflow, last index, sign extension, negative zero and distinct NaN bits first.

- [X] T004 Setze die Prüfungen in `src/Pl0.Core/PCodeFile.cs` um und wiederhole die Tests unverändert.
  Begrenze beide Anzahlen vor Zuteilung auf je 10 000. Prüfe `14 + 9 × (N + C)` in 64 Bit
  (maximal 180 014 Bytes), Kopf, Feldrollen, Ziele und exaktes Ende. Keine Teildaten, Textausweichlösung
  oder VM-Schritte. Schreibe exklusiv in eine Nachbardatei, leere den Puffer, schließe und prüfe Abbruch
  vor atomarem Ersetzen. Bei Fehler oder Abbruch nur die eigene Hilfsdatei entfernen. Zielbytes und Einstellungen bleiben gleich.
  Apply the same bounds and field checks before writing and while reading. Check counts before allocation
  and reject overflow or extra bytes. Return no partial data, text fallback or VM steps. Flush and close
  a private sibling file before checking cancellation and replacing atomically. On failure or cancellation
  remove only that temporary file and verify unchanged target bytes and settings.

## US1 · Textkompatibilität / Text compatibility

FR-001, FR-002 · AC 1 · SC-001 · G04, G05

- [X] T005 Belege in `tests/Pl0.Tests/PCodeCompatibilityTests.cs` den Standard auch nach V1.
  Kombiniere in `PCodeSerializer` jeweils `ToAsm` und `ToCod` mit `Parse(string)` und `Parse(TextReader, …)`.
  Vergleiche alle Int32-Befehle, Opcodes 0–7, `Inc` als `Int`, Textgrenzen und öffentliche Aufrufe.
  Prüfe laut Quickstart beide CLI-Texte und beide IDE-Exporte (`ExportCompiledCode`) mit `run-pcode`.
  `RunCompiledCode` nutzt den Speicher. Erwarte jeweils `42`. Erhalte alle 41 Katalogausgaben und Diagnosen.
  After V1 compare both text writers with both readers, including the alias, limits and existing APIs.
  Run both CLI files and both IDE exports in the CLI. Run the in-memory compilation in the IDE.
  Expect 42 each time and unchanged results and diagnostics for all 41 cases.

## Dokumentation und Abnahme / Documentation and acceptance

- [X] T006 Aktualisiere `docs/VM_INSTRUCTION_SET.md`, `docs/TRACEABILITY_MATRIX.md` und öffentliche XML-Hilfe.
  Erkläre die vier Übungswege und Entscheidungen auf Deutsch, dann Englisch (B2). CS1591 bleibt aktiv.
  Prüfe Links in `docfx.json`, Anleitung und API in beiden Listen von `tests/a11y/docfx-a11y.spec.mjs`.
  Belege WCAG 2.2 AA in `docs/accessibility/009-pcode.md`. Ergänze die Entwurfs- und Sicherheitsnachweise unten.
  Update the guide, traceability and complete public XML help. Explain all four exercises and design choices
  in German then English. Keep CS1591 enabled. Check links and both page lists. Record accessibility,
  architecture and security evidence.

**T006 · NIST SSDF, CWE Top 25** · Begründe speichersicheres C# 15, Dateigrenze, Speicherbedarf
und Risiken in `docs/architecture/adr/0005-pcode-format.md`. Aktualisiere unter `docs/security/`
`adr/0004-pcode-format.md`, Bedrohungsmodell (STRIDE/CAPEC), arc42, Checkliste und Qualitätsszenarien
gemäß Plan. Prüfe Eingaben nach OWASP, verwende synthetische Daten und melde keine privaten Inhalte.
ASVS, Zero Trust, C3A/C5 N/A bei lokalen Dateien ohne Dienst. AI-SBOM N/A bei KI nur als Werkzeug.
Bei geänderter Grenze neu prüfen.

Record memory-safe C# 15, file boundaries, memory cost and risks in the decision above.
Update the security decision, threats, controls and scenarios listed in the plan. Apply OWASP input
guidance and keep private data out of diagnostics. Use synthetic data. Service and cloud controls
are N/A for local files and AI-SBOM is N/A for tooling only. Reassess if scope changes.

### Koordinator / Coordinator · MergeAndSync

Alle zehn Prüfungen gelten in Planreihenfolge auf macOS arm64 mit .NET 11.
Der Koordinator erfasst Ausgangsstand, Rot, Grün und Regression in `evidence.md`
mit Revision, Befehl, Eingabe, Soll, Ist, Exitcode und Grenzen. Vor jedem Build und Test
einmal Build in `src/Pl0.Ide/Pl0.Ide.csproj` erhöhen, drei Versionsfelder abgleichen
(Minor 9, Patch nach Commit) und `docs/ide-worklog.md` pflegen.

All ten checks apply in plan order on macOS arm64. The coordinator records baseline,
red, green and regression with revision, command, input, expected and actual results,
exit code and limits. Increment Build once before each build and test. Align all three
version fields and record the change.

G01–G04 · `dotnet test tests/Pl0.Tests/Pl0.Tests.csproj --filter` mit dem jeweiligen
Filter unten. Treffer je Klasse belegen. / Use each filter below and verify matches per class.

| Prüfung / Check | Abnahme nach Plan / Acceptance per plan |
|---|---|
| G01 | `FullyQualifiedName~FirstFormatRoundTrip` · Rot und Grün / red and green |
| G02 | `FullyQualifiedName~PCodeValidationTests` · fünf Einzelfehler / five isolated faults |
| G03 | `FullyQualifiedName~PCodeFormatTests` · Bits und Grenzen / bits and limits |
| G04 | `"FullyQualifiedName~CatalogCasesTests\|FullyQualifiedName~VmCompatibilityTests\|FullyQualifiedName~PCodeCompatibilityTests"` |
| G05 | `dotnet test TinyPl0.sln --collect:"XPlat Code Coverage"` · mindestens 70 %, Ziel 80 % / minimum 70%, target 80% |
| G06 | `docfx docfx.json` · Anleitung und API / guide and API |
| G07 | `$env:MANAGE_DOCS_SERVER='1'` vor / before `npm run test:docs:a11y` · Playwright/axe, lynx, Tastatur / keyboard, VoiceOver |
| G08 | `pwsh -NoProfile -File scripts/scan-agent-secrets.ps1 -WorkspaceRoot . -FailOnHigh` |
| G09 | `pwsh -NoProfile -File scripts/Test-NuGetPackages.ps1` · unabhängiger Aufrufer / independent consumer |
| G10 | `gh pr checks --required` · geprüfte Revision / reviewed revision |

Nur der Koordinator prüft `dotnet list package --outdated`, begründet Updates oder Bindungen
in `docs/security/dependency-audit.md` und belegt SBOM, SLSA, OpenSSF Scorecard und bei bekannten
Schwachstellen VEX in `docs/security/supply-chain-evidence.md`. Für den Pull Request Zweck,
Projekte, Tests und API-/Konfigurationsfolgen erfassen. Bei Abweichungen oder fehlenden Belegen
stoppen. Lieferumfang und Index exakt prüfen, `PreMerge.json` und `PostMerge.json` laut Plan validieren.
Git, Statistik mit Vorschau auf gleicher Revision, Freigabe und Lieferung bleiben beim Koordinator.

Only the coordinator reviews package currency, records update or pin decisions and supplies the
listed delivery evidence. Use VEX for known vulnerabilities. Record purpose, projects, tests,
API and configuration impact for review. Stop on drift or missing proof. Verify the exact delivery
set, index and both gate records per plan. The coordinator owns Git, statistics with a same-revision
preview, approval and delivery.
