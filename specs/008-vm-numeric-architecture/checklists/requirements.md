# TP1-02 · Anforderungscheckliste / Requirements checklist

2026-12-13 · `speckit.checklist` · [Lastenheft / Intake](../../../requirements/intakes/archive/Lastenheft_VM_Numeric_Architecture.008-vm-numeric-architecture.md) · [Spezifikation / Spec](../spec.md) · [Klärungen / Decisions](../clarifications.md)

Decken die Anforderungen (FR) und Erfolgskriterien (SC) alle vier Abnahmepunkte (AC) ab?
Do the requirements (FR) and success criteria (SC) cover all four acceptance points (AC)?

## Steuerplätze und Daten / Control slots and data

- [x] CHK001 Darf nur die Aufrufverwaltung die beiden Verweise und die Rücksprungadresse jedes aktiven Rahmens ändern?
  May only call management change both links and the return address of each active frame? [Vollständigkeit / Completeness · FR-001, AC2, SC-002]
- [x] CHK002 Ist der Schutzbeginn eindeutig geregelt – im Hauptprogramm bei Reservierung der drei Plätze durch `Int`, bei Aufrufen sofort ab `Cal`? Gibt die Rückkehr nur den eigenen Rahmen frei?
  Is protection defined from reservation of the three slots by `Int` in main and immediately from `Cal` on calls? Does return release only that frame? [Grenzen / Boundaries · FR-001, FR-005, AC2/4, §1]
- [x] CHK003 Zählt bei `Run` und `Step` jeder der neun tatsächlichen Steuerplätze in Hauptprogramm, A und C, auch über eine andere Basis?
  Do both `Run` and `Step` cover all nine actual control slots in main, A and C, even through a different base? [Abdeckung / Coverage · AC2, SC-002, §2]
- [x] CHK004 Gilt das Verbot für alle Datenzugriffe, einschließlich `Sto`, `Lit`, beider Seiten von `Lod`, Eingabe, Rechenergebnissen und der Nutzung als Operand bei fehlenden Werten?
  Does the ban cover all data access, including `Sto`, `Lit`, both sides of `Lod`, input, arithmetic results and operand use when values are missing? [Vollständigkeit / Completeness · FR-001, AC2, §2]
- [x] CHK005 Trennt die Vorgabe das einmalige Holen vom abgewiesenen Zugriff? Bleibt P am Fehlerbefehl mit genau einer Diagnose 99 (`StackFault`), auch nach weiteren Schritten?
  Does the rule separate one instruction fetch from the rejected access? Does P stay at the faulting instruction with just one diagnostic 99 (`StackFault`), even after further steps? [Klarheit / Clarity · FR-002, AC2, §3]
- [x] CHK006 Verlangt der erste verbotene Zugriff unveränderte Steuerdaten, typisierte Werte, B, T und Ausgabe, ohne Entfernen eines Werts, Eingabeabruf oder Speicherprotokoll?
  Must the first forbidden access preserve control data, typed values, B, T and output without a pop, input request or store trace? [Messbarkeit / Measurability · FR-002, AC2, SC-002, §3]

## Transport und Kompatibilität / Transport and compatibility

- [x] CHK007 Ist `3.75` auf den gewählten Testzugang in C beschränkt, mit Speichern, Laden und genau einer identischen `double`-Ausgabe? Bleiben Rechnung damit, Rundung, Adressumwandlung, neue Literale und Dateiformate ausgeschlossen?
  Is `3.75` limited to explicit test I/O in C, with storage, retrieval and one identical `double` output? Are arithmetic on it, rounding, address conversion, new literals and file formats excluded? [Umfang / Scope · FR-003, AC1, SC-001, §4]
- [x] CHK008 Sind für beide Rückwege von C zu A und von A zum Hauptprogramm die vorher festgehaltenen ganzzahligen Sollwerte für Fortsetzung P, Rahmenbasis B und Stapelspitze T maßgeblich?
  Must both returns, C to A and A to main, match the recorded integer continuation P, frame base B and stack top T? [Messbarkeit / Measurability · US1, AC1, SC-001, §4]
- [x] CHK009 Sind nach Änderung einer Stapelkopie und einem weiteren Schritt zwei Vergleiche gefordert – unveränderte Aufnahme mit Registern, nächstem Befehl, Zähler und typisiertem Stapel sowie gleicher Folgezustand wie im unberührten Lauf?
  After editing a stack copy and stepping again, are two comparisons required – unchanged snapshot with registers, next instruction, count and typed stack, and the same next state as in an untouched run? [Isolation · FR-004, AC3, SC-003, §5]
- [x] CHK010 Bleiben niedrige Plätze ohne Rahmen auch bei B = 1 nutzbar, mit einmaliger Ausgabe 9 für 7 + 2 und regulärem Ende (`Halted`)?
  Without a frame, are low slots usable even at B = 1, with 7 + 2 producing 9 once and ending in `Halted`? [Kompatibilität / Compatibility · US2, FR-005, AC4, §1]
- [x] CHK011 Sind der unveränderte Ganzzahlaufrufer, der nächste normale Lauf mit `Int32` und `IPl0Io` sowie gleiche Ergebnisse bei Gesamtlauf und Einzelschritten gefordert?
  Are the unchanged integer caller, the next normal run with `Int32` and `IPl0Io`, and equivalent full and stepped results required? [Konsistenz / Consistency · FR-005, AC4, §4–5]
- [x] CHK012 Sind Übersetzung und Diagnosen für alle 41 Fälle sowie Ausgabe und Endzustand für die 21 ausführbaren Fälle mit dem bisherigen Soll vergleichbar?
  Can compilation and diagnostics for all 41 cases and output and final state for the 21 runnable cases be compared with the baseline? [Messbarkeit / Measurability · AC4, SC-004, §5]

## Fehler und Nachweise / Errors and evidence

- [x] CHK013 Sind fehlerhafte Eingaben, Eingabeende, Adressüberlauf und Abbruch getrennt erfasst, mit Schutz bestätigter Daten, Dateien und Einstellungen, ohne Teilausgabe oder private Angaben?
  Are invalid input, end of input, address overflow and cancellation covered separately, preserving confirmed data, files and settings without partial output or private details? [Sicherheit / Security · Spec §Grenzfälle / Edge Cases, CR-006–011]
- [x] CHK014 Sind Entwurf, Tests, zweisprachige Erklärung, WCAG 2.2 AA und der Vergleich von Eingabe, Soll und Ist mit Revision und Nachweisgrenzen gefordert?
  Are design, tests, bilingual guidance, WCAG 2.2 AA and a comparison of input, expected and actual results with revision and evidence limits required? [Nachweis / Evidence · Spec §Projektregeln / Constitution Requirements, §Lokale Abnahme / Local acceptance]

## Phasennachweis / Phase evidence

**Checklist · 1/1 · `564894b5ad994fdbca900b5d5236d51a051f89cd`**

TP1-01 abgeschlossen, TP1-02 wählbar. Alle fünf Prüfsummen stimmen mit dem Laufstatus überein. 14/14 Fragen bejaht, vier Anforderungen und vier Abnahmepunkte des Lastenhefts abgedeckt. Keine offene Lücke. NIST SSDF und CWE Top 25 gelten für Eingaben, Adressgrenzen und Zustandsschutz. Weitere Standards gemäß Projektregeln der Spezifikation. Nur Textprüfung. Produkttests hier N/A bis zur nächsten Logikänderung.

TP1-01 complete, TP1-02 eligible. All five hashes match the run state. All 14 questions answered yes, covering the four intake requirements and four acceptance points. No open gaps. NIST SSDF and CWE Top 25 cover inputs, address bounds and state integrity. Other standards follow the constitution requirements in the spec. Text review only. Product tests are N/A until logic changes.
