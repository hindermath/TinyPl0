# TP1-01 · Recherche / Research

## Deutsch

1. **Standard aus dem Bestand ableiten (D1, D2).** `CompilerOptions.Default` verwendet `Extended`. Die CLI wählt bei der Quelltextübersetzung ebenfalls `Extended`. API und IDE erlauben die bewusste Wahl von `Classic`. Infix und `Int32` sind von der Dialektwahl unabhängig. Eine Umstellung des Standards auf `Classic` würde vorhandene Ein- und Ausgabeübungen ändern. [Compiler-Optionen](../../src/Pl0.Core/CompilerOptions.cs) · [CLI](../../src/Pl0.Cli/Program.cs) · [IDE-Dialog](../../src/Pl0.Ide/IdeCompilerSettingsDialogService.cs)
2. **Bestehende Sollwerte verwenden (D2).** Der Katalog enthält 41 eindeutige Fälle. Die Katalogtests lesen Dialekt und Optionen pro Fall und prüfen vorhandene P-Code-Sollausgaben. Eine einheitliche Dialektwahl würde die beiden `Classic`-Fälle entwerten. Ergänzend P-Code-Leser und Host-API getrennt prüfen. [Katalogtests](../../tests/Pl0.Tests/CatalogCasesTests.cs) · [P-Code-Tests](../../tests/Pl0.Tests/PCodeSerializerTests.cs) · [Host-Vertrag 006](../006-embeddable-vm-nuget/contracts/host-api.md)
3. **An bestehenden Fehlerpfaden prüfen (D3, D4).** Die CLI wertet Optionen vor dem Schreiben aus. Der IDE-Dialog übernimmt erst nach einer gültigen Bestätigung. Daraus folgen überprüfbare Beispiele für unbekannte Wahl und Abbruch. Eine erfundene Produktoption würde einen Folgeauftrag vorwegnehmen. Ein beschriftetes Entwurfsbeispiel reicht für den Review der künftigen Wahl. [CLI-Parser](../../src/Pl0.Cli/Cli/CliOptionsParser.cs) · [IDE-Übernahme](../../src/Pl0.Ide/IdeMainView.cs)
4. **Eine führende Regel pflegen (D5).** Künftige Regeländerungen zusammen mit Spiegel, Grammatik, VM-Regeln und den fünf Agentenflächen prüfen. Getrennte Freigaberegeln je Agent erhöhen das Risiko widersprüchlicher Anweisungen. Manuelle Textprüfung und vorhandene Tests liefern unterschiedliche Belege. Beide sind einzuplanen. [Konstitution](../../constitution.md) · [Prüfrahmen](../../requirements/consolidation.md)

Alle fachlichen Entscheidungen sind durch D1–D5 abgedeckt. Abnahmeergebnisse bleiben bis zum ausgeführten Lauf offen.

## English

1. **Derive the default from the baseline (D1, D2).** Compiler defaults and CLI source compilation use `Extended`. The API and IDE can select `Classic` explicitly. Infix and `Int32` are independent of dialect. Making `Classic` the default would change existing I/O exercises.
2. **Reuse existing expected results (D2).** The catalog has 41 unique cases. Tests read each case's dialect and options and check expected P-code. Forcing a single dialect would invalidate the two `Classic` cases. Check the P-code reader and host API separately.
3. **Use existing error paths (D3, D4).** The CLI parses options before writing. The IDE applies only a valid confirmed change. These paths support checks for an unknown choice and cancellation. A labelled design example covers the review of any future choice.
4. **Maintain one authoritative rule (D5).** Review the constitution, its mirror, grammar, VM rules and all five agent files together. Separate approval rules in each agent file would increase the risk of conflicting guidance. Use both text review and existing tests for their respective evidence.

D1–D5 cover the design decisions. Acceptance results remain open until the checks run.
