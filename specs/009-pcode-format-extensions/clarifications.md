# TP1-03 · P-Code-Dateien / P-code files

## Entscheidungen / Decisions

1. **AC 1 · Standard.** ASM (Befehlsnamen) und COD (Befehlsnummern) bleiben Text. Ebene und Argument bleiben Int32. Erhalte Opcodes 0–7, den Lesealias `Inc` für `Int`, Textgrenzen, öffentliche Aufrufe und die Erwartungen aller 41 Katalogfälle.

   **Default.** ASM (instruction names) and COD (instruction numbers) remain text. Level and argument stay Int32. Preserve opcodes 0–7, the `Inc` input alias for `Int`, text limits, public calls and all 41 catalog expectations.

2. **AC 2 · Auswahl.** Wähle das versionierte Format bei jedem Schreiben und Lesen ausdrücklich an der Dateischnittstelle. Keine Erkennung über die Endung, kein Rückfall auf Text. Der nächste Standardaufruf bleibt unverändert. Der Dialekt `Extended` wählt kein Dateiformat. Float64 dient nur dem Speichern und Laden. Sprache und Rechenoperationen bleiben gleich.

   **Selection.** Select the versioned format explicitly for each file write and read. Never infer it from the suffix or fall back to text. The next default call stays unchanged. The `Extended` dialect selects no file format. Float64 is for file storage and retrieval only. Language and arithmetic stay unchanged.

3. **AC 2 · Gleichheit.** Vergleiche nach dem Schließen und erneuten Öffnen Version, Zahlenmodell, Befehlsfolge und alle 64 Bits jeder Konstante. Prüfe jeden ganzzahligen Verweis und seinen Zieleintrag, auch bei mehrfacher Nutzung. Speicherplatz und Sprungziel bleiben eigene ganzzahlige Angaben.

   **Equality.** After closing and reopening, compare version, numeric model, instruction order and all 64 bits of each constant. Check each integer reference and its target entry, including repeated uses. Memory slots and jump targets remain separate integers.

4. **AC 3 · Fehler.** Prüfe Größen vor der Speicheranforderung und schließe Zahlenüberläufe aus. Prüfe Version, Vollständigkeit, Zahlenmodell und alle Verweise vor der Übergabe. Gib auch bei gültigem Anfang kein Teilprogramm zurück. Melde einen stabilen Code und die genaue Feldposition oder das vorzeitige Dateiende ohne private Inhalte. Bei Fehler oder Abbruch bleiben Zieldatei und bestätigte Einstellungen unverändert.

   **Errors.** Check sizes before allocation and guard against overflow. Validate version, completeness, numeric model and every reference before returning data. A valid prefix must never yield a partial program. Report a stable code and the exact field position or early end of file without private content. Failure or cancellation preserves target bytes and confirmed settings.

## Übungen / Quickstart

Quelle / Source · [feature_output_bangstmt.pl0](../../tests/data/pl0/valid/feature_output_bangstmt.pl0)

- [CLI](../../src/Pl0.Cli/Program.cs) · Ersetze `SOURCE` durch den Quellpfad. Nutze `compile SOURCE --out demo.asm` und separat `compile SOURCE --emit cod --out demo-copy.asm > demo.cod`. Starte `run-pcode demo.asm` und `run-pcode demo.cod`. Beide laden Text vor dem VM-Start und geben jeweils `42` aus.

  Replace `SOURCE` with the source path. Use the two compile commands above. The first writes ASM to a file. The second redirects COD from standard output. Run both files with the commands shown. Each parses text before starting the virtual machine (VM) and prints `42`.

- [IDE](../../src/Pl0.Ide/IdeMainView.cs) · Übersetze die Quelle. Prüfe mit `RunCompiledCode` die Ausgabe `42` der letzten Übersetzung im Speicher. Exportiere über `ExportCompiledCode` einmal ASM und einmal COD. Prüfe beide Dateien mit `run-pcode` in der CLI.

  Compile the source. Use `RunCompiledCode` to check that the in-memory compilation prints `42`. Export ASM and COD through `ExportCompiledCode`. Check both files with the CLI loader.

- [PCodeSerializer](../../src/Pl0.Core/PCodeSerializer.cs) · Lies die Ergebnisse von `ToAsm` und `ToCod` jeweils mit `Parse(string)` und `Parse(TextReader, …)`. Vergleiche alle vier Befehlsfolgen mit dem Original.

  Read each writer’s text with both parser overloads. Compare all four instruction sequences with the original.

- **Geplanter Dateitest / Planned file test** · Speichere zwei Float64-Werte, etwa `1.5` und `3.75`. Verweise zweimal auf den letzten Eintrag. Nutze Speicherplatz 3 und gültiges Sprungziel 1. Prüfe Entscheidung 3 und die zulässige Höchstgröße. Ändere je Kopie genau ein Merkmal aus der Tabelle. Brich zusätzlich das Überschreiben einer vorhandenen Datei ab. Führe in keinem Dateitest VM-Befehle aus.

  Save two Float64 values such as `1.5` and `3.75`. Reference the last entry twice. Use slot 3 and valid jump target 1. Check decision 3 and the maximum accepted size. Change one item per copy as shown below. Also cancel a save to an existing file. Run zero VM instructions in all file tests.

| Einzelfehler / Single fault | Fundstelle zum Fehlercode / Location with error code |
|---|---|
| Grenze überschritten / Over limit | Größenfeld / Size field |
| Erster ungültiger Eintrag nach dem letzten / First index past the end | Verweis / Reference |
| Unbekannte Version / Unknown version | Versionsfeld / Version field |
| Letzter Wert abgeschnitten / Last value cut short | Erstes fehlendes Byte / First missing byte |
| Int32 mit Float64-Wert / Int32 with Float64 value | Widersprüchliche Typangabe / Conflicting type field |

## Phasennachweis / Phase evidence

`clarify` · 2026-12-13 · macOS arm64 · `6d70b391399de29520ec6452d27fbf2f8d1b8436`

Vier Prüfsummen im [Laufstatus](autonomous-run-state.json) bestätigt. TP1-02 abgeschlossen, TP1-03 zugelassen, Eingabeprüfung `Ready`. [Spezifikation](spec.md) FR-001–005 und SC-001–003 mit den obigen Quellen abgeglichen. Die Nachprüfung von Umfang, Daten, Bedienung, Sicherheit, Schnittstellen, Grenzfällen, Vorgaben, Begriffen und Abnahme ergab keine offenen Fragen oder Platzhalter. Keine Rückfragen nötig.

Verified all four accepted input hashes. TP1-02 is complete, TP1-03 eligible and its review `Ready`. Cross-checked the specification against the sources above. A second pass over scope, data, interaction, security, interfaces, edge cases, constraints, terms and acceptance found no open questions or placeholders. No user questions were needed.

NIST SSDF und CWE Top 25 gelten für die Eingabeprüfung. Weitere Geltungsbereiche siehe [Spezifikation](spec.md). Nur Text geprüft. Testgetriebene Entwicklung hier N/A bis zur Logikänderung. Die zehn Produktprüfungen bleiben beim Koordinator.

NIST SSDF and CWE Top 25 apply to input validation. See the specification for other standards. Text review only. Test-driven development is N/A until logic changes. The coordinator owns all ten product checks.
