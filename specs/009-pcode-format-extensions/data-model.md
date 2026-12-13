# TP1-03 · Datenmodell / Data model

## Zwei getrennte Darstellungen / Two separate representations

- **Bestand / Legacy** · `Instruction(Opcode Op, int Level, int Argument)` bleibt unverändert.
  `Lit` enthält den Int32-Wert direkt. / The existing instruction stays unchanged.
  Its literal argument is the actual signed 32-bit value.
- **Datei / File** · `PCodeDocument` enthält Version, Zahlenmodell, geordnete
  Dateibefehle und eine geordnete Tabelle fester Werte. Kopiere die Daten unveränderlich.
  / The document owns immutable copies of the version, numeric model, ordered file
  instructions and ordered constant table.
- **Konstante / Constant** · Typ und 64 Wertbits. Der Typ muss zum Modell passen.
  Gleiche Werte behalten ihre Plätze. / A type tag matching the model and 64 payload
  bits. Equal entries keep their positions.
- **Dateibefehl / File instruction** · Opcode und zwei Int32-Felder. Die Ebene bleibt
  ganzzahlig. Der Opcode bestimmt, worauf das Argument zeigt. / An opcode and two
  signed integers. The level stays integral. The opcode determines the argument role.

| Opcode | Bedeutung in Version 1 / Meaning in version 1 |
|---|---|
| 0 Lit | Index in der Konstantentabelle / Constant table index |
| 1 Opr | Ganzzahliger Operationscode / Integer operation code |
| 2 Lod, 3 Sto | Speicherplatz ab 0 / Memory slot from 0 |
| 4 Cal, 6 Jmp, 7 Jpc | Index in der Befehlsfolge / Instruction index |
| 5 Int | Anzahl Plätze ab 0 / Non-negative slot count |

Indizes beginnen bei 0 und bleiben unter der jeweiligen Anzahl. Kein Sortieren,
Zusammenfassen oder Umwandeln in VM-Befehle. Die Dateiprüfung belegt keine
Laufzeitsicherheit eines Stapelzugriffs.

Indices start at zero and must be below the relevant count. Do not sort, merge or
convert entries into VM instructions. File validation cannot prove runtime stack safety.

## Übergänge / Transitions

Lesen führt von ungeprüften Bytes über eine private Prüfung zu genau einem Dokument
oder einer Diagnose. Schreiben führt vom geprüften Dokument über eine temporäre Datei
zum einmaligen Ersetzen. Die Formatwahl endet mit dem Aufruf.

Reading moves from untrusted bytes through private validation to one document or
one diagnostic. Writing moves from a validated document through a temporary file
to a single replacement. The format choice ends with the call.
