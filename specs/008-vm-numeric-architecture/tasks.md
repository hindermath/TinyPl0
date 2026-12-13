# TP1-02 · Steuerplätze der VM schützen / Protect VM control slots

[Lastenheft / Intake](../../requirements/intakes/archive/Lastenheft_VM_Numeric_Architecture.008-vm-numeric-architecture.md) · [Spezifikation / Spec](spec.md) · [Plan](plan.md) · [Planprüfung / Review](plan-review.md) · [Prüfpunkte / Checks](checklists/requirements.md)

Nach bestandener Analyse T001 bis T006 nacheinander bearbeiten. Je Logikänderung zuerst einen xUnit-Test (`[Fact]`) schreiben. In `evidence.md` erwartetes Rot, Grün mit unverändertem Test nach kleinster Korrektur und Regression gemäß Plan belegen.

After analysis passes, work in order. Test first (TDD). Log the intended failure, the unchanged test passing after the smallest fix and regression results as specified in the plan.

## Ein VM-Feature in sechs Aufgaben / One VM feature in six tasks

Tests in `tests/Pl0.Tests/` · VM in `src/Pl0.Vm/` · [Übung / Exercise](quickstart.md) · [Zugriffsregeln / Access rules](contracts/numeric.md)

- [X] T001 [US2] Referenz vor jeder VM-Änderung sichern / Freeze the baseline before VM edits · FR-005 · AC4 · SC-004 · CHK010–012

  In `VmCompatibilityTests.cs` den unveränderten Ganzzahlaufrufer mit `Run` und `Initialize`/`Step` prüfen. Für 41 Katalogfälle Optionen, Eingabe, Übersetzung und Diagnosen sichern. Bei 20 Übersetzungsfehlern keine Ausführung. Für 21 Läufe P-Code, Ausgabe, Abschlussgrund, Zähler, Register und ganzen Stapel sichern. Ohne `Int` bleiben drei niedrige Plätze nutzbar. Separat 7 + 2 → einmal 9 und `Halted`.

  Check the unchanged caller in both modes. Freeze options and diagnostics for all cases, full results for 21 runs and 20 expected compile errors. Verify low slots and unframed addition.

- [X] T002 [US1] Ersten verbotenen Zugriff nachweisen / Demonstrate the first forbidden access · FR-001, FR-002 · AC2 · SC-002 · CHK001–006

  In `VmFrameAccessTests.cs` zuerst `FirstProtectedStore` mit Protokoll in beiden Modi rot zeigen. Bei `Int 0 3, Lit 0 7, Sto 0 2` genau eine Diagnose 99 (`StackFault`), P=2, Zähler=3. Nur das Holen zählt. Rahmenbasis B, Spitze T, alle Plätze samt Typ, Eingabeabrufe und Ausgabe bleiben gleich. Kein Entfernen oder Protokoll. Weitere Schritte wiederholen das Ergebnis.

  Show the failing store test with tracing in both modes. Count one fetch at the fault. Preserve frame base, stack top, typed slots, input calls and output. No pop or trace. Repeat steps return the same fault.

- [X] T003 [US1] Alle Datenwege absichern / Guard every data path · FR-001, FR-002, FR-005 · AC2, AC4 · SC-002, SC-004 · CHK001–006, CHK013

  T002 in `VmExecutionSession.cs` auf Grün bringen. Jeden weiteren Fall zuerst testen. Nur die Aufrufverwaltung ändert die drei Steuerplätze je Rahmen. Schutz im Hauptprogramm erst bei Reservierung durch `Int`, nie allein bei B=1. `Cal` schützt sofort oberhalb T, Rückkehr gibt nur den eigenen Rahmen frei. Programm vorab prüfen. Im gemeinsamen Decoder vor jeder Wirkung tatsächliche Quellen und Ziele in 64 Bit gegen Grenzen und alle aktiven Rahmen prüfen.

  Jedes der neun Ziele und die Umwege 1+3 und 1+6 einzeln in beiden Modi prüfen. Regeln für `Sto`, `Lit`, beide Seiten von `Lod`, Eingabe, Rechenergebnisse, `Jpc` und Ausgabe testen. Fehlende Operanden nie vom Aufrufer nehmen. Adressüberlauf, `Lit` vor `Int` nach `Cal 0 2` (P=2, Zähler=2) und Wiederverwendung testen. Alte Fehlertests gemäß [Recherche](research.md) anpassen.

  Turn T002 green. Only call management may change headers. Protect main on actual reservation, calls immediately, and release only the returning frame. Check every resolved source and target across live frames in 64 bits before effects. Test all nine slots, aliases, implicit writes, missing operands, overflow, early access and reuse in both modes.

- [X] T004 [US1] Typisiert übertragen / Transport typed data · FR-003 · AC1 · SC-001 · CHK007–008, CHK011, CHK013

  Zuerst in `VmNumericTransportTests.cs` beide Modi prüfen. Dann für eine Testsitzung einen internen Adapter und typisierte Daten ergänzen. In C `double 3.75` über `Opr 14 → Sto → Lod → Opr 15` durch Platz 10 einmal unverändert ausgeben. Ganzzahlige Rückwege (P,B,T) zuerst (5,4,6), dann (2,1,3). Danach wieder `Int32` und `IPl0Io`. Nur Transport, keine Rechnung, Umwandlung, neue Syntax, Dateiformate oder öffentliche Optionen.

  Format 97, Eingabeende 98, Abbruch 210 vor dem Holen und Hostfehler 211 getrennt testen. In `VirtualMachineResourceBoundaryTests.cs` den Protokollfehler mit `Int 0 4, Lit 0 7, Sto 0 3` auslösen. Erst nach erfolgreicher Ein-/Ausgabe ändern. Bestätigte Werte, Dateien und Einstellungen erhalten. Keine Teilausgabe oder privaten Fehlertexte.

  Test both modes first. Use the internal adapter for one session. Verify one exact double through slot 10, both integer returns above and normal integer I/O next. Reject non-transport uses before effects. Separate malformed input, EOF, cancellation before fetch and a host trace fault on valid slot 4. Preserve confirmed state, files and settings. Avoid partial test output and private diagnostics.

- [X] T005 [US3] Zustandskopien isolieren / Isolate snapshots · FR-004 · AC3 · SC-003 · CHK009

  In `VmNumericTransportTests.cs` vor Befehl 10 zurückgegebene Arrays ändern, weitergehen und neu starten. Dann `VmState.cs`, `VmStepResult.cs` und `VmExecutionResult.cs` gemäß [Modell](data-model.md) absichern. Register, Befehl, Zähler, Rollen, Typen und Werte der Aufnahme bleiben gleich. Folgeschritt wie im unberührten Lauf. `StackSnapshot` bis T, `State.Stack` vollständig. Keine Vollkopie je Befehl im Gesamtlauf.

  First edit returned arrays before instruction 10, step and restart. Preserve all saved fields and compare the next step with an untouched run. Return fresh arrays of the stated lengths. Avoid full copies per instruction in batch mode.

- [X] T006 [US1–US3] Regression und Dokumentation belegen / Document regression and guidance · AC1–AC4 · CHK014

  Beide Modi mit T001 vergleichen. `docs/TRACEABILITY_MATRIX.md`, `docs/VM_INSTRUCTION_SET.md` und öffentliches XML zweisprachig ergänzen. CS1591 nicht pauschal unterdrücken. Warum-Kommentare prüfen. `VmState` in beide Prüfpfade von `tests/a11y/docfx-a11y.spec.mjs` aufnehmen. DocFX, Playwright/axe, lynx und Tastatur nach WCAG 2.2 AA in `docs/accessibility/008-vm-numeric.md` belegen.

  Compare both modes against T001. Update traceability, the guide and public XML in German then English B2. Review comments and CS1591. Include VmState in browser and text checks. Record accessibility results.

## Ausführbare Abnahme / Executable acceptance

Auf macOS arm64 (.NET 11, C# 15) die [Befehle](quickstart.md#befehlsnachweise--command-evidence) einzeln ausführen. Unmittelbar vor jedem Build/Test den Buildzähler einmal erhöhen, drei Versionsfelder in `src/Pl0.Ide/Pl0.Ide.csproj` gemäß Plan abgleichen und `docs/ide-worklog.md` pflegen. Bei leeren Filtern oder fremden Fehlern stoppen.

Run the linked commands separately. Before every build or test increment Build once, align all three version fields and log the change. Stop on empty filters or unrelated failures.

```powershell
dotnet test TinyPl0.sln -c Release --filter FullyQualifiedName~FirstProtectedStore
```

T001 COMPAT (`CatalogCasesTests` und `VmCompatibilityTests` getrennt belegen), T002–T003 TDD und CONTROL, T004–T005 TRANSPORT. T006 REGRESSION mit Release-Build, Architekturtests und XPlat Code Coverage (mindestens 70 % Zeilen, Ziel 80 %), DOCFX und A11Y. Liefergrenzen aus R2 prüfen (80 % je Projekt, 85 % Zweige der Schutzlogik).

Use the linked filters in task order. Verify both compatibility suites separately. Run the full solution and check both coverage thresholds. Record skipped and failed platforms.

T006 umfasst `docs/architecture/adr/0004-vm-numeric.md` (Ablauf, Speicher, Risiken) und `docs/security/adr/0003-frame-integrity.md`. Unter `docs/security/` STRIDE/CAPEC, arc42, Qualitätsszenarien und Checkliste mit AC2 abgleichen. NIST SSDF und CWE Top 25 gelten für Eingaben, Adressen und Kopien. Speichersicheres C# erfüllt Prinzip XI. Ausnahmen mit Wiedervorlage gemäß Plan.

Review flow, memory cost, risks and frame integrity. Check threats and scenarios against AC2. Apply the named standards to input, addresses and copies. Reassess exclusions as the plan requires.

Nur der Koordinator übernimmt die [zehn Prüfungen](gate-requirements.json), Git, Freigaben, Statistik und MergeAndSync gemäß Plan und R1–R3. Für SECURITY, SUPPLY und PR Zweck, Projekte, API- und Konfigurationsfolgen sowie Tests übergeben. Paketstand (`dotnet list package --outdated`), Sperrdateien und Projektversion prüfen. Fehlende oder veraltete Belege sperren die Lieferung.

Only the coordinator handles gates and delivery. Hand over purpose, projects, API and configuration impact and tests. Review packages, locks and version. Missing or stale evidence blocks delivery.

## Phasennachweis / Phase evidence

`tasks` · 1/1 · `564894b5ad994fdbca900b5d5236d51a051f89cd` · `ea649e79-c293-49e8-9c5a-f3c072dc93b4`

Laufstatus Tasks/Active geprüft. 8/8 Eingaben und 5/5 frühere Ergebnisse samt Nutzdateien bestätigt. Sechs offene Aufgaben decken fünf Anforderungen, vier Abnahmepunkte und 14 Prüfpunkte ab. Nur Aufgabenplanung. Produkt-TDD, Build und DocFX hier N/A bis zur Logik- oder XML-Änderung.

Validated Tasks/Active, eight inputs and five prior results with payloads. Six open tasks cover five requirements, four acceptance points and 14 checks. Planning only. Product tests, build and DocFX resume with code or XML changes.
