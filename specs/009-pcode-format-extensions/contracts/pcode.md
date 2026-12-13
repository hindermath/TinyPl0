# TP1-03 · Dateivertrag / File contract

## Geplante Aufrufe / Planned calls

`PCodeFile.SaveV1(path, document, cancellationToken)` und
`PCodeFile.LoadV1(path, cancellationToken)` wählen Version 1 pro Aufruf.
Erfolg liefert eine Schreibbestätigung oder das vollständige Dokument. Fehler
liefern nur Code und Position. Keine Endungserkennung, Textausweichlösung,
persistente Auswahl oder Übergabe an die virtuelle Maschine (VM).

Each call explicitly selects version 1. Success returns a save confirmation or
a complete document. Failure returns only a code and location. No suffix detection,
text fallback, persistent choice or virtual machine (VM) handoff.

## Bytefolge / Byte layout

Positionen zählen ab 0. Bei mehreren Bytes kommt das niedrigste zuerst (Little Endian).
`u` bedeutet ohne, `i` mit Vorzeichen. Zahlen geben die Bitbreite an.

Offsets start at zero. Multi-byte fields use little endian, least significant byte
first. The prefixes u and i mean unsigned and signed. Numbers give the bit width.

| Start | Feld / Field | Inhalt / Content |
|---|---|---|
| 0 | Kennung / Signature | ASCII `TPL0` |
| 4 | Version | u8 = 1 |
| 5 | Modell / Model | u8, 1 = Int32, 2 = Float64 |
| 6 | Befehle / Instructions N | u32, 0…10 000 |
| 10 | Konstanten / Constants C | u32, 0…10 000 |
| 14 + 9i | Befehl / Instruction i | u8 Opcode, i32 Ebene / level, i32 Argument / argument |
| 14 + 9N + 9j | Konstante / Constant j | u8 Modelltyp / model tag, 64 Bits |

Int32 mit erweitertem Vorzeichen auf 64 Bit speichern und beim Lesen prüfen.
Float64 ist das unveränderte IEEE-754-Bitmuster. Prüfe Kopf und Grenzen vor
variabler Speicheranforderung. Berechne die Länge `14 + 9 × (N + C)` mit
Überlaufprüfung in 64 Bit. Höchstens 180 014 Bytes. Lies jedes Feld vollständig,
prüfe [Rollen](../data-model.md), alle Indizes und das genaue Ende. Dieselben Regeln
gelten vor dem Schreiben. Ebene, Operationscode, Plätze und Anzahlen sind nicht negativ.

Store Int32 sign-extended to 64 bits and verify the extension. Float64 keeps the
exact IEEE 754 bits. Check the header and limits before variable allocation.
Compute the length above with checked 64-bit arithmetic. Maximum 180,014 bytes.
Read each field completely. Check roles, every index and exact end of file.
Apply the same rules before writing. Levels, operation codes, slots and counts
are non-negative.

## Erste Abweichung / First mismatch

Melde den Feldanfang, bei fehlenden Daten das erste fehlende Byte. Die Beispiele
beziehen sich auf die [Übung](../quickstart.md). / Report the field start or the
first missing byte. Examples use the exercise file.

| Einzeländerung / Single change | Code | Byte |
|---|---|---|
| N = 10 001 | PC_SIZE | 6 |
| Letztes Lit auf Index 2 / Last Lit points to index 2 | PC_REF | 46 |
| Version = 2 | PC_VERSION | 4 |
| Letztes Byte fehlt / Last byte removed | PC_EOF | 67 |
| Modell Int32, erster Typ Float64 / Int32 model, first tag Float64 | PC_MODEL | 50 |

Weitere Codes / Other codes · `PC_MAGIC` (Kennung / signature), `PC_FIELD`
(ungültiges Feld / invalid field), `PC_EXTRA` (erstes Zusatzbyte / first extra byte).
`PC_REF` gilt auch für ungültige Befehlsziele. `PC_MODEL` gilt auch für unbekannte Modelle.
`PC_IO` und `PC_CANCEL` nennen den Arbeitsschritt ohne Pfad oder Nutzdaten.

Use PC_REF for invalid instruction targets and PC_MODEL for unknown models too.
I/O and cancellation errors identify the operation without paths or payloads.

Schreibe exklusiv in eine neue Nachbardatei, leere den Puffer und schließe sie.
Prüfe Abbruch vor dem atomaren Ersetzen. Bei Fehler oder Abbruch nur die eigene
Hilfsdatei entfernen. Nie das Ziel vorher löschen. Nach dem Ersetzen gilt Erfolg.
Bestätigte Einstellungen bleiben unberührt.

Create an exclusive temporary file in the same directory, flush and close it.
Check cancellation before atomic replacement. On failure or cancellation clean up
only that temporary file. Never delete the target first. Replacement commits success.
Leave confirmed settings untouched.
