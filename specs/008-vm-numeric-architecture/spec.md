# TP1-02 · Adressen und Rechenwerte trennen / Separate addresses and operands

**Spezifikation / Feature Specification** · 2026-12-13 · Draft · `codex/008-vm-numeric-architecture`

**Quelle / Input** · [TP1-02-FR und TP1-02-AC / Requirements and acceptance](../../requirements/intakes/archive/Lastenheft_VM_Numeric_Architecture.008-vm-numeric-architecture.md)

Die virtuelle Maschine (VM) führt P-Code aus. Der Stapel speichert Werte. Jeder Aufruf erhält dort einen eigenen Bereich, den Rahmen. Drei Steuerplätze halten Verweise und die Rücksprungadresse. Lernende sollen einen Wert durch zwei Aufrufe verfolgen können, ohne dass er die Rückkehr steuert.

The virtual machine (VM) runs P-code. The stack stores values. Each call gets its own stack area called a frame. Three control slots hold links and the return address. Learners should be able to follow a value through two calls without letting it control the return.

## Nutzung und Prüfung / User Scenarios & Testing

### US1 · Sicher zurückkehren / Return safely (P1, AC1–2)

Eine Auszubildende prüft zuerst den Rückweg, weil ein falscher Verweis den Ablauf ändert. Beide Versuche starten getrennt.

1. Das Hauptprogramm ruft die Prozedur A auf, A ruft C auf. Vor jedem Aufruf Fortsetzung, Rahmenbasis und Stapelhöhe notieren. In C über die Testschnittstelle `3.75` vom Typ `double` (Gleitkommazahl) einlesen, als Datenwert speichern, laden und ausgeben. Erwartet wird genau einmal derselbe Wert mit demselben Typ. Bei C → A und A → Hauptprogramm müssen jeweils alle drei notierten Werte stimmen.
2. Je Steuerplatz einen frischen Lauf starten. Im eigenen und in jedem erreichbaren äußeren Rahmen einen Datenzugriff zum Schreiben versuchen. Vor der ersten Änderung muss eine Diagnose erscheinen. Auch bei eingeschalteter Speicherprotokollierung darf keine Ausgabe entstehen (FR-002).

A trainee checks the return path first because a wrong link changes execution. Start the two tests separately.

1. Main calls A and A calls C. Before each call record the continuation, frame base and stack height. In C read `3.75` as a `double` (floating-point value) through test input, store it as data, load it and output it. Expect exactly one value of the same type and value. Check all three recorded items on each return, first to A and then to main.
2. Start a fresh run for each control slot. Attempt a data write in the current frame and every reachable outer frame. Expect a diagnostic before any change and no output even with store tracing enabled (FR-002).

```mermaid
flowchart LR
  M["Hauptprogramm / Main"] --> A --> C["C · 3.75 als double / as double"]
  C -->|Rückkehr / Return| A -->|Rückkehr / Return| M
```

### US2 · Bestehende Programme ausführen / Run existing programs (P1, AC4)

Ein Anwender benötigt seine bisherigen Ganzzahlprogramme unverändert. Mit dem alten Aufrufer den Katalog und getrennt den handgeschriebenen P-Code ohne Rahmen prüfen. Zwei geladene Werte 7 und 2 addieren, ausgeben und zurückkehren. Die Ausgabe ist `9`, das Programm hält regulär.

A user depends on existing integer programs. Use the unchanged caller for the catalog and separately test handwritten P-code without a frame. Load 7 and 2, add, output and return. The output is `9` and the program halts normally.

### US3 · Schritte vergleichen / Compare steps (P2, AC3)

Für den Vergleich braucht ein Lernender einen verlässlichen früheren Zustand. Eine Momentaufnahme sichern, eine ausgelesene Stapelkopie ändern und einen Schritt ausführen. Die alte Aufnahme bleibt gleich. Der nächste Zustand entspricht einem Vergleichslauf ohne fremde Änderung.

A learner needs a reliable earlier state to compare steps. Save a snapshot, edit a returned stack copy and advance one step. The saved snapshot stays identical. The next state matches a run without the external edit.

### Grenzfälle / Edge Cases

Auch vor der ersten Platzreservierung nach einem Aufruf, bei zu wenigen Operanden und bei Zugriff über eine andere Basis gilt der Schutz. Nach der Rückkehr dürfen freigegebene Plätze wieder Daten aufnehmen. Ungültige Eingabe, Eingabeende, Adressüberlauf und Abbruch getrennt prüfen. Bestätigte Daten, Dateien und Einstellungen bleiben erhalten. Keine Teilausgabe oder privaten Inhalte in Diagnosen.

Protection applies even before the first allocation after a call, with missing operands and through a different base. Released slots may hold data again after return. Test malformed input, end of input, address overflow and cancellation separately. Preserve confirmed data, files and settings. Avoid partial output and private details in diagnostics.

## Anforderungen / Requirements

### Funktion / Functional Requirements

- **FR-001 (AC2)** Nur die Aufrufverwaltung darf Steuerplätze aktiver Rahmen ändern. Der Schutz gilt für den mit drei Steuerplätzen eingerichteten Hauptrahmen und ab `Cal` sofort für jeden Aufruf, auch vor `Int`. Entscheidend ist der tatsächliche Zielplatz. Kein Speichern (`Sto`), Ablegen von Konstanten, Laden auf den Stapel, Einlesen oder Schreiben von Rechenergebnissen darf ihn treffen. Steuerplätze sind keine Operanden.

  Only call management may change active control slots. Protect the main frame once its three control slots are reserved and every call from `Cal` onward, even before `Int`. Check the actual destination. No store (`Sto`), literal push, load onto the stack, input or arithmetic result may write there. Control slots cannot serve as operands.
- **FR-002 (AC2)** Bei einem solchen Versuch mit Stapelfehler (`StackFault`, Diagnose 99) stoppen. Vor und nach dem Zugriff bleiben Steuerdaten, Werte samt Typ, B, T und Ausgabe gleich. Kein Entfernen eines Operanden, kein Eingabeabruf für ein gesperrtes Ziel. Das Holen zählt einmal. Der gemeldete Fehlerzustand zeigt P am fehlerhaften Befehl. Weitere Schritte wiederholen nur das Ergebnis.

  Stop such an attempt with `StackFault` and diagnostic 99. Control data, typed values, B, T and output must match before and after the access. Do not pop an operand or request input for a protected destination. Count the fetch once. Report P at the faulting instruction. Further steps only repeat the result.
- **FR-003 (AC1)** Nur die ausdrücklich gewählte Testschnittstelle transportiert `3.75` unverändert als `double`. Keine Rundung, Rechnung, Umwandlung in eine Adresse oder dauerhafte Einstellung. Der nächste normale Lauf nutzt wieder Ganzzahlen.

  Only explicitly selected test I/O transports `3.75` unchanged as a `double`. No rounding, arithmetic on this value, conversion to an address or saved setting. The next ordinary run uses integers again.
- **FR-004 (AC3)** Jede Momentaufnahme bewahrt Register, nächsten Befehl, Zähler und Stapel samt Typen unabhängig von späteren Schritten, anderen Läufen und Änderungen an Kopien.

  Each snapshot preserves registers, next instruction, count and typed stack independently of later steps, other runs and edits to copies.
- **FR-005 (AC4)** Gültige Ganzzahlaufrufe einschließlich `Run`, `Initialize`, `Step`, `IPl0Io` und bisheriger Zustandsansichten bleiben kompatibel. Gesamtlauf und Einzelschritte liefern gleiche beobachtbare Ergebnisse. Ohne eingerichteten Rahmen bleiben niedrige Stapelplätze für gültigen P-Code nutzbar. Die Basis 1 allein belegt keinen Rahmen.

  Preserve valid integer calls including `Run`, `Initialize`, `Step`, `IPl0Io` and existing state views. Full runs and stepping give equivalent observable results. Without an established frame, valid P-code can still use low stack slots. Base 1 alone does not establish a frame.

### Projektregeln / Constitution Requirements

- **CR-001, 005, 014** TinyPl0 laut [Register](../../constitution.md) auf macOS mit Apple Silicon, .NET 11 und speichersicherem C# 15. Windows, WSL2/Ubuntu und Linux optional. Fehlende und fehlgeschlagene Läufe kennzeichnen.

  Follow the TinyPl0 registry on Apple Silicon macOS with .NET 11 and memory-safe C# 15. Windows, WSL2/Ubuntu and Linux are optional. Identify missing and failed runs.
- **CR-002, 003, 013 · Documentation Impact · UpdateRequired** Das VM-Team erklärt Rahmen und Fehler im [VM-Handbuch](../../docs/VM_INSTRUCTION_SET.md) und Momentaufnahmen in der API-Dokumentation für Lernende ab Jahr 1 und einbettende Entwickler. Bestehende lokale Leserpfade, Deutsch und Englisch B2 im selben Dokument, keine neue Navigation oder Home-Synchronisation. Text und Tastatur nach WCAG 2.2 AA prüfen, bei Terminaländerungen auch VoiceOver. Bei API- oder XML-Änderungen vollständiges XML, DocFX, Playwright/axe und lynx unter `docs/accessibility/` belegen.

  The VM team explains frames and faults in the VM guide and snapshots in API docs for first-year learners and host developers. Use existing local paths, German then English B2 together, unchanged navigation and no Home sync. Check text and keyboard against WCAG 2.2 AA and VoiceOver for terminal changes. For API or XML changes record complete XML, DocFX, Playwright/axe and lynx evidence under `docs/accessibility/`.
- **CR-006–011** NIST SSDF und CWE Top 25 gelten für Eingaben, Grenzen und Zustandsintegrität. Entscheidungen und Risiken zu P-Code, Host-Eingabe und Debugger unter `docs/architecture/` und `docs/security/` festhalten (ADR, Bedrohungsmodell mit STRIDE/CAPEC, Sicherheitscheckliste). OWASP Cheat Sheets und Proactive Controls für Eingaben, SAMM zur Verbesserung. Die bestehenden Sicherheitsnachweise führen regulatorische Fragen.

  Apply NIST SSDF and CWE Top 25 to inputs, bounds and state integrity. Record decisions and risks for P-code, host input and debugger under the architecture and security paths above (ADR, STRIDE/CAPEC threat model and security checklist). Use OWASP Cheat Sheets and Proactive Controls for input, SAMM for improvement. Existing security records govern regulatory scope.
- **Lieferung / Delivery** `docs/security/supply-chain-evidence.md` führt SBOM je Lieferung, SLSA für Herkunft und OpenSSF Scorecard für öffentliche Abhängigkeiten. VEX hier N/A ohne konkreten Schwachstellenbefund. OWASP ASVS, Zero Trust, C3A/C5 N/A für die lokale VM ohne Webdienst, Fernverwaltung oder Cloud. AI-SBOM N/A, KI nur als Entwicklungswerkzeug. Bei Änderung neu prüfen.

  Record a release SBOM, SLSA provenance and OpenSSF Scorecard for public dependencies in the supply-chain record. VEX is N/A here without a specific finding. OWASP ASVS, Zero Trust and C3A/C5 are N/A for a local VM without web services, remote management or cloud. AI-SBOM is N/A for development tooling only. Reassess on change.
- **CR-004, 012** Lokales 14er-Profil laut `.specify/presets/.registry`. Sicherheit, Architektur, Barrierefreiheit, Plattform und Intake-Reihenfolge gelten. Skript- und Agentenabgleich N/A ohne gemeinsame Änderungen. Statistik, Git, Freigaben und Lieferung bleiben beim Koordinator.

  Use the local 14-preset profile for security, architecture, accessibility, platform and intake order. Script and agent synchronization are N/A without shared changes. The coordinator owns statistics, Git, approvals and delivery.

### Begriffe / Key Entities

P bezeichnet den nächsten Befehl, B die Rahmenbasis und T die Stapelspitze. Im Rahmen verweist B+0 auf den umgebenden Bereich, B+1 auf den Aufrufer und B+2 auf dessen nächsten Befehl. Diese drei Steuerplätze und die Register bleiben ganzzahlig. Ein Datenwert trägt seinen Zahlentyp.

P points to the next instruction, B to the frame base and T to the stack top. In a frame B+0 links to the enclosing scope, B+1 to the caller and B+2 to its next instruction. These three control slots and the registers stay integral. A data value carries its numeric type.

## Erfolgskriterien / Success Criteria

### Messbare Ergebnisse / Measurable Outcomes

1. **SC-001** Ein exakter Typ- und Wertvergleich und zwei korrekte Rückkehrzustände. / One exact type and value match and two correct caller states.
2. **SC-002** In beiden Betriebsarten alle neun Ziele in C, A und Hauptprogramm geschützt, auch über andere Adressen und indirekte Schreibwege. Null Datenänderungen oder Ausgaben je abgewiesenem Zugriff. / In both modes all nine targets in C, A and main protected, including aliases and implicit writes. Zero data changes or outputs per rejected access.
3. **SC-003** Keine Abweichung der gesicherten Aufnahme oder des Vergleichslaufs nach dem Fremdzugriff. / Zero differences in the saved snapshot or reference run after the external edit.
4. **SC-004** 41/41 [Katalogfälle](../../tests/data/expected/catalog/cases.json) gemäß bisherigem Soll. Übersetzung und Diagnosen für alle, Ausgabe und Endzustand für ausführbare Fälle mit der bisherigen Referenz vergleichen. Unveränderter Aufrufer und rahmenloser Fall bestehen zusätzlich. / Match all 41 catalog expectations. Check compilation and diagnostics for all, output and final state against the baseline for runnable cases. The unchanged caller and unframed case must also pass.

## Voraussetzungen und Grenzen / Assumptions

Extended ist Standard. Classic weist `?` und `!` ab. Infix, Int32, `[` und `]` für ≤ und ≥, Opcodes 0–7, Lesealias `Inc` für `Int` und alte Dateien bleiben erhalten. Unbekannte Optionen aktivieren nichts. Ausgeschlossen sind neue Dateiformate, Gleitkommarechnung, neue Literale, Optimierung und CLR-Ausführung.

Extended is the default. Classic rejects `?` and `!`. Preserve infix, Int32, `[` and `]` for ≤ and ≥, opcodes 0–7, the `Inc` read alias for `Int` and legacy files. Unknown options enable nothing. New formats, floating-point arithmetic, new literals, optimization and CLR execution are excluded.

## Lokale Abnahme und Phasennachweis / Local acceptance and phase evidence

**Specify · `564894b5ad994fdbca900b5d5236d51a051f89cd`** · Alle drei SHA-256-Werte aus dem Laufstatus stimmen. [Manifest](../../requirements/intakes/series/tinypl0-delivery/manifest.json) bestätigt TP1-01 Completed und TP1-02 Eligible. [Prüfung](../../requirements/intakes/series/tinypl0-delivery/intake-review-result.json) Ready, keine Befunde. SC-001 bis SC-004 decken alle vier Abnahmepunkte ab. Szenarien, Grenzen und Textalternativen geprüft.

All three run-state SHA-256 values match. The manifest confirms TP1-01 Completed and TP1-02 Eligible. Intake review is Ready with no findings. SC-001 through SC-004 cover all four acceptance points. Scenarios, limits and text alternatives reviewed.

**Quellprüfung / Source review** · `src/Pl0.Core/Pl0Compiler.cs:16` → `CompilerOptions.cs:46,51`, `src/Pl0.Cli/Program.cs:144` und `src/Pl0.Ide/IdeCompilerOptionsRules.cs:22` bestätigen Extended. 41 eindeutige Fälle gezählt, 21 mit Ausführung und 20 mit erwarteten Übersetzungsfehlern. `VmExecutionBoundaryTests.cs` belegt den rahmenlosen Vergleichsfall. Bisherige Tests mit absichtlicher Rahmenbeschädigung erwarten teils spätere Fehler. Für diese ungültigen Zugriffe gilt FR-002 bereits beim ersten Schreibversuch.

The cited sources confirm Extended. Counted 41 distinct cases, 21 runnable and 20 expected compile failures. The boundary tests provide the unframed reference case. Some tests that deliberately corrupt frames expect later faults. For these invalid accesses FR-002 applies at the first attempted write.

**Nachweisgrenze / Evidence limit** · Nur Textprüfung. Produkt-TDD und Plattformläufe hier N/A bis zur Logikänderung. Dann mit synthetischen Daten xUnit rot, grün und Regression belegen. Revision, Befehl, Plattform, Exitcode, Eingabe, Soll, Ist, Prüfsummen, Schreibfreiheit und Grenzen dokumentieren. Abweichungen offenhalten.

Text review only. Product TDD and platform runs are N/A until logic changes. Then show failing, passing and regression xUnit tests with synthetic data. Record revision, command, platform, exit code, input, expected and actual results, hashes, absence of unintended writes and limits. Keep discrepancies open.
