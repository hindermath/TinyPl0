# TinyPl0 Traceability-Matrix

Diese Matrix bildet die Coverage-Gate-Anforderung aus dem Pflichtenheft ab:
- jede Sprachregel aus Abschnitt 4.1.1
- jede VM-Regel aus Abschnitt 4.3

muss mindestens einem Pflichttestfall zugeordnet sein.

## Quelle der Zuordnung
- Maschinenlesbare Matrix:
  - `../tests/data/expected/traceability/matrix.json`
- Referenzkatalog der Pflichttestfaelle:
  - `../tests/data/expected/catalog/cases.json`

## Automatischer Gate-Test
- [`TraceabilityMatrixTests.cs`](https://github.com/hindermath/TinyPl0/blob/main/tests/Pl0.Tests/TraceabilityMatrixTests.cs)

Der Test validiert:
1. Vollstaendigkeit aller geforderten Sprachregeln.
2. Vollstaendigkeit aller geforderten VM-Regeln.
3. Jede Regel verweist auf mindestens einen katalogisierten Pflichttestfall.

## Compiler-Ressourcenhärtung / Compiler Resource Hardening

| Vertrag / Contract | Positiv und Grenze / Positive and boundary | Missbrauch / Abuse proof |
|---|---|---|
| Strukturierte Anweisungen und Klammerausdrücke teilen ein festes Rekursionsbudget von 10; E36 stoppt fail-closed | `ParserNestingBoundaryTests.Enforces_*`, `Shares_Nesting_Budget_*` | direkter `Pl0Parser`, 10.000 Klammern, fehlende Schlussklammern, genau eine Diagnose |
| Historisches `MaxLevel = 3`, konfigurierbar bis zur harten Obergrenze 10; E32 stoppt weiteren Blockabstieg | Ebenen 3/4 und 10/11 in `Enforces_Configured_And_Absolute_Lexical_Level_Boundaries` | `MaxLevel = int.MaxValue` umgeht die Obergrenze nicht |

Deutsch: Das Budget zählt gleichzeitig aktive rekursive Grammatikkonstrukte,
nicht iterative Operator- oder Anweisungsfolgen. Die EBNF bleibt rekursiv; die
Grenze ist ein dokumentierter Implementierungs- und Verfügbarkeitsvertrag.

*English: The budget counts simultaneously active recursive grammar constructs,
not iterative operator or statement sequences. The EBNF remains recursive; the
limit is a documented implementation and availability contract.*

## TP1-02 · VM-Zugriffe / VM access

[Nachweise / Evidence](../specs/008-vm-numeric-architecture/evidence.md) · [Anleitung / Guide](VM_INSTRUCTION_SET.md)

| Abnahme / Acceptance | Beobachtung / Observation | xUnit |
|---|---|---|
| AC1 · FR-003 | 3,75 einmal über Platz 10, zwei Rückwege / 3.75 once via slot 10 and two returns | VmNumericTransportTests.TransportThroughCAndRestoreBothCallers |
| AC2 · FR-001/002 | Neun Plätze, gleiche Ziele über andere Basen, keine Nebenwirkung / Nine slots, aliases and no side effects | VmFrameAccessTests.FirstProtectedStore, VmFrameAccessTests, VmExecutionBoundaryTests |
| AC3 · FR-004 | Kopien vor Ausgabe und nach Neustart / Copies before output and after restart | VmNumericTransportTests.SnapshotBeforeOutputSurvivesEditsStepAndRestart |
| AC4 · FR-005 | 41 Übersetzungen, 21 Endzustände, freie niedrige Plätze / 41 compilations, 21 final states and free low slots | CatalogCasesTests, VmCompatibilityTests |

## Secure-VM-Härtung / Secure VM Hardening

| Vertrag / Contract | Batch-Beweis / Batch proof | Step-Beweis / Step proof | Ergänzende Evidence / Supporting evidence |
|---|---|---|---|
| Genau `N`, Stopp vor `N+1` | `VirtualMachineTests.Instruction_Budget_*` | `SteppableVirtualMachineTests.Instruction_Budget_*` | `VM-TDD-GATE-001`, identische Rot-/Grün-Testquellhashes |
| Stack `3..1_000_000`, Budget `>0`, Prüfung vor Allokation | `VirtualMachineTests.Invalid_Options_*` | `SteppableVirtualMachineTests.Invalid_Options_*` | `VM-CONFIGURATION-GATE-001`, Diagnosen 207/208 |
| Vier-Parameter-Quellkompatibilität und DE/EN | `L10nTests.VirtualMachineOptions_Four_Parameter_*` | gleicher öffentlicher Optionsvertrag / same public options contract | `L10nTests.Vm_Instruction_Budget_*` |
| `Int32.MinValue / -1` bleibt innerhalb der VM-Grenze | `VirtualMachineTests.*Signed_Division_Overflow_*` | `SteppableVirtualMachineTests.Step_On_Signed_Division_Overflow_*` | Direkt-, Compiler-/I/O-, Paritäts-, Serializer-, Lokalisierungs- und Positivkontrolltests; Diagnose 212 |
| Beschädigter Nicht-Root-Rücksprungrahmen bleibt innerhalb der VM-Grenze | `VmExecutionBoundaryTests.Corrupted_Return_Frames_*` | `SteppableVirtualMachineTests.Step_Before_Call_Allocation_*` | STO- und Push-Korruption, Parität, mnemonic/numerischer Serializer, DE/EN/Fallback, Root- und Rücksprungkontrollen; Diagnose 99 |

Deutsch: Die Härtung ändert keine Opcode-, OPR- oder PL/0-Semantik und keine
Golden-Datei. Die sechs betroffenen Testdateien bilden Budget, Optionsgrenzen,
Batch-/Step-Parität, kontrollierte Ganzzahldivision und Rücksprungrahmen,
Diagnosen sowie den bisherigen Vier-Parameter-Aufruf ab. Die vollständige
Katalog-, Golden- und Traceability-Suite bleibt dem späteren exakten
Kandidaten-HEAD vorbehalten.

English: The hardening changes no opcode, OPR, PL/0, or golden semantics. The
six affected test files cover the budget, option limits, batch/step parity,
controlled integer division and return-frame validation, diagnostics, and the
existing four-parameter call. The complete catalogue,
golden, and traceability suite remains reserved for the later exact candidate
HEAD.

## Feature 006: Einbettbare VM und NuGet / Embeddable VM and NuGet

| Anforderungen / Requirements | Test oder Evidence / Test or evidence |
|---|---|
| FR-001–FR-006: gemeinsamer Kernel, Grenzen, Cancellation, Results | VirtualMachineParityTests, VmExecutionSession, ADR 0002 |
| FR-007–FR-009: I/O-Grenze, sichere Diagnosen, Parität | VirtualMachineParityTests.Run_And_Step_Have_Parity_For_Input_And_Host_Io_Faults |
| FR-010–FR-013: Paketidentität, Inhalt, exakte Abhängigkeit, Consumer | Test-NuGetPackages.ps1, package-validation.json, PackageWorkflowContractTests |
| FR-014–FR-020: Unveränderlichkeit, OIDC, drei OS, Teilrelease | release-please.yml, ci.yml, S-ADR 0002 |
| FR-021–FR-023: öffentlicher Consumer, Supply Chain, Traceability | New-NuGetReleaseEvidence.ps1, SPDX/OpenVEX/Provenienz, diese Matrix |
| FR-024–FR-026: Handoff und Closeout-Grenze | T041–T050 bleiben außerhalb dieser lokalen Phase; TinyCalc-Handoff ist vorbereitet |
| CR-001–CR-003: Architektur und sichere Grenzen | ARCHITECTURE.md, threat-model.md, arc42-security.md |
| CR-004–CR-006: DE/EN B2, XML, WCAG | HOSTING_VM.md, Paket-READMEs, DocFX/axe/lynx-Gate |
| CR-007–CR-013: Pakete, Evidence, Standards, Statistik | csproj-Metadaten, Release-Evidence, Security-Dokumente, project-statistics.md |
| SC-001–SC-004 | Paritäts-, Cancellation-, Budget- und Idempotenztests |
| SC-005–SC-008 | CI-Matrix, Consumer, Paar-Hashes, sichere Fehler |
| SC-009–SC-012 | DocFX-A11Y, Doku/Statistik, fail-closed Release und Handoff |

Deutsch: Lokale Evidence behauptet keine Remote-CI, unabhängige Freigabe oder
öffentliche Veröffentlichung. Diese Zustände werden erst durch T041–T050
kausal belegt. / English: Local evidence does not claim remote CI, independent
approval, or public publication. Tasks T041–T050 establish those later states.

## TP1-03 · P-Code-Dateien / P-code files

[Spezifikation / Specification](../specs/009-pcode-format-extensions/spec.md) ·
[Übungen / Exercises](VM_INSTRUCTION_SET.md) ·
[Ergebnisse / Results](../specs/009-pcode-format-extensions/evidence.md)

| Anforderung / Requirement | Nachweis / Evidence |
|---|---|
| FR-001, FR-002 · AC 1 · SC-001 | `PCodeCompatibilityTests`, `VmCompatibilityTests`, `CatalogCasesTests` · vier Textwege nach V1, 41 Fälle / four text paths after V1, 41 cases |
| FR-002, FR-003 · AC 2 · SC-002 | `PCodeFormatTests.FirstFormatRoundTrip` · 68 Bytes, alle Bits und Ziele / 68 bytes, every bit and target |
| FR-004, FR-005 · AC 3 · SC-003 | `PCodeValidationTests`, `PCodeFormatTests` · Grenzen, fünf Fundstellen, Abbruch, Dateierhalt / limits, five locations, cancellation, file preservation |
| T006 | [Barrierefreiheit / Accessibility](accessibility/009-pcode.md) · [Dateigrenze / File boundary](security/adr/0004-pcode-format.md) |
