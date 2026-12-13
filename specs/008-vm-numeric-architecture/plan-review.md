# TP1-02 · Planprüfung / Plan review

`plan-review` · 2026-12-13 · `564894b5ad994fdbca900b5d5236d51a051f89cd`

Versuch / Attempt `86bb878a-b57c-45c1-a255-c9ad99c3987f`

## Prüfergebnis und Belege / Gate decision and evidence

**Planprüfung bestanden, 1/1.** Der [Plan](plan.md) deckt 5/5 funktionale Anforderungen und 4/4 Abnahmepunkte des [Lastenhefts](../../requirements/intakes/archive/Lastenheft_VM_Numeric_Architecture.008-vm-numeric-architecture.md) ab. Keine offenen Sperren, Widersprüche zur Verfassung, Doppelungen oder ungeklärten Anforderungen. Die Aufgabenliste folgt laut Laufstatus erst danach. Aufgabenabdeckung daher N/A bis zur eigenen Analyse.

**Plan review passed, 1/1.** The plan covers all five functional requirements and all four acceptance points. No open blockers, constitution conflicts, duplicates or unclear requirements. Task coverage is N/A until the separate analysis after task generation.

`validate-autonomous-run-state.ps1` bestätigt `PlanReview/Active`. Zweig und Revision stimmen. SHA-256 stimmt für 7/7 Eingaben und 4/4 frühere Ergebnisse samt Nutzdateien. TP1-01 abgeschlossen, TP1-02 wählbar, Intake-Prüfung `Ready`. 14/14 Punkte der [Checkliste](checklists/requirements.md) mit [Spezifikation](spec.md), [Klärungen](clarifications.md) und Entwurf abgeglichen.

State validation passed. Branch and revision match. Verified all seven input hashes and four earlier results including their payloads. TP1-01 is complete, TP1-02 eligible and intake review Ready. Checked all 14 items against the specification, decisions and design.

## Abnahme und Risiken / Acceptance and risks

1. **AC1 · FR-003 · SC-001 · TRANSPORT** Die [Übung](quickstart.md) ergibt in C Basis 7 und Datenplatz 10. Nur der Testadapter transportiert `double 3.75` über Eingabe, Speichern, Laden und genau eine Ausgabe. Keine Rechnung, Umwandlung oder neue Syntax. Rückkehr mit ganzzahligen (P,B,T) zuerst (5,4,6), dann (2,1,3). Danach wieder Int32.
2. **AC2 · FR-001/002 · SC-002 · CONTROL** Im [Modell](data-model.md) schützt `Int` im Hauptprogramm erst die reservierten Kopfplätze 1–3. Jeder Aufruf schützt sofort ab `Cal` drei Plätze, auch oberhalb von T. Nur die Aufrufverwaltung ändert sie und gibt bei Rückkehr nur den eigenen Rahmen frei. In Run und Step alle neun Plätze einzeln prüfen, einschließlich anderer Adressen für denselben Platz (1+3=4, 1+6=7). Nach [Vertrag](contracts/numeric.md) vor jeder Wirkung Quelle und Ziel in allen aktiven Rahmen prüfen. Das gilt auch für Lit, beide Seiten von Lod, Sto, Eingabe, Ergebnisse und fehlende Operanden bei Rechnen, Jpc und Ausgabe.
3. **AC3 · FR-004 · SC-003 · TRANSPORT** Vor Befehl 10 Kopie ändern, weitergehen und neu starten. Gesicherte Register, Befehl, Zähler und typisierter Stapel bleiben gleich. Folgeschritt wie im unberührten Lauf. Im Gesamtlauf keine vollständige Kopie je Befehl.
4. **AC4 · FR-005 · SC-004 · COMPAT** Basis 1 und drei Datenwerte erzeugen keinen Rahmen. Niedrige Plätze bleiben frei. Ohne Int muss 7+2 einmal 9 und `Halted` liefern. Vor Logikänderung unveränderten Aufrufer und Referenz sichern. Nachgezählt sind 41 Fälle mit 20 Übersetzungsfehlern und 21 Läufen. Alle Diagnosen, bei Läufen auch P-Code, Ausgabe und Endzustand vergleichen.

**English**

1. Only test I/O carries double 3.75 through slot 10 in C, once each way. No arithmetic, conversion or new syntax. Verify both integer return states above and the next Int32 run.
2. Main needs an actual header reservation. Calls protect three slots immediately, even above T. Only call management may change them and release its own frame. Test all nine slots and aliases in both modes. Check every source and destination across live frames before effects, including implicit pushes, loads, stores, input, results and missing operands.
3. Edit a copy before instruction 10, step and restart. Compare the saved state including types and the next step against an untouched run. Avoid full copies per batch instruction.
4. Base 1 or three data values alone leave low slots usable. Require one 9 and Halted without Int. Freeze the unchanged caller and baseline first. Compare diagnostics for all 41 cases, including 20 compile failures. Compare code, output and final state for the 21 runnable cases.

## Befunde und Abhilfe / Findings and remediation

Offen / Open · Critical 0 · High 0 · Medium 0. R1–R3 konkretisieren bestehende Prüfschritte. / R1–R3 clarify existing checks.

- **R1 · Testabgrenzung / Test isolation** `VmExecutionSession.cs:215–228` schreibt heute vor dem Protokoll. Das VM-Team prüft mit `FirstProtectedStore` zuerst Rot, dann Grün. Bei `Int 0 3, Lit 0 7, Sto 0 2` genau einmal `StackFault` 99, P=2, Zähler=3. Keine Änderung an B, T, Typen oder Plätzen, kein Lesen, Entfernen oder Protokoll. Weitere Schritte wiederholen das Ergebnis. Nach `Cal 0 2` scheitert Lit bei P=2, Zähler=2. Für den echten Hostfehler in `VirtualMachineResourceBoundaryTests.cs:29` gemäß [Recherche](research.md) auf `Int 0 4, Lit 0 7, Sto 0 3` wechseln. Format 97, Eingabeende 98, Adressüberlauf, Abbruch 210 vor dem Holen und Hostfehler 211 getrennt prüfen.

  The current store writes before tracing. The VM team must show the intended failing assertion and then a pass. Check both fault positions and counts above. Require one diagnostic 99, unchanged registers B/T and typed slots, no read, pop or trace, and stable repeated steps. Move the host failure test to valid slot 4. Separate format, end of input, address overflow, cancellation before fetch and host failure.

  TDD → `FirstProtectedStore` · CONTROL → `VmFrameAccessTests` · TRANSPORT → `VmNumericTransportTests` · COMPAT → `CatalogCasesTests` + `VmCompatibilityTests`
- **R2 · Nachweise / Evidence** Alle zehn [Prüfdefinitionen](gate-requirements.json) haben passende Befehle in `quickstart.md:42–59` und `plan.md:69–71`. PowerShell liest 12 Anweisungen fehlerfrei. Auf macOS arm64 mit .NET 11 und C# 15 vor jedem Build/Test den Zähler erhöhen. Neue Testfilter müssen Treffer liefern, beide COMPAT-Suiten einzeln nachweisen. Für REGRESSION den Release-Build und die gesamte Lösung prüfen. Den XPlat-Bericht auswerten, mindestens 70 % Zeilen im Projektlauf. Für die Lieferung zusätzlich die [Sicherheitsrichtlinie](../../docs/secure-development/Richtlinie_Sichere-Entwicklung.md#L521) prüfen (80 % Zeilen je Projekt, 85 % Zweige der Schutzlogik). Für DOCFX/A11Y `VmState` in Playwright/axe und lynx ergänzen, XML, Tastatur und WCAG 2.2 AA prüfen.

  All ten checks have command matches. PowerShell parsed 12 statements. Advance the counter before each build or test. Require matches for new filters and both compatibility suites. Verify Release, the full suite and measured coverage against the separate run and release thresholds above. Include VmState in both accessibility paths and check XML and keyboard access.
- **R3 · Lieferung / Delivery** Der Koordinator verwendet für SUPPLY `pwsh -NoProfile -File scripts/Test-NuGetPackages.ps1 -Version 1.0.0` gemäß `eng/TinyPl0.PackageVersion.props` statt Skriptvorgabe 0.4.0. Version vor Ausführung erneut prüfen. SECURITY und PR erfordern zusätzlich zum Geheimnisscan und `gh pr checks --required` die Prüfung von Lieferumfang, Diagnosen und Reviews am selben Stand.

  The coordinator must recheck the package version and pass it explicitly. Verify the delivery set, diagnostic privacy and reviews at the same revision alongside the scan and required PR checks.

**Grenze / Limits.** NIST SSDF und CWE Top 25 gelten für Eingaben, Adressgrenzen und Kopien. Programm vorab prüfen, tatsächliche Plätze vor Zugriff in 64 Bit prüfen. Weitere Anwendbarkeit und begründete Ausnahmen gemäß Plan, Zeilen 53–61. Reine Textprüfung. Produkttests und DocFX hier N/A bis zur Logik- bzw. XML-Änderung. Alle zehn Ausführungsnachweise, Freigaben und MergeAndSync bleiben beim Koordinator.

NIST SSDF and CWE Top 25 cover inputs, address bounds and copies. Validate programs first and check resolved slots in 64 bits before access. See the plan for remaining standards and exclusions. Text review only. Product tests and DocFX resume with logic or XML changes. The coordinator retains all ten execution checks, approvals and MergeAndSync.
