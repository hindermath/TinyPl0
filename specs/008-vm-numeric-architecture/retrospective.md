# TP1-02 · Retrospektive / Retrospective

## Phasennachweis / Phase evidence

`retrospective` · 1/1 · `MergeAndSync` · `codex/008-vm-numeric-architecture` · 2026-12-13

- Lauf / Run `d5cd1560-e13f-40b2-9806-e2b291e9a47f`
- Versuch / Attempt `b151cdb4-d5f4-4694-867a-447f1ac5364f`
- Prüfpunkt / Checkpoint `564894b5ad994fdbca900b5d5236d51a051f89cd`
- Quelle für beide Befunde / Source for both findings · TP1-02 [evidence.md](evidence.md) · SHA-256 `0036c685380e0c14adbd62f43dd50ae37a8d1aff62fb37a20971dee5806fce6c`

Der [Laufzustand](autonomous-run-state.json) bestätigt acht abgeschlossene Vorphasen und [T001–T006](tasks.md). Alle 16 Eingabeprüfsummen und acht Ergebnisprüfsummen stimmen. Sieben Nutzdateien stimmen direkt. Bei der Aufgabenliste ergibt allein das Zurücksetzen der sechs Häkchen im Speicher den ursprünglichen Wert. Kein Stopp oder Neustart vermerkt. Der Koordinator bestätigte lokal 423/423 Tests, 41 bytegleiche Referenzfälle, DocFX und Barrierefreiheit. Die [Lieferprüfungen](gate-requirements.json) bleiben beim Koordinator.

The [run state](autonomous-run-state.json) records eight completed phases and [six completed tasks](tasks.md). All 16 input hashes and eight result hashes match. Seven payloads match directly. Clearing only the six task marks in memory restores the original digest. No stop or resume was recorded. The coordinator confirmed 423/423 tests, 41 byte-identical reference cases, DocFX and accessibility locally. The coordinator owns the [delivery gates](gate-requirements.json).

## Beobachtungen und Risiken / Observations and Risk

### R1 · Rahmen schützen / Protecting frames · `RejectProjectSpecific`

**Implementierung, ein Fall, hohe Sicherheit.** Bei .163 meldeten Gesamtlauf und Einzelschritt für denselben Schreibversuch unterschiedliche Ergebnisse. Ab .164 stoppen beide vor jeder Wirkung. Eine pauschale Sperre der ersten drei Plätze würde gültigen P-Code ohne Rahmen brechen. Die allgemeine Regel lautet, die Rolle jedes tatsächlichen Ziels vor jeder Wirkung zu prüfen. Platznummern und Diagnose 99 gelten nur hier. Risiko für NIST SSDF und CWE Top 25 sind veränderte Rücksprungadressen und irreführende Protokolle.

**Implementation, one case, high confidence.** At .163 full and stepped execution disagreed on the same store. At .164 both stopped before any effect. Blocking the first three slots unconditionally would break valid unframed P-code. Check each resolved target's role before any effect. Slot numbers and diagnostic 99 are local details. Corrupted returns and misleading traces are the risks under NIST SSDF and CWE Top 25.

**Lokale Gegenprobe / Local reproduction** · [Vertrag / Contract](contracts/numeric.md) · T001–T003

Mit synthetischen Daten ohne externe Rechte in beiden Modi prüfen. `Int 0 3, Lit 0 7, Sto 0 2` muss bei P=2 und Zähler 3 einmal `StackFault` 99 liefern. Stapel und Ein-/Ausgabe bleiben unverändert. Ohne Rahmen ergibt 7 + 2 einmal 9 und `Halted`.

Use synthetic data in both modes without external permissions. The sequence above must produce a single fault 99 at P=2, count 3, with stack and I/O unchanged. Without a frame, 7 + 2 prints 9 once and halts.

### R2 · Teststart erkennen / Confirming test execution · `ObserveAgain`

**Nachweisstruktur, ein unabhängiger Lauf, mittlere Übertragbarkeit.** Bei .161, .162 und .174 blockierte die Umgebung den Start. Exit 1 allein könnte fälschlich als fehlgeschlagene Testaussage gelten. Erst Testname, Trefferzahl und konkrete Abweichung als Rot werten. Ersatzläufe getrennt ausweisen. Die lokalen Hilfsprogramme und Buildnummern bleiben projektspezifisch.

**Evidence structure, one independent run, medium confidence in reuse.** The environment blocked startup at .161, .162 and .174. Exit 1 alone could suggest a failed assertion. Require a test name, count and observed mismatch for red. Record fallback runs separately. Local helpers and build numbers are project-specific.

**Nächste Gegenprobe / Next reproduction** · T006

In einem temporären Projekt zwei Protokolle mit Exit 1 vergleichen. Nur der Lauf mit einer fehlgeschlagenen Aussage zählt als Rot. Der Startfehler mit null Tests bleibt offen. Keine Rechte erweitern. Beim nächsten unabhängigen Lauf erneut bewerten.

Compare two exit-1 logs in a temporary project. Only the run with a failed assertion counts as red. The startup failure with zero tests stays unresolved. Keep permissions unchanged. Reassess on the next independent run.

## Ergebnis / Outcome

Keine Regel übernommen, keine separate Übergabe. R1 bleibt lokal, R2 offen. Wie bei [TP1-01, R3](../007-constitution-extensions/retrospective.md) gilt der Messzeitpunkt im [Zwischenbericht](completion-report.md). Nur diese beiden Berichte entstanden. Keine Wiederholung von Tests. Der Fortsetzungspunkt ist eindeutig. Der Koordinator prüft den Versuch vor der Übernahme erneut. PR, Merge und Synchronisation stehen aus.

No rule promoted or separate handoff issued. R1 stays local and R2 remains open. As in TP1-01 R3, the interim report records a fixed measurement cutoff. Only these two reports were written. No tests were rerun. The resume point is clear. The coordinator revalidates the attempt before accepting it. PR, merge and sync remain pending.
