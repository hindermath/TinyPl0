<!-- intake-authoring:begin -->
# TP3-21 · Programme separat ausführen / Run compiled programs separately

[Begriffe und Lieferbedingungen / Terms and delivery conditions](../../roadmap.md) · Compiler, VM und IDE / Compiler, VM and IDE

Für Auszubildende ab Jahr 1 genügt eine einfache Rechnung. Der erste Schritt ist die Prüfung der Vorgänger. Die neue Paketgrenze erweitert den bisherigen Prüfumfang.
Voraussetzung für die Umsetzung / Required before implementation: [Options_Als_Parameter](../active/Lastenheft_Options_Als_Parameter.md).

*First-year learners need only basic arithmetic. Check predecessors first. The new package boundary expands previous checks.*

## Auftrag und Grenzen / Scope and limits

**TP3-21-FR** · Lade P-Assembler und P-Code mit Formatprüfung, Stackgrenze und Schrittmodus. Zeige P, B, T und Werte als Text.

*Load assembler and P-code with format checks, stack bounds and stepping. Print P, B, T and values as text.*

Ausgenommen sind weitere Arbeiten am Thema „PL/0-Übersetzung“. / *Excluded here: PL/0 compilation.*

## Übung und Abnahme / Exercise and acceptance

**TP3-21-AC** · Ein altes Programm und eine Float64-Datei ergeben im Schritt- und Dauerlauf jeweils dasselbe Ergebnis. Falsche Versionskennung stoppt vor Schritt eins.

*For a legacy and a Float64 file, stepping matches full execution. A wrong version stops before step one.*

```mermaid
flowchart LR
  P["TP3-20"] --> S["Programme separat ausführen / Run compiled programs separately"]
  S --> T["TP3-21-AC · Vergleich / Check"]
```

Nach den oben genannten Voraussetzungen folgt „Programme separat ausführen“. Vergleiche anschließend Soll und Ist in TP3-21-AC und halte Abweichungen offen.

*Once the listed prerequisites hold, complete “Run compiled programs separately”. Compare expected and actual results in TP3-21-AC and keep differences open.*

## Nachweis / Evidence

**Mac-first · 2026-12-13** — Verbindlich ist macOS auf Apple Silicon mit .NET 11 und C# 15. Rider ist primär, VS Code optional. Windows, WSL2/Ubuntu und Linux sind optionale Kompatibilitätsprüfungen. Fehlende oder fehlgeschlagene Läufe dokumentieren. Sicherheits-, Integritäts- und Lieferkettenprüfungen bleiben unabhängig vom Runner Pflicht.

*Require macOS on Apple Silicon with .NET 11 and C# 15. Prefer Rider. VS Code is optional. Windows, WSL2/Ubuntu and Linux compatibility checks are optional. Report missing or failed runs. Security, integrity and supply-chain checks remain mandatory on any runner.*

Liefere den betroffenen Entwurf, Testfälle und eine zweisprachige Erklärung mit Revision, Eingabe, Soll, Ist und Grenze des Nachweises. Prüfe fehlerhafte Eingaben und Abbruch ohne Datenverlust. Keine privaten Daten in Beispielen oder Protokollen. Nutze den [Prüfrahmen](../../consolidation.md) einschließlich Sicherheits- und Barrierefreiheitsregeln. Das Manifest entscheidet über den Status.

*Deliver the affected design, tests and a bilingual explanation with revision, input, expected and actual results and evidence limits. Check invalid input and cancellation without data loss. Keep private data out of examples and logs. Apply the linked security and accessibility checks. The manifest determines status.*

## Fortgeltende Details / Retained details

## 1. Einleitung
- Dieses Dokument beschreibt die Funktionalitäten und Anforderungen für die VM CLI (Virtual Machine Command Line Interface) des Projekts.

## 2. CLI-Parameter
- Die VM CLI unterstützt verschiedene Parameter, um die Interaktion mit den virtuellen Maschinen zu steuern.
- es gibt die folgenden Parameter
  - Hilfe mit `--help` und `-h`
  - P-Assembler-Datei mit `-a` oder `--pasm`
  - P-Code-Datei mit `-c` oder `--pcode`
  -
## 2.2 Optionale Parameter
- Die  VM CLI unterstützt die folgenden optionalen Parameter
  - Debug-Modus mit `-s` oder `--step`
  - Verbose-Ausgabe mit `-v` oder `--verbose`
  - Stack-Size mit `-t` oder `--stack`
  - Sprache mit `-l` oder `--language`

## 3. Funktionalitäten
- Die VM CLI unterstützt verschiedene Funktionalitäten, um virtuelle Maschinen zu steuern.
  - Ausführen von P-Assembler-Dateien
  - Ausführen von P-Code-Dateien
  - Debugging mit Schritt-für-Schritt-Ausführung
  - Verbose-Ausgabe für Debugging
  - Stack-Size-Einstellung für virtuelle Maschinen
  - Spracheinstellung für virtuelle Maschinen
  - Hilfe mit `-h` oder `--help`

## 4. Projektstruktur
- Ein eigenständiges Projekt unter src/ mit dem Projekt-Namen Pl0.Vm.Cli
- Abhängigkeiten von Pl0.Vm und dessen Abhängigkeiten

---

*Create Pl0.Vm.Cli using Pl0.Vm. Accept --pasm/-a or --pcode/-c, --help/-h, --step/-s, --verbose/-v, --stack/-t and --language/-l.*

<!-- intake-authoring:prompts -->
## Getrennte Folgeaufträge / Separate follow-up requests

Spec Kit führt von der Anforderung zur Spezifikation. Wähle erst nach Prüfung der Reihenfolge und eigenem Auftrag eine Alternative. Specify beschreibt das Feature. Autonomous bearbeitet genau dieses Feature lokal.

*Spec Kit turns a requirement into a specification. Check order and obtain a separate request before choosing. Specify describes the feature. Autonomous handles that single feature locally.*

### Specify
<!-- spec-kit-command-id: speckit.specify -->
```text
$speckit-specify Verwende requirements/intakes/active/Lastenheft_VM_CLI.md und alle zugehörigen Voraussetzungen. Nur Spezifikation. Keine Implementierung, Commits oder Remote-Aktionen.
```

### Autonomous
<!-- spec-kit-command-id: speckit.autonomous -->
```text
$speckit-autonomous Bearbeite genau requirements/intakes/active/Lastenheft_VM_CLI.md im Modus LocalImplementation unter Beachtung aller Abhängigkeiten und Abnahmeregeln. Keine Veröffentlichung, Remote-Aktion, Umgehung, Geheimnisse oder Folgefeatures.
```
<!-- intake-authoring:end -->
