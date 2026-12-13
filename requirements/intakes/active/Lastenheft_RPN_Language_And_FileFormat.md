<!-- intake-authoring:begin -->
# TP4-23 · Programme lesbar austauschen / Exchange readable programs

[Begriffe und Lieferbedingungen / Terms and delivery conditions](../../roadmap.md) · Compiler, VM und IDE / Compiler, VM and IDE

Für Auszubildende ab Jahr 1 genügt eine einfache Rechnung. Der erste Schritt ist die Prüfung der Vorgänger. Der PL/0-Stapel enthält auch Aufrufdaten. Der Rechner braucht eigenen Zustand.
Voraussetzung für die Umsetzung / Required before implementation: [IDE-Erweiterung-Pl0Ide_PAsm_PCod](../active/Lastenheft_IDE-Erweiterung-Pl0Ide_PAsm_PCod.md).

*First-year learners need only basic arithmetic. Check predecessors first. The PL/0 stack also holds call data. The calculator needs its own state.*

## Auftrag und Grenzen / Scope and limits

**TP4-23-FR** · Definiere UTF-8, Version, Modell, Arithmetik, Kommentare und Befehle in einer formalen Grammatik (EBNF). Erhalte Modellschreibweisen und Quellpositionen bei der Übersetzung zur IR.

*Define UTF-8, version, model, arithmetic, comments and commands in a formal grammar (EBNF). Preserve model spelling and source locations when translating to IR.*

Ausgenommen sind weitere Arbeiten am Thema „Umdeutung von .pl0“. / *Excluded here: Reinterpreting .pl0.*

## Übung und Abnahme / Exercise and acceptance

**TP4-23-AC** · Lade, speichere und lies ein Programm mit LBL A und RTN. Die Befehlsfolge bleibt identisch. Doppelte Marken und unbekannte Versionen melden eine Fundstelle ohne Ausführung.

*Round-trip a program with LBL A and RTN. Preserve the command sequence. Duplicate labels and unknown versions report locations without execution.*

```mermaid
flowchart LR
  P["TP3-22"] --> S["Programme lesbar austauschen / Exchange readable programs"]
  S --> T["TP4-23-AC · Vergleich / Check"]
```

Nach den oben genannten Voraussetzungen folgt „Programme lesbar austauschen“. Vergleiche anschließend Soll und Ist in TP4-23-AC und halte Abweichungen offen.

*Once the listed prerequisites hold, complete “Exchange readable programs”. Compare expected and actual results in TP4-23-AC and keep differences open.*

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
$speckit-specify Verwende requirements/intakes/active/Lastenheft_RPN_Language_And_FileFormat.md und alle zugehörigen Voraussetzungen. Nur Spezifikation. Keine Implementierung, Commits oder Remote-Aktionen.
```

### Autonomous
<!-- spec-kit-command-id: speckit.autonomous -->
```text
$speckit-autonomous Bearbeite genau requirements/intakes/active/Lastenheft_RPN_Language_And_FileFormat.md im Modus LocalImplementation unter Beachtung aller Abhängigkeiten und Abnahmeregeln. Keine Veröffentlichung, Remote-Aktion, Umgehung, Geheimnisse oder Folgefeatures.
```
<!-- intake-authoring:end -->
