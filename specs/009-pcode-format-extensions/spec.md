# TP1-03 · P-Code eindeutig laden / Load unambiguous P-code

**Spezifikation / Feature Specification** · `codex/009-pcode-format-extensions` · 2026-12-13 · Entwurf / Draft

[Auftrag / Input](../../requirements/intakes/archive/Lastenheft_PCode_Format_Extensions.009-pcode-format-extensions.md) · [Voraussetzung / Prerequisite TP1-02](../../requirements/intakes/archive/Lastenheft_VM_Numeric_Architecture.008-vm-numeric-architecture.md)

P-Code enthält Befehle für die virtuelle Maschine (VM). / P-code holds instructions for the virtual machine (VM).

## Nutzung und Abnahme / User Scenarios & Testing

### US1 · Alte Übungen behalten / Keep existing exercises (P1)

**TP1-03-AC 1** · Lade dieselbe Übung als ASM (Befehlsnamen) und COD (Befehlsnummern). Beide Texte ergeben dieselbe Folge von Befehlen mit vorzeichenbehafteten 32-Bit-Ganzzahlen (Int32).

Load the same exercise as ASM (instruction names) and COD (instruction numbers). Both texts yield the same ordered instructions with signed 32-bit integers (Int32).

### US2 · Werte wiederfinden / Recover values (P1)

**TP1-03-AC 2** · Speichere die erweiterte Datei, schließe sie und öffne sie erneut. Vergleiche Version, Zahlenmodell, alle 64 Bits von `3.75` (Float64), jeden Verweis samt Ziel, Speicheradresse und Sprungziel. Führe keinen Befehl aus.

Save, close and reopen the extended file. Compare version, numeric model, all 64 bits of `3.75` (Float64), each reference and its target, memory address and jump target. Run no instructions.

### US3 · Fehler vor dem Start finden / Find errors before startup (P1)

**TP1-03-AC 3** · Ändere je Kopie genau ein Merkmal. Erwarte einen stabilen Fehlercode und die genaue Fundstelle, auch nach gültigem Dateianfang.

Change one item per copy. Expect a stable error code and precise location even after a valid prefix.

| Einzelfehler / Single fault | Erwartete Fundstelle / Expected location |
|---|---|
| Größe über Grenze / Size above limit | Größenfeld / Size field |
| Verweis hinter dem letzten Eintrag / Reference past last entry | Verweis / Reference |
| Unbekannte Version / Unknown version | Version |
| Letzter Wert abgeschnitten / Truncated last value | Vorzeitiges Dateiende / Early end of file |
| Int32 mit Float64-Konstante / Int32 with Float64 constant | Widersprüchliche Typangabe / Conflicting type field |

### Grenzfälle / Edge Cases

Prüfe auch die Höchstgröße und den letzten gültigen Verweis. Brich das Speichern mit vorhandenem Ziel ab und vergleiche Dateibytes und Einstellungen.

Also check the size limit and last valid reference. Cancel a save to an existing target and compare file bytes and settings.

## Anforderungen / Requirements

### Funktion / Functional Requirements

| TP1-03-FR | Verbindliches Verhalten / Required behaviour | Abnahme / Acceptance |
|---|---|---|
| FR-001 | Ohne Auswahl bleiben ASM/COD Text mit ganzzahliger Ebene und ganzzahligem Argument. Erhalte Opcodes 0–7 und lies `Inc` als `Int`. / By default ASM/COD stay text with integer level and argument. Keep opcodes 0–7 and read `Inc` as `Int`. | AC 1 |
| FR-002 | Wähle das versionierte Format ausdrücklich je Dateivorgang. Speichere Version und Zahlenmodell. Der nächste Standardaufruf bleibt unverändert. / Explicitly opt in per file operation. Store version and numeric model. The next default call stays unchanged. | AC 1–2 |
| FR-003 | Bewahre Float64-Konstanten bitgenau und getrennt von ganzzahligen Verweisen, Speicheradressen und Sprungzielen. / Preserve Float64 constants bit for bit, separate from integer references, memory addresses and jump targets. | AC 2 |
| FR-004 | Begrenze Größen vor Speicheranforderungen. Prüfe Version, Vollständigkeit, Zahlenmodell und alle Verweise vor Übergabe an die VM. Kein Teilprogramm, kein Rückfall auf Alttext, keine Float64-Ausführung. / Bound sizes before allocation. Validate version, completeness, model and all references before VM handoff. No partial program, legacy fallback or Float64 execution. | AC 2–3 |
| FR-005 | Fehler und Abbruch erhalten Dateien und bestätigte Einstellungen. Diagnosen geben keine privaten Inhalte aus. / Errors and cancellation preserve files and confirmed settings. Diagnostics disclose no private content. | AC 3, Grenzfälle / Edge cases |

### Leitplanken / Constitution Requirements

Der Sprachdialekt bleibt unabhängig vom Dateiformat. Standard ist `Extended`. Ausdrückliches `Classic` in Compiler-API und IDE weist `?` und `!` ab. Bestehende öffentliche Aufrufe, Textgrenzen, Grammatik, Ganzzahlrechnung und Stapel-VM bleiben erhalten. Keine neuen Literale, Rechenoperationen, Optimierungen oder Ausführungsziele.

The source dialect stays independent of file format. The default is `Extended`. Explicit `Classic` in the compiler API and IDE rejects `?` and `!`. Preserve public calls, text limits, grammar, integer arithmetic and the stack VM. No new literals, arithmetic, optimizations or execution targets.

### Daten / Key Entities

Die Version beschreibt den Dateiaufbau. Das Zahlenmodell beschreibt die Werte. Ein Verweis wählt eine Konstante, eine Speicheradresse einen Platz und ein Sprungziel einen Befehl.

The version describes the file layout. The numeric model describes values. A reference selects a constant, a memory address selects a slot and a jump target selects an instruction.

## Erfolgskriterien / Success Criteria

- **SC-001** · AC 1. Beide Texte und unveränderte öffentliche Aufrufer liefern die bisherigen Ergebnisse. Alle 41 Katalogfälle behalten ihre erwarteten Ausgaben und Diagnosen. / Both texts and unchanged public callers give prior results. All 41 catalog cases retain expected outputs and diagnostics.
- **SC-002** · AC 2. Nach erneutem Öffnen unterscheiden sich null Felder und null Wertbits. / After reopening, zero fields and zero value bits differ.
- **SC-003** · AC 3. Alle fünf Fehler liefern Code und Fundstelle bei null ausgeführten VM-Befehlen. Fehler und Abbruch ändern weder Dateien noch Einstellungen. / All five faults give a code and location, zero VM instructions run and no existing files or settings change on failure or cancellation.

## Annahmen und Übungen / Assumptions and Quickstart

Die neue Formatwahl gilt für die Dateischnittstelle. CLI und IDE prüfen den Bestand. / The file interface offers the new choice. The CLI and IDE check existing behaviour.

Übungsquelle / Exercise source · [feature_output_bangstmt.pl0](../../tests/data/pl0/valid/feature_output_bangstmt.pl0)

1. **[Kommandozeile / CLI](../../src/Pl0.Cli/Program.cs)** · Nutze `compile` mit `--out demo.asm`. Wiederhole mit `--emit cod` und leite die Ausgabe nach `demo.cod`. Starte beide mit `run-pcode`. Erwartet wird jeweils `42`. / Compile with `--out demo.asm`. Repeat with `--emit cod`, redirecting output to `demo.cod`. Run each with `run-pcode`. Expect `42` twice.
2. **[Entwicklungsumgebung / IDE](../../src/Pl0.Ide/IdeMainView.cs)** · Übersetze die Quelle und exportiere ASM und COD über `IdeMainView.ExportCompiledCode`. Prüfe beide in der CLI. / Compile the source and export ASM and COD. Check both in the CLI.
3. **[PCodeSerializer](../../src/Pl0.Core/PCodeSerializer.cs)** · Lies die Texte aus `ToAsm` und `ToCod` jeweils mit `Parse(string)` und `Parse(TextReader, …)`. Vergleiche alle Befehle. / Read each writer’s text with both parsers. Compare all instructions.
4. **Dateitest / File test** · Wähle das neue Format für AC 2 mit zwei verschiedenen Konstanten, zwei Verweisen auf `3.75`, Speicherplatz 3 und gültigem Sprungziel 1. Prüfe danach AC 3. / Select the new format for AC 2 with two distinct constants, two references to `3.75`, memory slot 3 and valid jump target 1. Then check AC 3.

## Lokale Abnahme und Nachweise / Local acceptance and evidence

**Phasennachweis / Phase evidence · `specify`** · `6d70b391399de29520ec6452d27fbf2f8d1b8436`

Drei Eingabeprüfsummen stimmen mit dem [Laufstatus](autonomous-run-state.json) überein. / Three input hashes match the run state.

- [Manifest](../../requirements/intakes/series/tinypl0-delivery/manifest.json) · TP1-02 `Completed`, TP1-03 `Eligible`. [Prüfung / Review](../../requirements/intakes/series/tinypl0-delivery/intake-review-result.json) · `Ready`. [Katalog / Catalog](../../tests/data/expected/catalog/cases.json) · 41 Fälle / cases.
- Quellprüfung / Source review · `CompilerOptions.Default.Dialect` = `Pl0Dialect.Extended` in `Pl0Compiler.Compile` und / and `IdeCompilerOptionsRules.GetResetDefaults`. Die CLI wählt Extended ausdrücklich und lädt P-Code mit `Parse` vor `VirtualMachine.Run`. / The CLI selects Extended explicitly and parses P-code before VM execution.

**Dokumentation / Documentation Impact** · `UpdateRequired`. Das VM-Team ergänzt [Befehlssatz](../../docs/VM_INSTRUCTION_SET.md), Beispiele und API-Hilfe für Lernende ab Jahr 1 bei Formatänderungen. Deutsch vor Englisch, B2, gleiche Seite und Navigation. Text und Fehlerorte nach WCAG 2.2 AA mit Tastatur, VoiceOver, Playwright/axe und lynx prüfen. Nachweise in `docs/accessibility/`.

The VM team updates the instruction guide, examples and API help for first-year learners when the format changes. Use German then English at B2 on the same pages and navigation. Check text and error locations with the listed tools and record accessibility evidence.

**Sicherheit und Architektur / Security and architecture** · NIST SSDF, CWE Top 25. Die lokale Datei ist unvertrauenswürdig. Größenüberlauf und falsche Verweise vor der VM abfangen. Formatentscheidung unter `docs/architecture/adr/`, Bedrohungsmodell (STRIDE, CAPEC), Sicherheitsentscheidung, arc42 und Prüffälle unter `docs/security/` festhalten. Nur synthetische Daten verwenden. Revision, Eingabe, Soll, Ist und Grenzen belegen.

Treat local files as untrusted. Catch size overflow and invalid references before VM entry. Record the format decision, threats, security decision, arc42 controls and tests in the listed paths. Use synthetic data only. Record revision, input, expected and actual results and limits.

Für Lieferungen gelten SBOM und SLSA in `docs/security/supply-chain-evidence.md`. VEX bei bekannten Schwachstellen. OWASP Cheat Sheets und Proactive Controls für Eingaben, SAMM für Verbesserungen, OpenSSF Scorecard für öffentliche Abhängigkeiten. Rechtsfragen bleiben in `docs/security/regulatory-applicability.md`. ASVS, Zero Trust, C3A/C5 N/A wegen lokaler Verarbeitung ohne Dienst oder Cloud. AI-SBOM N/A, KI nur als Entwicklungswerkzeug.

Record SBOM and SLSA for delivery and VEX for known vulnerabilities. Use OWASP input guidance, SAMM for improvement and OpenSSF Scorecard for public dependencies. The project record governs regulatory scope. ASVS, Zero Trust and C3A/C5 are N/A for local processing without services or cloud. AI-SBOM is N/A for development tooling only.

**Prüfumfang / Verification scope** · macOS arm64, .NET 11, speichersicheres C# 15 / memory-safe C# 15. Windows, WSL2/Ubuntu und Linux optional / optional. Nur Text geprüft. TDD hier N/A bis zur Logikänderung. Alle zehn Prüfungen gelten dann in dieser Reihenfolge. Bei Formatänderung erneut prüfen. / Text review only. TDD is N/A until logic changes. All ten checks then apply in order. Repeat on format changes.

1. G01 · `FirstFormatRoundTrip` · TDD Rot/Grün / red/green
2. G02 · `PCodeValidationTests`
3. G03 · `PCodeFormatTests`
4. G04 · `CatalogCasesTests` + `VmCompatibilityTests` + `PCodeCompatibilityTests`
5. G05 · Regression · `dotnet test TinyPl0.sln --collect:"XPlat Code Coverage"`
6. G06 · DocFX · `docfx docfx.json`
7. G07 · `npm run test:docs:a11y`
8. G08 · `scan-agent-secrets.ps1`
9. G09 · `Test-NuGetPackages.ps1`
10. G10 · `gh pr checks --required`

**Laufgrenze / Run boundary** · Lokales 14er-Profil. Der ausdrückliche Auftrag `MergeAndSync` belässt Git, Prüfungen, Statistik, Freigabe und Auslieferung beim Koordinator. Keine Änderungen an Skripten, Vorlagen oder Agentenregeln. Nach Stopp nur ausdrücklich fortsetzen, bei abweichenden Eingaben blockieren. Keine Produktprüfung in dieser Phase.

Local 14-preset profile. The explicit MergeAndSync request reserves Git, gates, statistics, approval and release for the coordinator. Scripts, templates and agent rules stay unchanged. Resume after a stop only on request. Block on input drift. No product tests ran in this phase.
