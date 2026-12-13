# TP1-03 · Umsetzungsplan / Implementation plan

2026-12-13 · `codex/009-pcode-format-extensions` · [Auftrag / Intake](../../requirements/intakes/archive/Lastenheft_PCode_Format_Extensions.009-pcode-format-extensions.md) · [Spezifikation / Specification](spec.md) · [Klärungen / Decisions](clarifications.md)

## Technischer Kontext und Aufbau / Technical context and project structure

P-Code beschreibt Befehle für die virtuelle Maschine (VM). Plane in `src/Pl0.Core/`
eine separate Dateischnittstelle `PCodeFile` mit `SaveV1` und `LoadV1`.
Diese Wahl gilt nur für den Aufruf. Ein eigenes `PCodeDocument` trennt 64 Wertbits
von ganzzahligen Verweisen und Adressen. Es gibt keinen Weg von dort zur VM.
Die Prüfung braucht lineare Zeit und höchstens 10 000 Befehle und 10 000 Konstanten.

Plan a separate Core file interface for P-code, the instructions of the virtual
machine (VM). Choose version 1 for each save and load. A separate document keeps
64 value bits apart from integer references and addresses. It has no VM path.
Validation takes linear time with at most 10,000 instructions and 10,000 constants.

[Befunde / Research](research.md) · [Datenmodell / Data model](data-model.md) · [Dateivertrag / Contract](contracts/pcode.md) · [Übungen / Quickstart](quickstart.md)

| Auftrag → Spezifikation / Intake → specification | Entwurf und Abnahme / Design and acceptance |
|---|---|
| 1 → FR-001, AC 1, SC-001 | `PCodeSerializer.ToAsm`, `ToCod`, `Parse(string)`, `Parse(TextReader, …)`, Int32, Opcodes 0–7, `Inc` → `Int`. CLI `run-pcode` liest vor `VirtualMachine.Run`. IDE `ExportCompiledCode` schreibt Text, `RunCompiledCode` nutzt Speicher. / CLI parses before execution. IDE exports text and runs in memory. G04–G05 |
| 2–3 → FR-002, FR-003, AC 1–2, SC-002 | Nach erneutem Öffnen null Abweichungen bei Version, Modell, Reihenfolge, Bits und Zielen. Nächster Textaufruf unverändert. / Reopen with zero differences in version, model, order, bits and targets. Next text call unchanged. G01, G03–G04 |
| 4 → FR-004, FR-005, AC 3, SC-003 | Vor Speicheranforderung begrenzen. Nie Teildaten, Textfallback oder VM-Start. Bei Fehler und Abbruch bleiben Ziel und Einstellungen gleich. / Bound before allocation. No partial data, fallback or VM entry. Preserve target and settings on failure and cancellation. G02–G03 |

## Verfassungsprüfung / Constitution check

Vor Recherche und nach Entwurf geprüft · [Level-2-Register TinyPl0](../../constitution.md#level-2-project-environment-registry--level-2-projektumgebungsregister).
macOS arm64, Rider, .NET 11, speichersicheres C# 15, lokale Dateien, keine neuen
Pakete. Core bleibt unabhängig. VM nutzt Core, CLI und Terminal.Gui-IDE nutzen beide.
Öffentliche Aufrufe, Textgrenzen, Grammatik, Int32-Rechnung und Ausführungsziel bleiben.
Extended bleibt Standard. Classic in API und IDE weist `?` und `!` ab.
Float64 nur in Dateien. Keine Optimierung oder neuen Literale.

Checked before research and after design against the TinyPl0 registry row.
Use the stack above, memory-safe C# and local files without new packages.
Core stays independent. VM uses Core. CLI and IDE use both. Preserve public calls,
text limits, grammar, integer arithmetic and execution target. Extended remains
the default. Explicit Classic in API and IDE rejects both I/O forms. Float64 is
file-only. No optimization or new literals.

**Komplexität / Complexity tracking** · Keine Ausnahme. Das begrenzte zweite Modell
verhindert die Verwechslung von Tabellenindex und direktem Wert. / No exception.
The bounded second model prevents mixing up table indices and immediate values.

**Lokales Profil / Local profile** · [14 Presets](../../.specify/presets/.registry), Suffix / suffix `-governance`.

- Entwurf und Prüfung / Design and review · security, secure-development-assurance, architecture, isaqb-architecture, a11y, cross-platform.
- Eingaben und Steuerung / Inputs and coordination · intake-authoring, intake-review, intake-sequencing, model-routing, autonomous-run, project-statistics.
- agent-parity, parallel-autonomous-run · N/A, keine geänderten Regeln, Skripte oder Vorlagen, keine Parallelität. / No rule, script or template changes, no parallel work.

## Prüfplan / Verification plan

[Gate-Vertrag / Gate contract](gate-requirements.json) · Alle zehn Prüfungen gelten auf macOS arm64.
Der Koordinator erfasst in `specs/009-pcode-format-extensions/evidence.md` vor der
ersten Änderung den Ausgangsstand. Je Prüfung folgen Revision, Eingabe, Soll, Ist,
Befehl, Plattform, Exitcode, Fehlerausgabe und Grenzen. Fehlende oder fehlgeschlagene
optionale Läufe auf Windows, WSL2/Ubuntu und Linux getrennt nennen.

All ten checks apply on macOS arm64. Before implementation the coordinator records
the baseline at the path above. For each check record revision, input, expected and
actual results, command, platform, exit code, errors and limits. List missing or
failed optional Windows, WSL2/Ubuntu and Linux runs separately.

G01–G04 verwenden / use `dotnet test tests/Pl0.Tests/Pl0.Tests.csproj --filter`
mit dem jeweiligen Ausdruck / with the corresponding expression.

| Nr. | Befehl oder Filter / Command or filter | Nachweis / Proof |
|---|---|---|
| G01 | `FullyQualifiedName~FirstFormatRoundTrip` | Testgetrieben (TDD) erst rot, dann grün mit echter Datei / Test-first red then green with a real file |
| G02 | `FullyQualifiedName~PCodeValidationTests` | Alle fünf Fehler einzeln, Code und Byte, null VM-Schritte, Abbruch und Schreibfehler / Five isolated faults, code and byte, zero VM steps, cancellation and write failure |
| G03 | `FullyQualifiedName~PCodeFormatTests` | Höchstgröße, Überlauf, letzte Referenz, Bitmuster, explizite Wahl / Maximum size, overflow, last reference, bit patterns, explicit choice |
| G04 | Gemeinsamer Filter unten / Combined filter below | 41 unveränderte Katalogfälle, Ausgaben, Diagnosen, öffentliche Aufrufer und beide Texte / 41 unchanged catalog cases, outputs, diagnostics, public callers and both texts |
| G05 | `dotnet test TinyPl0.sln --collect:"XPlat Code Coverage"` | Gesamte Regression einschließlich Architektur, mindestens 70 %, Ziel 80 % / Full regression including architecture, minimum 70%, target 80% |
| G06 | `docfx docfx.json` | Anleitung und API erzeugen / Generate guide and API |
| G07 | `npm run test:docs:a11y` | Playwright, axe, lynx und gezielte Textprüfung / Playwright, axe, lynx and focused text review |
| G08 | `pwsh -NoProfile -File scripts/scan-agent-secrets.ps1 -WorkspaceRoot . -FailOnHigh` | Geheimnisse ausschließen / Exclude secrets |
| G09 | `pwsh -NoProfile -File scripts/Test-NuGetPackages.ps1` | Core und VM unabhängig nutzen / Independent Core and VM consumer |
| G10 | `gh pr checks --required` | Pflichtprüfungen der aktuellen PR-Revision / Required checks for current PR revision |

G04 · `"FullyQualifiedName~CatalogCasesTests|FullyQualifiedName~VmCompatibilityTests|FullyQualifiedName~PCodeCompatibilityTests"`

Vor Rot gesamte Lösung samt Test prüfen (`dotnet restore TinyPl0.sln --locked-mode`,
`dotnet build TinyPl0.sln --no-restore`). In `tests/Pl0.Tests/PCodeFormatTests.cs`
zuerst einen kompilierbaren xUnit-`[Fact]` mit dem 68-Byte-Beispiel schreiben.
Nur die erwartete fehlende Dateifunktion zählt als Rot. Dann minimal umsetzen.
In `tests/Pl0.Tests/` die Klassen für G02 und die neue Textprüfung in G04 ergänzen.
Fehler einzeln mit festem Soll prüfen. Vor jedem Build und Test
den Build-Zähler genau einmal erhöhen. In `src/Pl0.Ide/Pl0.Ide.csproj` Version,
AssemblyVersion und FileVersion mit Minor 9 und Patch laut Commitzahl nach Commit
abgleichen. In `docs/ide-worklog.md` belegen.

Check the full build and test surface before red. Start with a compilable test for
the 68-byte example. Only the expected missing file behaviour counts as red.
Implement the minimum. Add validation and text compatibility tests in the same project.
Isolate further faults with explicit expectations.
Increment the build counter once before every build and test. Align all three
version fields with minor 9 and the post-commit branch count as patch. Record the change.

## Sicherheit und Dokumentation / Security and documentation

NIST SSDF und CWE Top 25 · Eingaben als fremd behandeln. Ungeprüfte Größen,
Überläufe und falsche Ziele an der Dateigrenze abweisen. Nur synthetische Daten,
keine privaten Pfade oder Inhalte protokollieren. Format und Speicheraufwand in
`docs/architecture/adr/0005-pcode-format.md` begründen. Unter `docs/security/`
folgende Nachweise bei der Umsetzung prüfen und ergänzen.

Treat files as untrusted. Reject unchecked lengths, overflow and bad targets at the
file boundary. Use synthetic data and keep private paths and content out of logs.
Record layout and memory costs in the architecture decision above. Review and
update these security records during implementation.

- `threat-model.md` (STRIDE, CAPEC), `adr/0004-pcode-format.md`, `arc42-security.md`, `security-checklist.md`, `security-quality-scenarios.md` · Größenprüfung und sicheres Ersetzen nach OWASP Cheat Sheets und Proactive Controls / Bounds and safe replacement using OWASP input guidance.
- `dependency-audit.md`, `supply-chain-evidence.md` · NuGet-Aktualität, begründete Bindungen, OpenSSF Scorecard, SBOM je Lieferung, SLSA-Herkunft, VEX bei bekannten Schwachstellen / NuGet currency, justified pins, OpenSSF Scorecard, release inventory, provenance and VEX for known issues.
- `samm-assessment.md`, `regulatory-applicability.md` · OWASP SAMM und bestehende Bewertung von DS-GVO, KI-VO, CRA, NIS2 und DORA prüfen / Review improvements and existing regulatory scope.
- ASVS, Zero Trust, C3A/C5 N/A · lokal ohne Dienst oder Cloud. AI-SBOM N/A · KI nur Werkzeug. Bei Grenzänderung neu prüfen. / Local files without service or cloud. AI only as tooling. Reassess on boundary changes.

**Documentation Impact · UpdateRequired** · VM-Team aktualisiert bei Formatänderung
`docs/VM_INSTRUCTION_SET.md`, Beispiele, `docs/TRACEABILITY_MATRIX.md` und öffentliche
XML-Hilfe vollständig. Private, lokale und generierte Teile ausnehmen. CS1591 aktiv
lassen. Kurze zweisprachige Warum-Kommentare prüfen. Ab Ausbildungsjahr 1 Begriffe
erklären, Deutsch vor Englisch B2, gleiche Navigation, lokale DocFX-Ausgabe.
Unter `docs/accessibility/009-pcode.md` WCAG 2.2 AA an Anleitung und API in
`_site/` mit G07, Tastatur, VoiceOver und lesbaren Fehlerorten belegen.

On format changes the VM team updates the guide, examples, traceability and complete
public XML help. Exclude private, local and generated details. Keep CS1591 enabled.
Review bilingual comments explaining decisions. Explain terms for first-year learners,
German before English at B2, same navigation. Check generated guide and API with G07,
keyboard, VoiceOver and readable error locations. Record results at the path above.

## Phasennachweis und Übergabe / Phase evidence and handoff

`plan` · `6d70b391399de29520ec6452d27fbf2f8d1b8436` · [Laufstatus / State](autonomous-run-state.json).
Sechs Eingabeprüfsummen bestätigt. TP1-02 abgeschlossen, TP1-03 zugelassen,
Review `Ready`, [11/11 Prüfpunkte](checklists/requirements.md), 41 Katalogfälle.
Nur Entwurf und Vertragsprüfung. Produkt-TDD hier N/A bis zur Logikänderung.
G01–G10 sind geplant. Nächste Grenze ist die Planprüfung.

Verified six accepted hashes. TP1-02 complete, TP1-03 eligible, review ready,
11 of 11 checklist items complete and 41 catalog cases. Design and contract review
only. Product TDD is N/A until logic changes. G01–G10 are planned. Plan review is next.

**MergeAndSync** · Nur der Koordinator steuert Git, Statistik, Prüfungen, Freigabe und
Lieferung über einen Pull Request nach `main`. Vor Umsetzung müssen Planprüfung und
Aufgabenanalyse widerspruchsfrei sein. Bei Abweichung, fehlendem Nachweis oder offener
Review-Anfrage stoppen. Nach Pause nur ausdrücklich fortsetzen, laufende Vorgänge,
Rechte und Eingaben erneut prüfen. Keine Laufdaten oder Geheimnisse versionieren.

Only the coordinator owns Git, statistics, checks, approval and delivery by pull
request to main. Resolve plan and task analysis findings before implementation.
Stop on drift, missing proof or unresolved review. Explicitly resume after a pause
and recheck operations, authority and inputs. Exclude runtime data and secrets from Git.

Hilfen / Helpers · `.specify/presets/autonomous-run-governance/scripts/`

- `validate-autonomous-run-state.ps1 -State specs/009-pcode-format-extensions/autonomous-run-state.json` und / and `validate-autonomous-phase-result.ps1` · Zustand und Ergebnis je Grenze prüfen / Validate state and result at each boundary.
- `validate-autonomous-delivery-set.ps1 -Repo . -Intended $paths` · Änderungen und benannte neue Dateien lesend prüfen, mit `-Staged` wiederholen / Check tracked changes and named new files read-only, repeat for the exact index.
- `validate-autonomous-gate-evidence.ps1` · `$TMPDIR/TP1-03/PreMerge.json` an Vertrags-Hash und geprüften Commit binden. Befehle und Runner aus Definitionen oder Logs belegen. `$TMPDIR/TP1-03/PostMerge.json` mit Vorgänger-Hash und Merge-Commit prüfen. / Bind proof to the contract hash and reviewed commit. Verify real commands and runners from definitions or logs. Validate the second snapshot against its predecessor and merge commit.
- `docs/project-statistics.md`, `docs/project-statistics/report.md` · Nur beauftragt, Vorschau und gleiche Inhaltsrevision, 80/125 Zeilen je Arbeitstag / Authorized preview and same content revision only, 80/125 lines per workday.
- `evidence.md` · PR, Review, Merge und Synchronisierung getrennt belegen. Erst nach Abschluss `completion-report.md` und Rückblick. / Record PR, review, merge and sync separately. Report and retrospective only after completion.
