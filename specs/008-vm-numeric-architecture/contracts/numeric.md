# TP1-02 · Vertrag der VM / VM contract

## Einstieg / Entry

FR-003, FR-005 · Bestehende Überladungen von `Run`, `Initialize`, `Step`, Abbruchtoken, `IPl0Io.ReadInt/WriteInt`, Konstruktoren, Eigenschaften und Zerlegung bleiben für Ganzzahlen unverändert. Ein interner Testadapter implementiert zusätzlich typisiertes Lesen und Schreiben. Nur seine ausdrückliche Übergabe wählt den Testweg für diese Sitzung. Der nächste normale Aufruf verwendet Int32. Keine neue Option, Speicherung oder Übersetzung.

Keep existing overloads, cancellation tokens, integer I/O, constructors, properties and deconstruction unchanged for integers. An internal test adapter also implements typed reads and writes. Passing it explicitly selects the test path for one session. The next normal call uses Int32. No new option, persistence or compiler change.

FR-003, FR-004 · `Opr 14 → Sto → Lod → Opr 15` transportiert genau `double 3.75`. Die interne typisierte Kopie bewahrt Wert und Typ auch nach dem Schritt. Die Ganzzahlansicht dient Ganzzahlläufen. Kein Runden, Rechnen, Vergleichen, Verzweigen oder Adressieren mit dem Testwert. Typfremde Nutzung vor Änderung ablehnen.

The sequence carries exactly `double 3.75`. The internal typed snapshot retains type and value after stepping. The integer view serves integer runs. Reject rounding, arithmetic, comparison, branching or addressing with the test value before any change.

## Zugriff je Befehl / Access per instruction

FR-001, FR-002 · Zuerst statische Verweise über die Rahmenverwaltung auflösen. Adressen mit 64 Bit bilden, vor Verengung Grenzen und Rolle jedes tatsächlichen Platzes prüfen. Auch ein gültiger Versatz kann in einem anderen Rahmen landen. Bei fehlenden Operanden nie auf Aufruferwerte ausweichen.

Resolve static links through call management first. Form addresses in 64 bits and check bounds and role of every actual slot before narrowing. A valid offset can still land in another frame. Never borrow caller values for missing operands.

| Befehl / Instruction | Vor der Wirkung prüfen / Check before effects |
|---|---|
| `Lit`, `Opr 14` | Ziel T+1 vor Ablage oder Eingabeabruf / Target T+1 before push or input request |
| `Lod` | Quelle Basis + Versatz und Ziel T+1 / Source base + offset and target T+1 |
| `Sto` | Quelle T und Ziel Basis + Versatz vor Protokoll, Schreiben und Entfernen / Source T and target base + offset before trace, store and pop |
| `Opr 1,6` | T als Ganzzahlquelle und Ergebnisplatz / T as integer source and result |
| `Opr 2–5,8–13` | T und T−1 als Ganzzahlen, Ziel T−1, Divisionsgrenzen / Integer T and T−1, destination T−1, division limits |
| `Jpc`, `Opr 15` | Ganzzahlbedingung bzw. Ausgabewert an T vor Verbrauch / Integer condition or output value at T before consumption |
| `Jmp`, `Int`, `Cal`, `Opr 0` | Nur geprüfter Steuerpfad gemäß [Modell](../data-model.md) / Only the validated control path in the model |

Bei gesperrtem Platz genau einmal holen und zählen, dann `StackFault` mit einer Diagnose 99. P und aktueller Befehl zeigen die Fehlerstelle. B, T, sämtliche Plätze, Eingabeabrufe und Ausgabe einschließlich Protokoll bleiben unverändert. Weitere Schritte liefern dasselbe Endergebnis. Abbruch vor dem Holen zählt keinen Befehl. Formatfehler 97, Eingabeende 98, Abbruch 210 und Hostfehler 211 getrennt behandeln. Keine fremden Fehlertexte übernehmen.

For a protected slot count one fetch, then stop with StackFault and one diagnostic 99. P and the current instruction identify the fault. Preserve B, T, all slots, input call count and output including traces. Further steps return the same terminal result. Cancellation before fetch counts no instruction. Keep format error 97, end of input 98, cancellation 210 and host failure 211 distinct. Do not expose host error text.
