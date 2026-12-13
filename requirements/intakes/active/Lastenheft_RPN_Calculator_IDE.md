<!-- intake-authoring:begin -->
# TP4-25 · Rechner und Editor verbinden / Connect calculator and editor

[Begriffe und Lieferbedingungen / Terms and delivery conditions](../../roadmap.md) · Compiler, VM und IDE / Compiler, VM and IDE

Für Auszubildende ab Jahr 1 genügt eine einfache Rechnung. Der erste Schritt ist die Prüfung der Vorgänger. Der PL/0-Stapel enthält auch Aufrufdaten. Der Rechner braucht eigenen Zustand.
Voraussetzung für die Umsetzung / Required before implementation: [RPN_Calculator_CLI](../active/Lastenheft_RPN_Calculator_CLI.md).

*First-year learners need only basic arithmetic. Check predecessors first. The PL/0 stack also holds call data. The calculator needs its own state.*

## Auftrag und Grenzen / Scope and limits

**TP4-25-FR** · Nutze ein gemeinsames Tastaturfenster mit modellabhängigen Tasten, Menüs und Zweitbelegungen. Öffne .rpn mit Hervorhebung und Prüfung. Trenne Lernansicht und Modellansicht.

*Use a shared keyboard window with model-specific keys, menus and shifts. Open .rpn with highlighting and validation. Separate learning and device views.*

Ausgenommen sind weitere Arbeiten am Thema „Eigener Interpreter im Fenster“. / *Excluded here: Interpreter in the window.*

## Übung und Abnahme / Exercise and acceptance

**TP4-25-AC** · Wechsle in allen vier Profilen ohne Maus zwischen Programm und Rechner. VoiceOver nennt X und Fokus. Ein Syntaxfehler lässt den Entwurf erhalten.

*Switch between program and calculator by keyboard in all four profiles. VoiceOver announces X and focus. A syntax error preserves the draft.*

```mermaid
flowchart LR
  P["TP4-24"] --> S["Rechner und Editor verbinden / Connect calculator and editor"]
  S --> T["TP4-25-AC · Vergleich / Check"]
```

Nach den oben genannten Voraussetzungen folgt „Rechner und Editor verbinden“. Vergleiche anschließend Soll und Ist in TP4-25-AC und halte Abweichungen offen.

*Once the listed prerequisites hold, complete “Connect calculator and editor”. Compare expected and actual results in TP4-25-AC and keep differences open.*

## Nachweis / Evidence

**Mac-first · 2026-12-13** — Verbindlich ist macOS auf Apple Silicon mit .NET 11 und C# 15. Rider ist primär, VS Code optional. Windows, WSL2/Ubuntu und Linux sind optionale Kompatibilitätsprüfungen. Fehlende oder fehlgeschlagene Läufe dokumentieren. Sicherheits-, Integritäts- und Lieferkettenprüfungen bleiben unabhängig vom Runner Pflicht.

*Require macOS on Apple Silicon with .NET 11 and C# 15. Prefer Rider. VS Code is optional. Windows, WSL2/Ubuntu and Linux compatibility checks are optional. Report missing or failed runs. Security, integrity and supply-chain checks remain mandatory on any runner.*

Liefere den betroffenen Entwurf, Testfälle und eine zweisprachige Erklärung mit Revision, Eingabe, Soll, Ist und Grenze des Nachweises. Prüfe fehlerhafte Eingaben und Abbruch ohne Datenverlust. Keine privaten Daten in Beispielen oder Protokollen. Nutze den [Prüfrahmen](../../consolidation.md) einschließlich Sicherheits- und Barrierefreiheitsregeln. Das Manifest entscheidet über den Status.

*Deliver the affected design, tests and a bilingual explanation with revision, input, expected and actual results and evidence limits. Check invalid input and cancellation without data loss. Keep private data out of examples and logs. Apply the linked security and accessibility checks. The manifest determines status.*

<!-- intake-authoring:prompts -->
## Getrennte Folgeaufträge / Separate follow-up requests

Spec Kit führt von der Anforderung zur Spezifikation. Wähle erst nach Prüfung der Reihenfolge und eigenem Auftrag eine Alternative. Specify beschreibt das Feature. Autonomous bearbeitet genau dieses Feature lokal.

*Spec Kit turns a requirement into a specification. Check order and obtain a separate request before choosing. Specify describes the feature. Autonomous handles that single feature locally.*

### Specify
<!-- spec-kit-command-id: speckit.specify -->
```text
$speckit-specify Verwende requirements/intakes/active/Lastenheft_RPN_Calculator_IDE.md und alle zugehörigen Voraussetzungen. Nur Spezifikation. Keine Implementierung, Commits oder Remote-Aktionen.
```

### Autonomous
<!-- spec-kit-command-id: speckit.autonomous -->
```text
$speckit-autonomous Bearbeite genau requirements/intakes/active/Lastenheft_RPN_Calculator_IDE.md im Modus LocalImplementation unter Beachtung aller Abhängigkeiten und Abnahmeregeln. Keine Veröffentlichung, Remote-Aktion, Umgehung, Geheimnisse oder Folgefeatures.
```
<!-- intake-authoring:end -->
