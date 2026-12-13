# TinyPl0 · Lernweg und Lieferungen / Learning path and deliveries

Planungsstand 13.12.2026. Ein Lastenheft beschreibt ein überprüfbares Ziel. Der [Arbeitsplan](../Lastenheft_Abarbeitungsreihenfolge.md) zeigt den Status aus dem [Manifest](intakes/series/tinypl0-delivery/manifest.json). Nur „Eligible“ bezeichnet den nächsten Kandidaten. „Blocked“ wartet auf Voraussetzungen. Ein eigener Auftrag startet später genau ein Feature. Kein Paket und kein Produktmerkmal wird hier als geliefert gewertet.

*Planning baseline 2026-12-13. Each intake defines one testable goal. The order view reflects the manifest. Eligible marks the next candidate, Blocked waits for prerequisites. A separate request starts one feature. This plan claims no product or package delivery.*

**Mac-first · 2026-12-13** — Verbindlich ist macOS auf Apple Silicon mit .NET 11 und C# 15. Rider ist primär, VS Code optional. Windows, WSL2/Ubuntu und Linux sind optionale Kompatibilitätsprüfungen. Fehlende oder fehlgeschlagene Läufe dokumentieren. Sicherheits-, Integritäts- und Lieferkettenprüfungen bleiben unabhängig vom Runner Pflicht.

*Require macOS on Apple Silicon with .NET 11 and C# 15. Prefer Rider. VS Code is optional. Windows, WSL2/Ubuntu and Linux compatibility checks are optional. Report missing or failed runs. Security, integrity and supply-chain checks remain mandatory on any runner.*

## Von der Idee zur Prüfung / From idea to check

| Nr. | Phase | Lastenheft / Intake | Lernziel / Learning goal |
|---:|---|---|---|
| 1 | TP1 | [Constitution_Extensions](intakes/archive/Lastenheft_Constitution_Extensions.007-constitution-extensions.md) | Historischen Kern von Erweiterungen abgrenzen / Separate the historical core from extensions |
| 2 | TP1 | [VM_Numeric_Architecture](intakes/archive/Lastenheft_VM_Numeric_Architecture.008-vm-numeric-architecture.md) | Adressen von Rechenwerten trennen / Separate addresses and operands |
| 3 | TP1 | [PCode_Format_Extensions](intakes/archive/Lastenheft_PCode_Format_Extensions.009-pcode-format-extensions.md) | P-Code eindeutig laden / Load unambiguous P-code |
| 4 | TP1 | [VM_Float64](intakes/active/Lastenheft_VM_Float64.md) | Gebrochene Werte ausführen / Execute fractional arithmetic |
| 5 | TP1 | [Compiler_Float64](intakes/active/Lastenheft_Compiler_Float64.md) | Dezimalliterale erkennen / Recognise decimal literals |
| 6 | TP1 | [RPN_Basic](intakes/active/Lastenheft_RPN_Basic.md) | Ausdrücke ohne Klammern übersetzen / Compile expressions without parentheses |
| 7 | TP1 | [NuGet_Numeric_Integration](intakes/active/Lastenheft_NuGet_Numeric_Integration.md) | M1 für TinyCalc liefern / Deliver M1 to TinyCalc |
| 8 | TP2 | [RPN_Architecture](intakes/active/Lastenheft_RPN_Architecture.md) | Tasten und Programme gemeinsam abbilden / Represent keys and programs consistently |
| 9 | TP2 | [RPN_HP_Stack](intakes/active/Lastenheft_RPN_HP_Stack.md) | Den vierstufigen Stapel nachvollziehen / Trace the four-level stack |
| 10 | TP2 | [RPN_Registers](intakes/active/Lastenheft_RPN_Registers.md) | Werte speichern und zurückrufen / Store and recall values |
| 11 | TP2 | [RPN_NuGet](intakes/active/Lastenheft_RPN_NuGet.md) | Den Rechnerkern separat ausliefern / Ship a standalone calculator core |
| 12 | TP2 | [RPN_Scientific](intakes/active/Lastenheft_RPN_Scientific.md) | Wissenschaftliche Funktionen prüfen / Verify scientific functions |
| 13 | TP2 | [RPN_Historical_Arithmetic](intakes/active/Lastenheft_RPN_Historical_Arithmetic.md) | Historisch dezimal rechnen / Compute with historical decimal precision |
| 14 | TP2 | [RPN_Model_Profiles](intakes/active/Lastenheft_RPN_Model_Profiles.md) | Vier HP-Modelle unterscheiden / Distinguish four HP models |
| 15 | TP2 | [RPN_Hardware_And_Emulator_Reference_Tests](intakes/active/Lastenheft_RPN_Hardware_And_Emulator_Reference_Tests.md) | M2 mit Referenzwerten belegen / Support M2 with reference values |
| 16 | TP3 | [Quellcode_Doku](intakes/active/Lastenheft_Quellcode_Doku.md) | Rechenwege im Quellcode erklären / Explain calculations in code |
| 17 | TP3 | [Dokumentation_EN](intakes/active/Lastenheft_Dokumentation_EN.md) | Zwischen Sprachfassungen wechseln / Switch languages |
| 18 | TP3 | [IDE-L10N](intakes/active/Lastenheft_IDE-L10N.md) | Die IDE lokalisieren / Localise the IDE |
| 19 | TP3 | [A11Y_IDE](intakes/active/Lastenheft_A11Y_IDE.md) | Die IDE ohne Maus bedienen / Use the IDE without a mouse |
| 20 | TP3 | [Options_Als_Parameter](intakes/active/Lastenheft_Options_Als_Parameter.md) | Compileroptionen abstimmen / Align compiler options |
| 21 | TP3 | [VM_CLI](intakes/active/Lastenheft_VM_CLI.md) | Programme separat ausführen / Run compiled programs separately |
| 22 | TP3 | [IDE-Erweiterung-Pl0Ide_PAsm_PCod](intakes/active/Lastenheft_IDE-Erweiterung-Pl0Ide_PAsm_PCod.md) | P-Assembler und P-Code untersuchen / Inspect assembler and P-code |
| 23 | TP4 | [RPN_Language_And_FileFormat](intakes/active/Lastenheft_RPN_Language_And_FileFormat.md) | Programme lesbar austauschen / Exchange readable programs |
| 24 | TP4 | [RPN_Calculator_CLI](intakes/active/Lastenheft_RPN_Calculator_CLI.md) | Interaktiv rechnen / Calculate interactively |
| 25 | TP4 | [RPN_Calculator_IDE](intakes/active/Lastenheft_RPN_Calculator_IDE.md) | Rechner und Editor verbinden / Connect calculator and editor |
| 26 | TP4 | [RPN_Programming](intakes/active/Lastenheft_RPN_Programming.md) | Unterprogramme schrittweise ausführen / Step through subroutines |
| 27 | TP4 | [RPN_Recording_Export](intakes/active/Lastenheft_RPN_Recording_Export.md) | Eingaben aufzeichnen und übersetzen / Record and translate input |
| 28 | TP4 | [RPN_Didactics](intakes/active/Lastenheft_RPN_Didactics.md) | Tasten und P-Code vergleichen / Compare keys and P-code |
| 29 | TP5 | [PL0_Optimierung](intakes/active/Lastenheft_PL0_Optimierung.md) | Optionale Optimierung untersuchen / Evaluate optional optimization |
| 30 | TP5 | [CLR_Assembly](intakes/active/Lastenheft_CLR_Assembly.md) | Ein optionales .NET-Ziel untersuchen / Study an optional .NET target |
| 31 | TP5 | [RL-SE-Checklist-Selbstpruefung](intakes/active/Lastenheft_RL-SE-Checklist-Selbstpruefung.md) | Sicherheitsanforderungen zuordnen / Map security requirements |
| 32 | TP5 | [GSDB-Spec-Kit-Intensivpruefung](intakes/active/Lastenheft_GSDB-Spec-Kit-Intensivpruefung.md) | Sicherheitsbasis überprüfen / Check the development baseline |

## Übergaben / Handoffs

```mermaid
flowchart TD
  TP1 --> M1 --> TC2
  TC1 --> TC2 --> TC3 --> TC4
  TP1 --> TP2 --> M2 --> TC4
  TP2 --> TP3 --> TP4 --> M3 --> TC5
  TC4 --> TC5 --> TC6
  TP4 --> TP5
```

TinyPl0 durchläuft TP1 bis TP5, TinyCalc TC1 bis TC6 in Reihenfolge. TC1 ist unabhängig. TC2, TC4 und TC5 warten zusätzlich auf M1, M2 und M3. Diese externen Voraussetzungen gelten auch nach Abschluss lokaler Vorgänger.

*TinyPl0 follows TP1 to TP5 and TinyCalc follows TC1 to TC6 in order. TC1 is independent. TC2, TC4 and TC5 also wait for M1, M2 and M3, even after local predecessors complete.*

| Lieferung / Delivery | TinyPl0 | TinyCalc |
|---|---|---|
| M1 | TP1 · TinyPl0.Core + TinyPl0.Vm · Int32, Float64, Infix, RPN | TC2 · A0–A7 |
| M2 | TP2 · TinyPl0.Rpn · Profile, Register, Mathematik / profiles, registers, maths | TC4 · B1–B3 |
| M3 | TP4 · TinyPl0.Rpn · Programme, Debugger, Export / programs, debugger, export | TC5 · B4–B8 |

Jede Lieferung bleibt offen, bis ein unabhängiges .NET-11-Projekt die stabilen, exakt gebundenen Pakete von NuGet.org per Lockdatei wiederherstellt. Release-Tag, Commit, Paket- und Lockdateihash, öffentliche XML-Hilfe, Herkunft, Komponentenliste (SBOM), Vertrags- und Regressionstests und native macOS-Abnahme gemeinsam belegen. Core und Vm versionsgleich halten. Keine lokalen Projektverweise zwischen Repositories. Bei Abweichung die Übernahme stoppen und neu prüfen. Eine frühe RPN-Paketversion erfüllt M2 erst nach der Profilprüfung.

*Each delivery stays open until an independent .NET 11 consumer restores exact stable NuGet.org packages using a lockfile. Record release tag, revision, package and lock hashes, public XML help, provenance, software bill of materials, contract tests, regression and native macOS acceptance together. Pin Core and Vm to matching versions. No cross-repository project references. Stop and recheck drift. An early RPN package requires profile verification before M2.*

## Architektur und Begriffe / Architecture and vocabulary

```mermaid
flowchart LR
  Source["PL/0 · Infix / RPN"] --> Core["TinyPl0.Core"] --> Code["P-Code"] --> VM["TinyPl0.Vm"]
  Keys["Tasten / Keys · .rpn"] --> IR["TinyPl0.Rpn · IR"]
  IR --> Stack["X Y Z T"]
  IR --> Bridge["Export"] --> Code
  VM --> PA["PL0 adapter"] --> Sheet["TinyCalc"]
  IR --> RA["RPN adapter"] --> Sheet
  IR --> Calculator["Rechner / Calculator"]
```

Infix setzt das Rechenzeichen zwischen Werte. Die umgekehrte polnische Notation (RPN) schreibt 3 4 +. Core übersetzt beide PL/0-Formen in P-Code, die Befehle der virtuellen Maschine (VM). Tasten und .rpn verwenden eine eigene Zwischensprache (IR) und vier Register. Nur der Export verbindet die Modelle, sofern Ergebnis und beobachtbarer Zustand erhalten bleiben. Die VM hängt von Core ab. Der Rechnerkern bleibt unabhängig. Kommandozeile (CLI) und Entwicklungsumgebung (IDE) nutzen alle drei Bibliotheken.

*Infix places an operator between values. Reverse Polish notation (RPN) writes 3 4 +. Core compiles both PL/0 forms to P-code, the instructions of the virtual machine (VM). Keys and .rpn use a separate intermediate representation (IR) and four registers. Only export bridges the models where result and observable state are preserved. The VM depends on Core. The calculator stays independent. The command line (CLI) and development environment (IDE) use all three libraries.*

In TinyCalc sucht der Katalog den Namen der Zellfunktion. Die gemeinsame Schnittstelle trennt die Formel von der Laufzeit (Abhängigkeitsumkehr). Der Namensraum wählt das Verfahren (Strategie). Ein Adapter übersetzt Argumente und Fehler. PL0 verwendet kontrollierte Ein- und Ausgabe, RPN verwendet zunächst Float64 und liefert X. Jede Berechnung erhält frischen Speicher. Der interaktive Rechner greift direkt auf TinyPl0.Rpn zu. Im gemeinsamen Manager wechseln Editor und Debugger mit der Sprache.

*TinyCalc looks up a cell function by name. A shared interface separates formulas from runtimes (dependency inversion). The namespace selects the evaluation strategy. An adapter translates arguments and errors. PL0 uses controlled input and output, RPN initially uses Float64 and returns X. Each call gets fresh storage. The interactive calculator uses TinyPl0.Rpn directly. The shared manager switches editors and debuggers with the language.*

### Beispiel für spätere Läufe / Example for future runs

```text
pl0 run beispiel.pl0
pl0 run beispiel.pl0 --numeric=float64
pl0 run beispiel.pl0 --notation=rpn
pl0 run beispiel.pl0 --numeric=float64 --notation=rpn
```

Behalte Classic und Extended unabhängig von Zahlen und Schreibweise. Ohne neue Schalter bleiben Infix, Int32, P/B/T, die Vergleichszeichen [ und ], Opcodes 0–7, alte Dateien, öffentliche Aufrufe und 41 Referenzfälle erhalten. P ist die nächste Anweisung, B die Basis des Aufrufs und T die Stapelspitze. Die IDE soll .pl0, .pasm, .pcode und .rpn hervorheben, prüfen, ausführen und mit Haltepunkten und Stapel schrittweise zeigen. HP-Register und Tastenaufzeichnung gehören zu .rpn.

*Keep Classic and Extended independent of numeric model and notation. With no new flags retain infix, Int32, P/B/T, comparison symbols [ and ], opcodes 0–7, legacy files, public calls and 41 reference cases. P points to the next instruction, B to the call base and T to the stack top. The IDE should highlight, validate, run and step through .pl0, .pasm, .pcode and .rpn with breakpoints and stack. HP registers and recording belong to .rpn.*


## Separater Auftrag nötig / Separate request required

Später möglich sind Statistik und Regression, komplexe Zahlen, Matrizen, Integration, Gleichungslöser, HP-12C-Finanzmathematik, HP-16C-Bitoperationen, erweiterte Programmverwaltung, Einheiten und Programmbibliotheken. Sie sind keine Abnahmebedingung.

*Statistics and regression, complex numbers, matrices, integration, solvers, HP-12C finance, HP-16C bit operations, advanced program management, unit conversion and program libraries are deferred and do not gate acceptance.*
