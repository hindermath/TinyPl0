# TP1-03 · Aufgabenanalyse / Task analysis

## Phasennachweis / Phase evidence

`analyze` · 1/1 · macOS arm64 · .NET 11 / C# 15 · `6d70b391399de29520ec6452d27fbf2f8d1b8436`

**Critical 0 · High 0 · Medium 0 · Low 1**

Der [Lauf](autonomous-run-state.json) ist gültig (`Analyze`, `Active`). Alle acht
Eingabeprüfsummen und die Aufgabenprüfsumme stimmen. 11/11 Prüfpunkte erfüllt.
Erster Durchgang vom [Auftrag](../../requirements/intakes/archive/Lastenheft_PCode_Format_Extensions.009-pcode-format-extensions.md)
zu den Aufgaben, zweiter zurück über Quellcode, Dateivertrag und Prüfplan.
Keine offenen Widersprüche, Mehrdeutigkeiten, Doppelanforderungen oder
Verfassungskonflikte. Keine Korrektur vor der Umsetzung erforderlich.

Run state validation passed. All eight input hashes and the task hash match.
All 11 checklist items pass. The first pass traced the intake to tasks.
The reverse check used source, file contract and planned checks. No unresolved
conflicts, ambiguities, duplicate requirements or constitution violations.
No remediation is required before implementation.

## Rückverfolgung / Traceability

[Spezifikation / Specification](spec.md) · [Plan](plan.md) · [Aufgaben / Tasks](tasks.md)

| Abnahme / Acceptance | Anforderung und Erfolg / Requirement and success | Aufgaben / Tasks | Prüfungen / Checks |
|---|---|---|---|
| US1 · AC 1 | FR-001, FR-002, SC-001 | T005 | G04–G05, G09 |
| US2 · AC 2 | FR-002, FR-003, FR-004, SC-002 | T001–T004 | G01–G03 |
| US3 · AC 3 | FR-004, FR-005, SC-003 | T003–T004 | G02–G03 |
| Alle Übungen / All exercises | FR-001–005, SC-001–003 | T006 | G06–G07 |

8/8 Kriterien (100 %) und 6/6 Aufgaben zugeordnet. T001 vor T002, T003 vor
T004, danach Textvergleich und Dokumentation. Keine parallelen Aufgaben.

All eight criteria and all six tasks map both ways. Each test precedes its
implementation, followed by text compatibility and documentation. No parallel tasks.

## Gegenprüfung / Cross-check

- **AC 1** · [PCodeSerializer](../../src/Pl0.Core/PCodeSerializer.cs) schreibt ASM
  mit `ToAsm` und COD mit `ToCod`. Beide Texte mit `Parse(string)` und
  `Parse(TextReader, …)` vergleichen. Int32, Opcodes 0–7, `Inc` als `Int`,
  Textgrenzen und öffentliche Aufrufe bleiben erhalten. [Katalog](../../tests/data/expected/catalog/cases.json)
  mit 41 Fällen, davon 21 zur Ausführung. Die [IDE](../../src/Pl0.Ide/IdeMainView.cs)
  startet mit `RunCompiledCode` aus dem Speicher. Beide Dateien aus
  `ExportCompiledCode` lädt die [CLI](../../src/Pl0.Cli/Program.cs) mit
  `run-pcode`. Erwartete Ausgabe der Übung jeweils `42`.

  Compare both writers with both readers. Preserve integer fields, opcodes,
  alias, limits and public calls. Of 41 cases, 21 request execution. The IDE
  runs from memory. Load both exports in the CLI. Expect 42 for each run.

- **AC 2** · Nur die geplanten Aufrufe `PCodeFile.SaveV1` und `LoadV1` wählen
  Version 1 je Vorgang. Nach erneutem Öffnen 68 Bytes, Modell Float64 und
  alle Bits von `1.5` und `3.75` vergleichen. Beide `Lit` wählen Eintrag 1
  (`400E000000000000` hex). Speicherplatz 3 und Sprungziel 1 bleiben ganzzahlig.
  Keine Sprachänderung, Gleitkommarechnung oder Ausführung auf der virtuellen Maschine (VM).

  Opt in per file call. Reopen the 68-byte file and compare version, model,
  order, all value bits and both references to entry 1. Slot 3
  and jump target 1 stay integral. No language changes, float arithmetic or VM execution.

- **AC 3** · [Dateivertrag](contracts/pcode.md) ab Byte 0 nachgerechnet.
  `14 + 9 × (4 + 2) = 68`. Je höchstens 10 000 Befehle und Konstanten
  vor Speicheranforderung, zusammen höchstens 180 014 Bytes. Einzelfehler
  `PC_SIZE@6`, `PC_REF@46`, `PC_VERSION@4`, `PC_EOF@67`, `PC_MODEL@50`.
  Keine Teildaten, kein Textfallback, null VM-Schritte. Bei Schreibfehler
  oder Abbruch vor dem Ersetzen Zielbytes und Einstellungen vergleichen.

  Recalculated all five offsets from zero. Bound both counts before allocation.
  No partial data, text fallback or VM steps. Check unchanged bytes and settings
  on write failure or cancellation before replacement.

## Befund und Übergabe / Finding and handoff

**L1 · Low · [Klärung](clarifications.md), CLI** · Ohne `--out` schreibt
[`compile`](../../src/Pl0.Cli/Cli/CliOptionsParser.cs) auch bei `--emit cod`
eine zusätzliche ASM-Datei neben der Quelle. T005 folgt bereits dem
[Quickstart](quickstart.md) mit freiem `--out demo-copy.asm` und `> demo.cod`.
Diese vollständige Form für T006 übernehmen.

Without an output path the shorter command also writes ASM beside the source.
T005 already uses the Quickstart’s separate unused ASM path and redirects COD.
Keep that form in T006.

Alle zehn Zeilen im [Prüfvertrag](gate-requirements.json) stimmen in Reihenfolge,
Befehlsteilen und Plattform mit Plan und Aufgaben überein. Alle gelten auf
macOS arm64. G01 verlangt einen kompilierbaren, zunächst fehlschlagenden Test.
Bei G04 Treffer für jede der drei Klassen prüfen. NIST SSDF und CWE Top 25
gelten für Eingabegrenzen und Dateierhalt. Weitere Zuordnung gemäß Plan § Sicherheit.
Nur Textprüfung, TDD hier N/A bis zur Logikänderung. Umsetzung 0/6.
Der Koordinator führt G01–G10 aus. Hier lief keine dieser Prüfungen.

All ten applicable checks match in order, command tokens and platform.
G01 needs a test that builds and fails for the intended reason. Verify all
three classes in G04. Apply the plan’s security scope to input bounds and file
preservation. Text review only. Test-driven development starts with logic changes.
Implementation remains at 0/6. The coordinator owns all ten checks. None ran here.
