# TP1-01 · Vertrag für Standard und spätere Wahl / Default and future selection contract

## Deutsch

### Bestand für die Kompatibilitätsabnahme

- Infix setzt das Rechenzeichen zwischen die Werte. Der Standard arbeitet mit vorzeichenbehafteten 32-Bit-Ganzzahlen und führt P-Code auf der VM mit P (nächster Befehl), B (Aufrufbasis) und T (Stapelspitze) aus. `Extended` erlaubt `? ident` und `! expr`. Die CLI nutzt bei der Übersetzung `Extended`. Die ausdrückliche Wahl von `Classic` in API und IDE weist die beiden Anweisungen zurück.
- Die historischen Zeichen `[` und `]` stehen für kleiner oder gleich und größer oder gleich. `compat_relop_brackets.pl0` erwartet `1` und `1`. Die feste Zuordnung lautet `0 Lit`, `1 Opr`, `2 Lod`, `3 Sto`, `4 Cal`, `5 Int`, `6 Jmp`, `7 Jpc`. Der Leser nimmt `Inc` als historisches Wort für `Int` an. Die Ausgabe verwendet `Int`. Vorhandene PL/0- und P-Code-Dateien und öffentliche Aufrufe bleiben kompatibel, einschließlich `Run`, `Initialize` und `Step` aus 006.
- Maßgebliche Quellen. [Grammatik](../../../docs/LANGUAGE_EBNF.md) · [VM-Befehlssatz](../../../docs/VM_INSTRUCTION_SET.md) · [Host-Vertrag 006](../../006-embeddable-vm-nuget/contracts/host-api.md)

### Pflichtangaben je getrennt beauftragter Erweiterung

1. Auftrag und betroffene Einstiege benennen. Je CLI, IDE oder API die konkrete Wahl, den Standardwert, gespeicherte Wahl und Rückkehr zum Standard angeben, soweit der Einstieg betroffen ist. Ausnahmen mit Grund dokumentieren.
2. Auswirkungen auf Grammatik, Zahlentyp, P-Code und VM, Dateien sowie öffentliche Aufrufe nennen. Für jeden Vertrag die erwartete Änderung oder den Grund für seine Fortgeltung belegen.
3. Standard, gültige Wahl, Rückkehr und Fehlerfälle an konkreten Ein- und Ausgaben zeigen. Unbekannte Option, ungültiger Wert und ungültige Kombination ergeben vor Aktivierung und Schreiben eine verständliche Diagnose. Abbruch nach Bearbeitung oder nach einem versuchten Zurücksetzen erhält den letzten bestätigten Zustand und die bestehenden Dateien.
4. Entwurfsbeispiel für den Review. Eine IDE-Einstellung für eine künftig genehmigte Rechenart zeigt beim ersten Öffnen den Standard. Nach bestätigter Wahl zeigt sie diese Wahl beim Wiederöffnen. Nach „Zurücksetzen“ und „Abbrechen“ bleibt die Wahl sichtbar. Nach bestätigtem Zurücksetzen gilt der Standard. Der spätere Auftrag liefert Einstellungsname, Werte und Produktnachweis.

Optimierung und CLR benötigen jeweils eine eigene Architekturentscheidung. Die Pflichtangaben dienen dem Entwurfsreview gemäß AC3 und AC4. [Klärungen D3–D5](../clarifications.md)

## English

### Compatibility baseline

- Infix places the operator between values. The default uses signed 32-bit integers and executes P-code on the VM with P (next instruction), B (call base) and T (top of stack). `Extended` accepts `? ident` and `! expr`. The CLI uses `Extended` for compilation. An explicit `Classic` choice in the API or IDE rejects both statements.
- The historic signs `[` and `]` mean less than or equal to and greater than or equal to. `compat_relop_brackets.pl0` expects two outputs of `1`. The fixed mapping is `0 Lit`, `1 Opr`, `2 Lod`, `3 Sto`, `4 Cal`, `5 Int`, `6 Jmp`, `7 Jpc`. The reader accepts historical `Inc` for `Int`. It writes canonical `Int`. Existing PL/0 and P-code files and public calls remain compatible, including `Run`, `Initialize` and `Step` from 006.

### Required design details for each separately requested extension

1. Identify the request and affected entry points. For each affected CLI, IDE or API entry, document the exact choice, default, saved choice and way back to the default. Explain any exception.
2. Cover grammar, numeric type, P-code and VM, files and public calls. Give the expected change or reason for retention for each contract.
3. Demonstrate default, valid selection, reset and error cases with concrete inputs and outputs. An unknown option, invalid value or invalid combination produces a clear diagnostic before activation and writing. Cancellation after editing or a draft reset preserves the last confirmed state and existing files.
4. Review example. An IDE setting for a future approved numeric mode shows the default on first use. After confirmation, reopening shows the selected mode. Reset followed by Cancel keeps that confirmed mode. A confirmed reset restores the default. The separate request supplies the setting name, values and product evidence.

Optimization and CLR each need a separate architecture decision. Use these design details to review AC3 and AC4.
