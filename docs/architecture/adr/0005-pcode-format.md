# ADR 0005 · P-Code als Datei / P-code as a file

TP1-03 · 2026-12-13 · Umgesetzt / Implemented

Die Textform speichert bei `Lit` eine ganze Zahl direkt. Ein Tabellenindex
im selben Befehl wäre mehrdeutig. Daher hat Core eine eigene Dateischnittstelle
in speichersicherem C# 15 auf .NET 11. Nur `SaveV1` und `LoadV1` wählen den
[Dateiaufbau](../../../specs/009-pcode-format-extensions/contracts/pcode.md).
Eine automatische Erkennung könnte beschädigte Daten als Text lesen.
Ein breiteres Argument würde öffentliche Aufrufe ändern. Die VM erhält
keine Dateibefehle. CLI und IDE behalten den Textweg.

Der 14-Byte-Kopf begrenzt die zwei Listen auf je 10 000 Einträge zu 9 Bytes.
Feste Breiten erlauben genaue Fehlerorte. Rohe Bits erhalten negative Null
und verschiedene NaN-Muster (keine Zahl). Die Prüfung kostet lineare Zeit.
Lesen braucht vorübergehend zwei Kopien beider Listen, da erst die geprüfte
Kopie nach außen gelangt. Objekte und Ausrichtung brauchen zusätzlichen
Speicher. Die 180 014 Bytes begrenzen die Datei. Beim Ersetzen muss im selben
Ordner Platz für die zweite Datei sein. Bei neuer Version Typen, Grenzen,
[Dateischutz](../../security/adr/0004-pcode-format.md) und Texttests erneut prüfen.

Text stores a literal integer directly. A table index in the same instruction
would be ambiguous. Core therefore uses a separate file interface in memory-safe
C# 15 on .NET 11. Only the two explicit calls select the linked layout. Detection
could read damaged data as text. A wider argument would change public calls.
File instructions cannot enter the VM. CLI and IDE retain text.

The 14-byte header limits each list to 10,000 entries of 9 bytes. Fixed widths
give exact error locations. Raw bits preserve negative zero and distinct NaN
(not a number) patterns. Checks take linear time. Loading temporarily holds
two copies of both lists so only checked data leave the reader. Objects and
alignment add memory costs. The 180,014-byte limit applies to the file. Allow
space for a second file in the same directory. Recheck types, limits, file
protection and text compatibility for each new version.
