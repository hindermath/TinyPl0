# TP1-02 · Analyse der VM-Aufgaben / VM task analysis

**Critical 0 · High 0 · Medium 0 · Low 0**

Zwei Prüfgänge stimmen überein. Alle Anforderungen sind prüfbar. Keine
Widersprüche zur Projektverfassung, Unklarheiten, Doppelungen oder Aufgaben
ohne Zuordnung. **Keine Korrektur der Planungsunterlagen nötig.** Der
bestehende VM-Code braucht die bereits geplanten Änderungen.

Both passes agree. All requirements are testable. No constitution conflicts,
ambiguities, duplicates or unmapped tasks. **No planning edits needed.**
The existing VM still needs the planned changes.

## 1. Vom Auftrag zur Aufgabe / From requirement to task

[Lastenheft / Intake](../../requirements/intakes/archive/Lastenheft_VM_Numeric_Architecture.008-vm-numeric-architecture.md)
· [Spezifikation / Specification](spec.md#L51) · [Plan](plan.md#L19)
· [Aufgaben / Tasks](tasks.md#L13) · [Prüfliste / Checklist](checklists/requirements.md)

Die Tabelle verbindet die vier Aufträge mit Szenario (US), Anforderung (FR),
Abnahme (AC), Erfolgskriterium (SC) und Prüfpunkten (CHK).

The table links the four requests to user stories, requirements, acceptance
checks, success criteria and checklist items, in that order.

| Auftrag / Request | US | FR | AC | SC | CHK | Aufgaben / Tasks |
|---|---|---|---|---|---|---|
| 1 Rahmenschutz / Frame protection | US1 | FR-001, FR-002 | AC2 | SC-002 | 001–006, 013 | T002, T003 |
| 2 Typ erhalten / Preserve type | US1 | FR-003 | AC1 | SC-001 | 007–008, 011, 013 | T004 |
| 3 Kopien / Snapshots | US3 | FR-004 | AC3 | SC-003 | 009 | T005 |
| 4 Ganzzahlen / Integers | US2 | FR-005 | AC4 | SC-004 | 010–012 | T001, T003 |
| Gesamtnachweis / Combined evidence | US1–US3 | FR-001–005 | AC1–AC4 | SC-001–004 | 014 | T006 |

**Abdeckung / Coverage** · 5/5 FR + 4/4 SC = 100 % · 3/3 US · 4/4 AC · 14/14 CHK · 6/6 Aufgaben zugeordnet / tasks mapped.

## 2. Gegenprüfung / Reverse check

Die Reihenfolge T001 bis T006 erhält den Vergleichsstand vor der ersten Änderung.
Die [Klärungen](clarifications.md), das [Modell](data-model.md) und der
[Vertrag](contracts/numeric.md) ergeben für die [Übung](quickstart.md) in
`Run` und `Step` dieselben Sollwerte.

- **T001, T003** · 41 eindeutige Katalogfälle nachgezählt, 20 Übersetzungsfehler
  und 21 Läufe mit Endzustand. Unveränderten Aufrufer separat prüfen.
  B=1 und drei Datenwerte erzeugen keinen Rahmen. Ohne Rahmen bleiben Plätze
  1–3 nutzbar und 7+2 ergibt einmal 9 und `Halted`.
- **T002, T003** · Erst die Reservierung durch `Int` schützt den Hauptbereich.
  `Cal` schützt sofort drei Plätze oberhalb der Stapelspitze T. Nur die
  Aufrufverwaltung ändert Steuerplätze und gibt bei Rückkehr nur den eigenen
  Rahmen frei. Die Basen 1, 4, 7 mit Versatz 0–2 ergeben neun Ziele.
  Auch 1+3 und 1+6 treffen geschützte Plätze. Vor jeder Wirkung tatsächliche
  Quellen und Ziele in 64 Bit gegen Grenzen und alle aktiven Rahmen prüfen.
  Das umfasst `Sto`, `Lit`, beide Seiten von `Lod`, Eingabe, Rechenergebnisse,
  `Jpc` und Ausgabe. Fehlende Operanden nie aus dem Aufrufer holen.
- **T002–T004** · Beim ersten verbotenen Speichern gilt P=2, Zähler=3,
  beim frühen `Lit` nach `Cal` P=2, Zähler=2. Nur das Holen zählt.
  Einmal `StackFault` 99, weitere Schritte unverändert. Kein Schreiben,
  Entfernen, Eingabeabruf oder Protokoll. Basis B, T, Typen, Werte und
  Ausgabe bleiben gleich. Heute schreibt [Sto](../../src/Pl0.Vm/VmExecutionSession.cs#L215)
  vor dem Protokoll. Eine alte Zustandskopie allein beweist keinen Schreibschutz.
  Gemäß [R1](plan-review.md) den Hostfehler 211 an Datenplatz 4 mit Quelle 5
  prüfen. Format 97, Eingabeende 98 und Abbruch 210 vor dem Holen getrennt prüfen.
- **T004, T005** · Nur der Testadapter transportiert `double 3.75` über
  Eingabe, Platz 10 und Laden genau einmal zur Ausgabe. Keine Rechnung,
  Umwandlung oder Formaterweiterung. Ganzzahlige Rückkehr (P,B,T) zuerst
  (5,4,6), dann (2,1,3). Danach wieder `Int32` und `IPl0Io`. Kopien vor
  Befehl 10 ändern, weitergehen und neu starten. Aufnahme und Vergleichslauf
  müssen unverändert bleiben.

**English**

T001 to T006 run in order. The baseline comes first. The decisions, model and
contract give the same expected results for full runs and single steps.

- **T001, T003** · Counted 41 distinct cases, 20 compile failures and 21 runs
  with final states. Check the unchanged caller separately. Base 1 and three
  data values create no frame. Unframed slots 1–3 stay usable. Expect one 9
  and a normal halt for 7+2.
- **T002, T003** · Main needs an actual header reservation. Calls protect three
  slots immediately above T. Only call management changes them and releases
  its own frame. Check all nine slots and both aliases above. Check every
  resolved source and target in 64 bits against bounds and all live frames
  before effects, including implicit writes and operand use. Never borrow
  missing operands from the caller.
- **T002–T004** · Count one fetch at each fault position above. Expect one
  diagnostic 99 and stable repeated steps. Preserve B, T, typed slots and
  output. No write, pop, input call or trace. Today the store precedes tracing.
  A saved snapshot alone cannot prove that no write occurred. Test host fault
  211 on valid slot 4 from slot 5. Separate format, end of input and cancellation.
- **T004, T005** · Test I/O alone carries double 3.75 through slot 10 to one
  identical output. Exclude arithmetic, conversion and format changes. Check
  both integer return states above and the next integer run. Edit copies before
  instruction 10, step and restart. Compare the saved state and an untouched run.

## Phasennachweis / Phase evidence

`analyze` · 1/1 · `564894b5ad994fdbca900b5d5236d51a051f89cd`

Versuch / Attempt `0000d1bf-7b64-435a-92de-ed1d3eec2544`

`check-prerequisites.ps1` und `validate-autonomous-run-state.ps1` bestanden.
Analyze/Active, TP1-01 abgeschlossen, TP1-02 wählbar, Intake-Prüfung Ready.
SHA-256 stimmt für 8/8 Eingaben, die Aufgabenliste und 6/6 frühere Ergebnisse
samt Nutzdateien. Keine offene Abhilfe. Alle sechs Umsetzungsaufgaben bleiben offen.

[Zehn Prüfungen](gate-requirements.json) mit Befehlen und Zuständigkeiten
abgeglichen. T001 COMPAT, T002–T003 TDD/CONTROL, T004–T005 TRANSPORT,
T006 REGRESSION/DOCFX/A11Y und Übergabe für SECURITY/SUPPLY/PR gemäß R2–R3.
NIST SSDF und CWE Top 25 gelten für Eingaben, Adressgrenzen und Kopien.
Weitere Standards und begründete Ausnahmen gemäß [Plan](plan.md#L53).
Reine Textprüfung. Produkttests und DocFX hier N/A bis zur Logik- oder
XML-Änderung. Alle Ausführungsnachweise und MergeAndSync bleiben beim Koordinator.

Both prerequisite and state checks passed. TP1-01 complete, TP1-02 eligible,
intake review Ready. Verified eight inputs, the task list and six prior results
with payloads. No open remediation. All six implementation tasks remain open.
Mapped commands and responsibilities for all ten checks above. NIST SSDF and
CWE Top 25 cover inputs, address bounds and copies. See the plan for other
standards and exclusions. Text review only. Product tests and DocFX resume
with logic or XML changes. The coordinator retains all execution gates and delivery.
