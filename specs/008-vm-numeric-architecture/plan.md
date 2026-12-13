# TP1-02 · Umsetzungsplan / Implementation plan

2026-12-13 · `codex/008-vm-numeric-architecture` · [Lastenheft / Intake](../../requirements/intakes/archive/Lastenheft_VM_Numeric_Architecture.008-vm-numeric-architecture.md) · [Spezifikation / Spec](spec.md) · [Klärungen / Decisions](clarifications.md) · [Checkliste / Checklist](checklists/requirements.md)

Die virtuelle Maschine (VM) markiert die drei Steuerplätze im Hauptprogramm erst bei Reservierung durch `Int`, bei jedem Aufruf sofort ab `Cal`. Nur die Aufrufverwaltung darf sie ändern. Jeder Datenzugriff prüft den tatsächlichen Platz in allen aktiven Rahmen. B = 1 allein sperrt nichts. Nur der Testzugang transportiert `3.75` als `double`. Der Debugger erhält unabhängige Kopien.

The virtual machine (VM) marks three control slots when `Int` reserves them in main and immediately on each `Cal`. Only call management may change them. Every data access checks the actual slot across all live frames. B = 1 alone blocks nothing. Only test I/O carries `3.75` as a double. The debugger receives independent copies.

## Technischer Kontext und Aufbau / Technical context and project structure

[Register TinyPl0](../../constitution.md#L733) · macOS auf Apple Silicon, Rider, .NET 11, C# 15, xUnit. Windows, WSL2/Ubuntu und Linux optional, Ausfälle und fehlende Läufe ausweisen. In `src/Pl0.Vm/` bleibt `VmExecutionSession` der einzige Befehlsdecoder für `VirtualMachine` und `SteppableVirtualMachine`. Nur Abhängigkeit zu Pl0.Core. CLI und Terminal.Gui-IDE bleiben Nutzer beider Module. Keine neue Bibliothek, Datei oder Einstellung für Zahlentypen.

Use the TinyPl0 registry stack above. Record skipped and failed optional platforms. Keep one decoder for full and stepped execution. The VM depends only on Core. CLI and IDE consume both. No new numeric library, file or setting.

Extended bleibt Standard. Classic weist `?` und `!` ab. Infix, Int32, `[` und `]`, Opcodes 0–7, Lesealias `Inc`, alte Dateien und Serialisierung erhalten. Unbekannte Optionen aktivieren nichts. Keine Gleitkommarechnung, neuen Literale, Optimierung oder CLR-Ausführung.

Keep Extended by default and reject I/O syntax in Classic. Preserve infix, Int32, bracket comparisons, opcodes 0–7, the Inc read alias and legacy file encoding. Unknown options enable nothing. Exclude floating-point arithmetic, new literals, optimisation and CLR execution.

## Entwurf und Reihenfolge / Design and sequence

[Quellenbefunde / Research](research.md) · [Zustandsmodell / Data model](data-model.md) · [Zugriffsvertrag / Access contract](contracts/numeric.md) · [Übung und Prüfkommandos / Exercise and checks](quickstart.md) · [Zehn Lieferprüfungen / Ten delivery gates](gate-requirements.json)

1. **FR-005 · AC4 · SC-004** Vor der ersten Logikänderung den unveränderten Aufrufer und [41 Katalogfälle](../../tests/data/expected/catalog/cases.json) am Ausgangsstand sichern. Je Fall Dialekt, Optionen, Eingabe, Übersetzung und Diagnosen vergleichen. Für 21 ausführbare Fälle zusätzlich Referenz-P-Code, Ausgabe, Abschlussgrund, Zähler, Register und vollständigen Stapel vergleichen. 20 erwartete Übersetzungsfehler ohne VM-Lauf. Rahmenloses 7 + 2 → 9 und `Halted` sowie drei freie Datenplätze gesondert testen.
2. **FR-001, FR-002 · AC2 · SC-002** Erster xUnit-`[Fact]` in `tests/Pl0.Tests/VmFrameAccessTests.cs` ist `FirstProtectedStore`. Bei `Int 0 3`, `Lit 0 7`, `Sto 0 2` mit Protokoll in beiden Modi P = 2, Zähler 3, `StackFault`, einmal 99 und keine Änderung erwarten. Erst fehlschlagen lassen, dann Schutz ergänzen und erneut prüfen. Alle neun Plätze, andere Basen, vorzeitigen Zugriff nach `Cal`, Freigabe, fehlende Operanden und alle Wege im Vertrag einzeln prüfen. Nie T vorab ändern.
3. **FR-003 · AC1 · SC-001** In `VmNumericTransportTests.cs` den Weg Hauptprogramm → A → C mit typisiertem Testadapter prüfen. Internen Testzugriff für Pl0.Tests vorsehen, keine neue öffentliche Überladung. Gleicher Typ und Wert genau einmal aus C. Beide Rückwege und den nächsten Int32-Lauf prüfen.
4. **FR-004 · AC3 · SC-003** In derselben Suite Kopien von `VmState`, `VmStepResult` und `VmExecutionResult` ändern. Null Abweichungen bei gesicherter Aufnahme und Vergleichslauf verlangen. `VmCompatibilityTests.cs` prüft zusätzlich die alten Aufrufe und die Endzustände aus Schritt 1.
5. **CHK013–014** Je Fehler ein eigener Sollwert. Format, Eingabeende, Adressüberlauf, Hostfehler und Abbruch getrennt prüfen. Bestätigte Werte, Dateien und Einstellungen erhalten. Null Teilausgaben beim Testadapter. Fremde Hostwirkungen sind nicht rückgängig zu machen. Für jede Änderung erst den eigenen Fehler nachweisen, dann die Korrektur und die vollständige Regression.

**English**

1. Freeze the unchanged caller and all 41 cases before changing logic. Compare dialect, options, input, compilation and diagnostics for all. For 21 runnable cases compare golden code, output, reason, count, registers and full stack. Expect 20 compile failures. Also test unframed addition and three free data slots.
2. Start with the protected store above in both modes. Observe the failing assertion, implement the guard and repeat. Check nine targets, aliases, access before allocation, reuse after return, missing operands and every access in the contract. Never update T early.
3. Use a test-only internal adapter accessible to Pl0.Tests. Expect one exact typed output from C, correct returns to A and main, and normal Int32 on the next run.
4. Edit returned arrays. Require zero changes in the saved state or reference run. Check legacy calls and baseline final states separately.
5. Give each negative case its own expectation. Separate format, end of input, address overflow, host failure and cancellation. Preserve confirmed data, files and settings. Expect no partial test output. External host effects cannot be undone. Show failure, fix and full regression for each change.

## Verfassungsprüfung / Constitution Check

Vor Recherche und nach Entwurf geprüft. Keine Ausnahme erforderlich. Die [14 lokalen Presets](../../constitution.md#L1023) gelten gemäß Register. Skript- und Agentenabgleich N/A ohne gemeinsame Regel- oder Werkzeugänderung. Parallelbetrieb N/A im Einzelauftrag.

Checked before research and after design. No exception required. Use the linked 14-preset inventory. Script and agent parity are N/A without shared rule or tooling changes. Parallel work is N/A for this single phase.

- **Nachweis / Evidence** Vor Codeänderungen `specs/008-vm-numeric-architecture/evidence.md` anlegen. Abschnitte TDD, Version, XML, Regression, Sicherheit, Lieferung. TDD bedeutet zuerst testen. Nur eigene erwartete Fehler als Rot zählen. Revision, Plattform, Befehl, Exitcode, Eingabe, Soll, Ist, Prüfsummen von Ergebnis und Entscheidung, unerwartete Schreibzugriffe und Grenzen festhalten. `docs/TRACEABILITY_MATRIX.md` ergänzen.

  Create the evidence file before coding. Record test-first failures, versions, XML, regression, security and delivery. Count only expected local failures as red. Record revision, platform, command, exit, input, expected and actual results, payload and decision hashes, unintended writes and limits. Update traceability.
- **Version und Tests / Version and tests** Vor jedem `dotnet build` und `dotnet test` genau einmal Build erhöhen. In `src/Pl0.Ide/Pl0.Ide.csproj` Version, AssemblyVersion und FileVersion auf `1.8.<Commitzahl nach Commit>.<Build>` abstimmen. `docs/ide-worklog.md` pflegen. Zeilenabdeckung mindestens 70 %, Ziel 80 %. Architekturtests und vollständige Lösung einschließen.

  Increment Build once before every build or test. Align all three fields to major 1, feature 8, post-commit branch count and Build. Maintain the worklog. Run the entire solution including architecture tests. Minimum line coverage 70%, target 80%.
- **Dokumentation / Documentation Impact · UpdateRequired** VM-Team aktualisiert `docs/VM_INSTRUCTION_SET.md` und öffentliches XML zu Zugriff und Kopien. Parameter, Rückgaben und zugesicherte Ausnahmen erklären. Lokales, Privates und generierter Bestand ausgenommen. Keine globale oder projektweite CS1591-Unterdrückung. Kurze Warum-Kommentare prüfen. Deutsch zuerst, Englisch B2, Fachbegriffe für alle drei IT-Berufe ab Jahr 1 erklären. Lokale Leserwege und Navigation erhalten, kein Home-Abgleich. DocFX sowie Playwright/axe und lynx im selben Auftrag unter `docs/accessibility/008-vm-numeric.md` belegen. WCAG 2.2 AA, Text und Tastatur, bei Terminaländerung VoiceOver.

  The VM team updates the guide and public XML including parameters, returns and promised exceptions. Exclude locals, private and generated details. No broad CS1591 suppression. Review short comments explaining decisions. Explain terms for first-year learners in all three IT occupations, German then English B2. Retain local navigation without Home sync. Record DocFX, Playwright/axe, lynx, keyboard and text checks together. Add VoiceOver if terminal output changes.

## Sicherheit und Risiken / Security and risks

Speichersicheres C# erfüllt Prinzip XI. NIST SSDF und CWE Top 25 gelten für P-Code, Host und Kopien. Eingaben vor Ausführung und Plätze vor Zugriff prüfen. Nur synthetische Daten, keine privaten Inhalte oder Agentenprotokolle. `docs/architecture/adr/0004-vm-numeric.md` beschreibt Ablauf, Speicherbedarf und Risiken. Unter `docs/security/` die Entscheidung in `adr/0003-frame-integrity.md` begründen. `threat-model.md` (STRIDE und CAPEC), `arc42-security.md`, `security-quality-scenarios.md` und `security-checklist.md` mit AC2 abgleichen. OWASP Cheat Sheets und Proactive Controls für Eingaben, SAMM zur Nachprüfung in `samm-assessment.md`.

Memory-safe C# meets principle XI. Apply NIST SSDF and CWE Top 25 at program, host and snapshot boundaries. Validate programs before execution and slots before access. Use synthetic data only. Document flow, memory cost and risks in the architecture decision. Review frame integrity, threats, quality scenarios and secure coding against AC2 in the named records. Use OWASP input guidance and follow up in SAMM.

`docs/security/dependency-audit.md` führt NuGet-Stand, Sperrdateien und begründete Versionsbindungen mit Prüftermin. `docs/security/supply-chain-evidence.md` führt SBOM je Lieferung, SLSA-Herkunft und OpenSSF Scorecard. VEX N/A ohne Befund. ASVS, Zero Trust, C3A/C5 N/A ohne Webdienst, Fernverwaltung oder Cloud. AI-SBOM N/A bei reiner Werkzeugnutzung. Bei Änderung neu prüfen. DS-GVO, KI-VO, CRA, NIS2 und DORA gemäß `docs/security/regulatory-applicability.md`.

Record dependency currency, locks and pin justifications with review dates. Track release inventories, provenance and Scorecard in the supply-chain record. VEX is N/A without findings. ASVS, Zero Trust and cloud controls are N/A for a local VM without remote services. AI-SBOM is N/A for development tooling only. Reassess on change. Use the existing regulatory record.

## Übergabe / Autonomous delivery plan

Nur der Koordinator führt `MergeAndSync`, Git, Statistik, Freigaben, Prüfungen und Veröffentlichung aus. Nach Planreview erst Aufgaben und Analyse ohne offene Sperren. Bei Pause am Phasenende stoppen. Nur ausdrücklich fortsetzen, nachdem Auftrag, laufende Vorgänge, Revision und Eingaben erneut geprüft sind. Bei Abweichung anhalten. Der Koordinator prüft `autonomous-run-state.json` an jeder Grenze und bearbeitet gemeinsame Dateien nacheinander.

Only the coordinator handles MergeAndSync, Git, statistics, approvals, checks and release. Require plan review, tasks and analysis with no blocking findings before implementation. Stop at the phase boundary on pause. Resume explicitly after rechecking authority, in-flight work, revision and inputs. Stop on drift. Validate state at each boundary and serialise shared edits.

- Vor dem Push `scripts/scan-agent-secrets.ps1 -FailOnHigh`, Paketprüfung `scripts/Test-NuGetPackages.ps1` mit Projektversion und Lieferumfang prüfen. Statistik nach Inhaltscommit und Probelauf aus derselben Revision in `docs/project-statistics.md` (80/125 Zeilen je Arbeitstag) und `docs/project-statistics/report.md` belegen.
- Geschütztes `main` nur über Pull Request (PR). `gh pr checks --required`, Reviews und offene Diskussionen am exakten Stand prüfen. Befehle und Plattformen aus Definition oder Laufprotokoll belegen. Fehlende, veraltete oder widersprüchliche Belege sperren die Lieferung.
- Unter `.specify/presets/autonomous-run-governance/scripts/` mit PowerShell `validate-autonomous-delivery-set.ps1 -Repo $root -Intended $paths` für Änderungen und benannte neue Dateien, danach mit `-Staged` prüfen. `validate-autonomous-gate-evidence.ps1 -Requirements $requirements -Evidence $snapshot -Head $head` für `$TMPDIR/TP1-02-<head>/PreMerge.json` und separat `PostMerge.json` mit `-MergeCommit`. Schema 2.0, je Prüfung ein Primärbeleg, Hash des Vertrags und nach Merge zusätzlich Pfad und Hash des ersten Belegs. Exitcode und Fehlerausgabe prüfen.
- Merge, Synchronisation und letzte Prüfungen in `evidence.md` nachtragen. Erst beim Featureabschluss `completion-report.md` und Übergabe an `retrospective.md`.

Before push, scan for secrets and verify packages and the delivery set. Preview both statistics reports from the same content commit. Protect main through a PR. Verify required checks, reviews and discussions at the reviewed revision using actual commands and platforms. Missing, stale or conflicting evidence blocks delivery. Use the named validators for tracked, new and staged paths and separate temporary snapshots. Bind one primary row per gate to the contract and revision. After merge bind the accepted first snapshot and merge commit. Check exit and errors. Keep merge and sync proof in evidence.md. Report and hand over for retrospective only at feature completion.

## Phasennachweis / Phase evidence

**Plan · 1/1 · `564894b5ad994fdbca900b5d5236d51a051f89cd`** · Versuch / Attempt `6ac0c214-9791-490a-9702-48141666c5ea`

Laufstatus gültig, sechs Eingabeprüfsummen und drei Vorgängerergebnisse bestätigt. TP1-01 abgeschlossen, TP1-02 wählbar, Intake-Prüfung Ready. 14 Prüfpunkte, fünf Funktionsanforderungen und vier Abnahmepunkte zugeordnet. 41 Quelldateien und 21 P-Code-Referenzen vorhanden. Zehn Prüfdefinitionen nach Vorlage. Nur Entwurf. Produkt-TDD, Build, DocFX und Lieferung hier N/A bis zur Umsetzung. Nächste Grenze ist die Planprüfung.

Run state validated. Six input hashes and three prior results match. TP1-01 complete, TP1-02 eligible, intake review Ready. Mapped 14 checks, five functional requirements and four acceptance points. Found 41 sources and 21 golden files. Ten gate definitions follow the template. Design only. Product TDD, build, DocFX and delivery are N/A until implementation. Stop before plan review.
