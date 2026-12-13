# TP1-03 · Anforderungscheckliste / Requirements checklist

**Erstellt / Created** 2026-12-13 · `speckit.checklist`

**Ziel / Purpose** Decken [Spezifikation / Specification](../spec.md) und
[Klärungen / Clarifications](../clarifications.md) alle vier Anforderungen (FR)
und drei Abnahmekriterien (AC) des [Lastenhefts / Intake](../../../requirements/intakes/archive/Lastenheft_PCode_Format_Extensions.009-pcode-format-extensions.md) ab?

Do the specification and clarifications cover all four requirements (FR) and three acceptance criteria (AC) in the intake?

## Standard und Auswahl / Default and selection

- [x] CHK001 Bleibt für ASM und COD dieselbe Befehlsfolge mit ganzzahliger Ebene und ganzzahligem Argument (Int32) vorgeschrieben?
  Do both text formats require the same instruction sequence with Int32 levels and arguments? [Vollständigkeit / Completeness · FR-001, AC 1]
- [x] CHK002 Sind Opcodes 0–7, `Inc` als Lesename für `Int`, Textgrenzen, öffentliche Aufrufe und die erwarteten Ausgaben und Diagnosen aller 41 Katalogfälle geschützt?
  Are opcodes 0–7, the `Inc` alias for `Int`, text limits, public APIs and expected outputs and diagnostics for all 41 cases preserved? [Konsistenz / Consistency · FR-001, SC-001, Entscheidung / Decision 1]
- [x] CHK003 Verlangt jedes versionierte Lesen und Schreiben eine ausdrückliche Wahl, unabhängig von Dateiendung und Dialekt? Bleibt der nächste Standardaufruf unverändert?
  Does each versioned read and write require explicit selection regardless of suffix or dialect? Is the next default call unchanged? [Klarheit / Clarity · FR-002, AC 1–2, Entscheidung / Decision 2]

## Dateiinhalte und Grenzen / File contents and limits

- [x] CHK004 Sind nach Schließen und erneutem Öffnen Version, Zahlenmodell, Befehlsfolge und alle 64 Bits jeder Konstante einschließlich `3.75` exakt vergleichbar?
  After closing and reopening, must the version, numeric model, instruction order and all 64 bits of each constant including `3.75` match exactly? [Messbarkeit / Measurability · FR-002–003, SC-002, AC 2]
- [x] CHK005 Unterscheidet die Übung mit zwei Konstanten beide Verweise auf den letzten Eintrag von Speicherplatz 3 und Sprungziel 1? Bleiben alle Verweise und Adressen ganzzahlig?
  Does the two-constant exercise distinguish both references to the last entry from slot 3 and jump target 1? Are all references and addresses integers? [Abdeckung / Coverage · FR-003, AC 2, Entscheidung / Decision 3]
- [x] CHK006 Ist Float64 auf Dateien begrenzt, ohne neue Rechenarten, Sprachänderungen oder Ausführung auf der virtuellen Maschine (VM)?
  Is Float64 limited to files with no new arithmetic, language changes or virtual machine (VM) execution? [Umfang / Scope · FR-004, AC 2, Entscheidung / Decision 2]

## Fehler und Abbruch / Errors and cancellation

- [x] CHK007 Sind Höchstgröße und letzter gültiger Verweis berücksichtigt? Sind Größen und Überläufe vor der Speicheranforderung zu prüfen, alle Felder vor der Übergabe, ohne Teilprogramm oder Rückfall auf Text?
  Are the maximum size and last valid reference covered? Must size and overflow checks precede allocation and full validation precede handoff, with no partial program or text fallback? [Grenzfälle / Boundaries · FR-004, US3, Entscheidung / Decision 4]
- [x] CHK008 Fordert jeder Einzelfehler bei Größe, Verweis, Version, abgeschnittenen Daten und widersprüchlichem Zahlenmodell einen stabilen Code, die Feldposition oder das erste fehlende Byte und null VM-Befehle?
  For each invalid size, bad reference, unknown version, truncated file or conflicting model, are a stable code, the field position or first missing byte and zero VM instructions required? [Messbarkeit / Measurability · FR-004, SC-003, AC 3]
- [x] CHK009 Sind bei Fehler und Abbruch unveränderte Dateibytes und bestätigte Einstellungen gefordert? Bleiben Beispiele, Protokolle und Diagnosen frei von privaten Daten?
  Must failure and cancellation preserve file bytes and confirmed settings? Must examples, logs and diagnostics exclude private data? [Sicherheit / Security · FR-005, SC-003, AC 3]

## Übungen und Nachweise / Exercises and evidence

- [x] CHK010 Trennen die zweisprachigen Übungen die vorhandenen Textwege vom geplanten Dateitest?
  Do the bilingual exercises distinguish existing text paths from the planned file test? [Konsistenz / Consistency · Quickstart, AC 1–3]

  - [CLI](../../../src/Pl0.Cli/Program.cs) · Mit dem [Quellpfad / Source path](../../../tests/data/pl0/valid/feature_output_bangstmt.pl0) für `SOURCE` erzeugen `compile SOURCE --out demo.asm` und `compile SOURCE --emit cod > demo.cod` die Texte. `run-pcode demo.asm` und `run-pcode demo.cod` sollen jeweils `42` ausgeben.
    Replace `SOURCE` with the source path. The first command writes ASM, the second redirects COD. Run each file with the commands above. Expect `42` twice.
  - [IDE](../../../src/Pl0.Ide/IdeMainView.cs) · `RunCompiledCode` nutzt die Übersetzung im Speicher. Beide Ausgaben von `ExportCompiledCode` prüft die CLI.
    `RunCompiledCode` uses the in-memory compilation. The CLI checks both exports from `ExportCompiledCode`.
  - [PCodeSerializer](../../../src/Pl0.Core/PCodeSerializer.cs) · Für `ToAsm` und `ToCod` sind je `Parse(string)` und `Parse(TextReader, …)` vorgesehen. Nur der geplante Dateitest deckt Float64 ab.
    Each writer pairs with both parsers. Only the planned file test covers Float64.

- [x] CHK011 Fordert der Nachweis Entwurf, Testfälle und barrierefreien Text auf Deutsch und Englisch mit Revision, Eingabe, Soll, Ist und Grenzen?
  Does the evidence require a design, test cases and accessible German and English text with revision, input, expected and actual results and limits? [Nachvollziehbarkeit / Traceability · Lastenheft / Intake § Evidence, Spec § Local acceptance and evidence]

## Phasennachweis / Phase evidence

`checklist` · macOS arm64 · `6d70b391399de29520ec6452d27fbf2f8d1b8436`

Alle fünf Eingabeprüfsummen stimmen mit dem [Laufstatus / Run state](../autonomous-run-state.json) überein.
TP1-02 abgeschlossen, TP1-03 zugelassen. Alle 4 Anforderungen und 3 Abnahmekriterien sind abgedeckt.
11 von 11 Punkten erfüllt. NIST SSDF und CWE Top 25 gelten für die Eingabeprüfung.
Nur Text und Quellen geprüft. Testgetriebene Entwicklung ist bis zur nächsten Logikänderung N/A.
Die zehn Produktprüfungen G01–G10 bleiben beim Koordinator.

All five input hashes match the run state. TP1-02 is complete and TP1-03 eligible.
All 4 requirements and 3 acceptance criteria are covered. All 11 items passed.
NIST SSDF and CWE Top 25 apply to input validation. Text and source review only.
Test-driven development is N/A until logic changes. The coordinator owns product checks G01–G10.
