<!-- intake-authoring:begin -->
# TP3-22 · P-Assembler und P-Code untersuchen / Inspect assembler and P-code

[Begriffe und Lieferbedingungen / Terms and delivery conditions](../../roadmap.md) · Compiler, VM und IDE / Compiler, VM and IDE

Für Auszubildende ab Jahr 1 genügt eine einfache Rechnung. Der erste Schritt ist die Prüfung der Vorgänger. Die neue Paketgrenze erweitert den bisherigen Prüfumfang.
Voraussetzung für die Umsetzung / Required before implementation: [VM_CLI](../active/Lastenheft_VM_CLI.md) + [Embeddable-VM-und-NuGet.006-embeddable-vm-nuget](../archive/Lastenheft_Embeddable-VM-und-NuGet.006-embeddable-vm-nuget.md).

*First-year learners need only basic arithmetic. Check predecessors first. The new package boundary expands previous checks.*

## Auftrag und Grenzen / Scope and limits

**TP3-22-FR** · Wähle Editor, Formatprüfung und Build-Aufgabe passend zur Datei. Nutze dieselbe Ladeprüfung wie die VM-CLI.

*Choose editor, validation and build action by file. Reuse VM CLI load checks.*

Ausgenommen sind weitere Arbeiten am Thema „RPN-Editor“. / *Excluded here: RPN editor.*

## Übung und Abnahme / Exercise and acceptance

**TP3-22-AC** · Öffne .pasm und .pcode, setze jeweils einen Haltepunkt und vergleiche Stapel und Register mit der CLI. Ein fehlerhafter Befehl markiert seine Zeile.

*Open .pasm and .pcode, set breakpoints and compare stack and registers with the CLI. Highlight the line of an invalid instruction.*

```mermaid
flowchart LR
  P["TP3-21"] --> S["P-Assembler und P-Code untersuchen / Inspect assembler and P-code"]
  S --> T["TP3-22-AC · Vergleich / Check"]
```

Nach den oben genannten Voraussetzungen folgt „P-Assembler und P-Code untersuchen“. Vergleiche anschließend Soll und Ist in TP3-22-AC und halte Abweichungen offen.

*Once the listed prerequisites hold, complete “Inspect assembler and P-code”. Compare expected and actual results in TP3-22-AC and keep differences open.*

## Nachweis / Evidence

**Mac-first · 2026-12-13** — Verbindlich ist macOS auf Apple Silicon mit .NET 11 und C# 15. Rider ist primär, VS Code optional. Windows, WSL2/Ubuntu und Linux sind optionale Kompatibilitätsprüfungen. Fehlende oder fehlgeschlagene Läufe dokumentieren. Sicherheits-, Integritäts- und Lieferkettenprüfungen bleiben unabhängig vom Runner Pflicht.

*Require macOS on Apple Silicon with .NET 11 and C# 15. Prefer Rider. VS Code is optional. Windows, WSL2/Ubuntu and Linux compatibility checks are optional. Report missing or failed runs. Security, integrity and supply-chain checks remain mandatory on any runner.*

Liefere den betroffenen Entwurf, Testfälle und eine zweisprachige Erklärung mit Revision, Eingabe, Soll, Ist und Grenze des Nachweises. Prüfe fehlerhafte Eingaben und Abbruch ohne Datenverlust. Keine privaten Daten in Beispielen oder Protokollen. Nutze den [Prüfrahmen](../../consolidation.md) einschließlich Sicherheits- und Barrierefreiheitsregeln. Das Manifest entscheidet über den Status.

*Deliver the affected design, tests and a bilingual explanation with revision, input, expected and actual results and evidence limits. Check invalid input and cancellation without data loss. Keep private data out of examples and logs. Apply the linked security and accessibility checks. The manifest determines status.*

## Fortgeltende Details / Retained details

## IDE-Erweiterung für Pl0.Ide
- Die IDE-Erweiterung für Pl0.Ide ermöglicht die Integration von P-Assembler und P-Code-Dateien in dem IDE-Quellcode-Editor.
- Wenn P-Assembler oder P-Code im Quellcode-Editor erkannt wird, wird automatisch ein entsprechender Editor-Modus aktiviert, der P-Assembler und P-Code unterstützt.
- Quellcode-Formatierung für P-Assembler und P-Code-Dateien
- Einstellungen->Build erstellt den Build-Task für P-Assembler und P-Code-Dateien und das Ergebnis wird direkt im Fenster für den P-Assembler oder P-Code angezeigt mit der gleichen Funktionalität wie bei Pl/0-Quellcode.


## Funktionalitäten
- Die IDE-Erweiterung unterstützt verschiedene Funktionalitäten für die Arbeit mit P-Assembler und P-Code-Dateien.
- Syntax-Highlighting für P-Assembler und P-Code-Dateien
- Fehlerhervorhebung für P-Assembler und P-Code-Dateien
- Code-Vervollständigung für P-Assembler und P-Code-Symbole

---

*Detect each editor mode automatically. Format source, highlight syntax and errors, complete symbols and display build results in the correct window.*

<!-- intake-authoring:prompts -->
## Getrennte Folgeaufträge / Separate follow-up requests

Spec Kit führt von der Anforderung zur Spezifikation. Wähle erst nach Prüfung der Reihenfolge und eigenem Auftrag eine Alternative. Specify beschreibt das Feature. Autonomous bearbeitet genau dieses Feature lokal.

*Spec Kit turns a requirement into a specification. Check order and obtain a separate request before choosing. Specify describes the feature. Autonomous handles that single feature locally.*

### Specify
<!-- spec-kit-command-id: speckit.specify -->
```text
$speckit-specify Verwende requirements/intakes/active/Lastenheft_IDE-Erweiterung-Pl0Ide_PAsm_PCod.md und alle zugehörigen Voraussetzungen. Nur Spezifikation. Keine Implementierung, Commits oder Remote-Aktionen.
```

### Autonomous
<!-- spec-kit-command-id: speckit.autonomous -->
```text
$speckit-autonomous Bearbeite genau requirements/intakes/active/Lastenheft_IDE-Erweiterung-Pl0Ide_PAsm_PCod.md im Modus LocalImplementation unter Beachtung aller Abhängigkeiten und Abnahmeregeln. Keine Veröffentlichung, Remote-Aktion, Umgehung, Geheimnisse oder Folgefeatures.
```
<!-- intake-authoring:end -->
