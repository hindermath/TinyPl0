# TP1-03 · Planprüfung / Plan review

## Phasennachweis / Phase evidence

`plan-review` · `6d70b391399de29520ec6452d27fbf2f8d1b8436` · [Lauf / Run](autonomous-run-state.json) · [Plan](plan.md) · [Prüfvertrag / Gate contract](gate-requirements.json)

**Ergebnis** · Planprüfung 1/1 abgeschlossen. Der Zustandsprüfer bestätigt
`PlanReview`. Alle 7 Eingabeprüfsummen stimmen, 11/11 Prüfpunkte sind erfüllt.
TP1-02 ist abgeschlossen, TP1-03 zulässig. Keine offenen Planblocker.
Die Aufgabenliste folgt erst danach. Bei dieser Textprüfung entfällt
testgetriebene Entwicklung (TDD) bis zur ersten Logikänderung.

**Result** · Plan review 1/1 complete. State validation passed, all seven input
hashes match and all eleven checklist items pass. TP1-02 is complete and TP1-03
eligible. No open plan blockers. Task coverage follows task creation.
Test-driven development (TDD) starts with the first logic change.

## Abnahme und Risiken / Acceptance and risks

Abgleich von [Spezifikation](spec.md), [Übungen](quickstart.md) und
[Dateivertrag](contracts/pcode.md) mit dem Quellcode. Alle fünf Anforderungen
und drei Erfolgskriterien sind im Plan abgedeckt.

Checked the specification, exercises and file contract against source.
The plan covers all five requirements and three success criteria.

- **AC 1 · FR-001 · SC-001** · `src/Pl0.Cli/Program.cs` (125–213) schreibt mit
  `--out` ASM und mit `--emit cod` COD auf die Standardausgabe. `run-pcode`
  liest beide Texte vor dem Start. Die Übung ergibt jeweils `42`.
  `IdeMainView.RunCompiledCode` nutzt den Speicher. Prüfe beide Dateien aus
  `ExportCompiledCode` in der CLI. Kombiniere in `PCodeSerializer` jeweils
  `ToAsm` und `ToCod` mit `Parse(string)` und `Parse(TextReader, …)`.
  Vergleiche alle vier Folgen mit Int32-Feldern. Prüfe
  Opcodes 0–7, `Inc` als `Int`, Textgrenzen und bisherige öffentliche Aufrufe.

  The CLI writes ASM to the named file and COD to standard output. Load each
  text with run-pcode and expect 42. The IDE runs from memory. Check its two
  exports in the CLI. Compare both writers with both readers, including signed
  fields, opcodes, alias, limits and existing public calls.

- **AC 2 · FR-002–003 · SC-002** · Nur die geplanten Aufrufe
  `PCodeFile.SaveV1` und `LoadV1` wählen Version 1. Nach erneutem Öffnen
  68 Bytes, Modell, Reihenfolge und alle Bits vergleichen. Beide `Lit`
  verweisen auf Index 1 mit `3.75` (`400E000000000000` hex).
  Speicherplatz 3 und Sprungziel 1 bleiben ganzzahlig. Danach AC 1 wiederholen.
  Keine Sprachänderung oder Float64-Rechnung, null VM-Schritte.

  Only the planned file calls select version 1. Reopen the 68-byte file and
  compare model, order and every bit. Both literals reference entry 1 holding
  3.75. Slot 3 and jump target 1 stay integral. Repeat AC 1.
  No language change, Float64 arithmetic or VM steps.

- **AC 3 · FR-004–005 · SC-003** · Nachgerechnet ab Byte 0, je eine Änderung
  pro Kopie. Vergleiche Code und Position mit
  `PC_SIZE@6`, `PC_REF@46`, `PC_VERSION@4`, `PC_EOF@67`, `PC_MODEL@50`.
  Vor Speicheranforderung beide Anzahlen und `14 + 9 × (N + C)` prüfen.
  Höchstens 180 014 Bytes. Kein Teilergebnis, Textwechsel oder VM-Schritt.
  Bei Abbruch vor dem Ersetzen und bei Schreibfehler Zielbytes und Einstellungen
  vergleichen. Nur die eigene Hilfsdatei entfernen.

  Recalculated each error offset from byte zero, one change per copy.
  Bound both counts and total size before allocation. Maximum 180,014 bytes.
  No partial result, text fallback or VM step. On cancellation before replacement
  or write failure verify unchanged target bytes and settings. Remove only the
  temporary file created by this operation.

## Prüfungen und Abhilfe / Gate review and remediation

Befehle, Reihenfolge und Plattform stimmen für alle zehn Prüfungen.
Für jede Prüfung gilt `Applicable` auf `macOS arm64` mit .NET 11 und C# 15.
Nur statisch geprüft. Der Koordinator führt die Prüfungen unter `MergeAndSync`
aus und dokumentiert sie in `evidence.md`.

All ten commands, order and platform match the contract. Each applies on
macOS arm64. This was a static review. The coordinator runs and records the checks.

G01–G04 · `dotnet test tests/Pl0.Tests/Pl0.Tests.csproj --filter` mit den
Filtern im Plan / with the filters in the plan.

| ID | Befehl oder Test / Command or test | Abnahmeregel / Acceptance rule |
|---|---|---|
| G01 | `FirstFormatRoundTrip` | Echte Datei, erst erwarteter Fehler, dann Erfolg. Kompilierfehler zählen nicht. / Real file, expected failure then pass. Build errors do not count. |
| G02 | `PCodeValidationTests` | Fünf Einzeldefekte und sicheres Schreiben / Five isolated faults and safe writes |
| G03 | `PCodeFormatTests` | Letzter gültiger Index, Übergröße, negative Null, verschiedene NaN-Bits / Last valid index, oversize, negative zero, distinct NaN bits |
| G04 | `CatalogCasesTests`, `VmCompatibilityTests`, `PCodeCompatibilityTests` | Alle drei Klassen und 41 unveränderte Fälle samt Diagnosen / All three classes and 41 unchanged cases with diagnostics |
| G05 | `dotnet test TinyPl0.sln --collect:"XPlat Code Coverage"` | Gesamte Regression, Abdeckung im Bericht ≥ 70 %, Ziel 80 % / Full regression, verify reported coverage ≥ 70%, target 80% |
| G06 | `docfx docfx.json` | Anleitung und öffentliche XML-Hilfe erzeugen / Generate guide and public XML help |
| G07 | `npm run test:docs:a11y` | Playwright, axe und lynx, WCAG 2.2 AA / Playwright, axe and lynx, WCAG 2.2 AA |
| G08 | `pwsh -NoProfile -File scripts/scan-agent-secrets.ps1 -WorkspaceRoot . -FailOnHigh` | Prüfumfang und hohe Treffer prüfen / Verify scope and high findings |
| G09 | `pwsh -NoProfile -File scripts/Test-NuGetPackages.ps1` | Unabhängiger Aufrufer für Core und VM / Independent Core and VM consumer |
| G10 | `gh pr checks --required` | Pflichtprüfungen der geprüften PR-Revision belegen / Verify required checks for the reviewed PR revision |

**R1 · Testauswahl / Test selection** · G01–G03 und die letzte Klasse in G04
sind geplant. Das Testteam prüft die Treffer pro Klasse. Bestehende Tests
können eine fehlende Klasse im kombinierten Filter verdecken.

G01–G03 and the last G04 class are planned. The test team checks matches per
class because existing tests can hide a missing class in the combined filter.

**R2 · Dokumentation / Documentation** · Vor G07 in PowerShell
`$env:MANAGE_DOCS_SERVER='1'` setzen. Nur dann startet
[`docfx-a11y.spec.mjs`](../../tests/a11y/docfx-a11y.spec.mjs) den lokalen
Server und lynx. Das VM-Team ergänzt Anleitung und neue API in beiden
Seitenlisten und prüft Tastatur und VoiceOver. Derzeit fehlt die Übung 009
in `docfx.json`. Bei Veröffentlichung einbinden und Links prüfen.

Set the variable above before G07 to enable the local server and lynx.
The VM team adds the guide and new API to both page lists and checks keyboard
and VoiceOver access. Include the currently unlisted 009 exercise and verify
its links if published.

**Sicherheit / Security** · NIST SSDF und CWE Top 25 gelten für Größen,
Verweise und Dateierhalt. Die Zuordnung im [Plan](plan.md) gilt fort.
ASVS und Zero Trust N/A bei lokalen Dateien ohne Dienst, AI-SBOM N/A bei KI
als Werkzeug. / Apply NIST SSDF and CWE Top 25 to bounds, references and file
preservation. Retain the plan’s security matrix. ASVS and Zero Trust are N/A
for local files without services. AI-SBOM is N/A for tooling only.
