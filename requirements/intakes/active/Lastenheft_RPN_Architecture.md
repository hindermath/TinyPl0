<!-- intake-authoring:begin -->
# TP2-08 · Tasten und Programme gemeinsam abbilden / Represent keys and programs consistently

[Begriffe und Lieferbedingungen / Terms and delivery conditions](../../roadmap.md) · Compiler, VM und IDE / Compiler, VM and IDE

Für Auszubildende ab Jahr 1 genügt eine einfache Rechnung. Der erste Schritt ist die Prüfung der Vorgänger. Der PL/0-Stapel enthält auch Aufrufdaten. Der Rechner braucht eigenen Zustand.
Voraussetzung für die Umsetzung / Required before implementation: [NuGet_Numeric_Integration](../active/Lastenheft_NuGet_Numeric_Integration.md).

*First-year learners need only basic arithmetic. Check predecessors first. The PL/0 stack also holds call data. The calculator needs its own state.*

## Auftrag und Grenzen / Scope and limits

**TP2-08-FR** · Entkopple Pl0.Rpn von VM, Compiler und Terminal.Gui. Eine Zwischensprache (IR) beschreibt Operation, Argument und Herkunft. Nur die Integrationskomponente kennt IR und P-Code. Ergänze ArchitectureGuardTests.

*Decouple Pl0.Rpn from the VM, compiler and Terminal.Gui. An intermediate representation (IR) records operation, argument and origin. Only the bridge knows both IR and P-code. Extend ArchitectureGuardTests.*

Ausgenommen sind weitere Arbeiten am Thema „Tastenlayout“. / *Excluded here: Keyboard layout.*

## Übung und Abnahme / Exercise and acceptance

**TP2-08-AC** · Tasteneingabe und ein Testprogramm für RCL A erzeugen dieselbe Ladeoperation. Ein ungültiges Register bleibt lokalisierbar. Der Architekturtest erkennt eine künstliche Rückabhängigkeit.

*Keys and a sample RCL A program produce the same load operation. Locate an invalid register. The architecture test detects a simulated reverse dependency.*

```mermaid
flowchart LR
  P["TP1-07"] --> S["Tasten und Programme gemeinsam abbilden / Represent keys and programs consistently"]
  S --> T["TP2-08-AC · Vergleich / Check"]
```

Nach den oben genannten Voraussetzungen folgt „Tasten und Programme gemeinsam abbilden“. Vergleiche anschließend Soll und Ist in TP2-08-AC und halte Abweichungen offen.

*Once the listed prerequisites hold, complete “Represent keys and programs consistently”. Compare expected and actual results in TP2-08-AC and keep differences open.*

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
$speckit-specify Verwende requirements/intakes/active/Lastenheft_RPN_Architecture.md und alle zugehörigen Voraussetzungen. Nur Spezifikation. Keine Implementierung, Commits oder Remote-Aktionen.
```

### Autonomous
<!-- spec-kit-command-id: speckit.autonomous -->
```text
$speckit-autonomous Bearbeite genau requirements/intakes/active/Lastenheft_RPN_Architecture.md im Modus LocalImplementation unter Beachtung aller Abhängigkeiten und Abnahmeregeln. Keine Veröffentlichung, Remote-Aktion, Umgehung, Geheimnisse oder Folgefeatures.
```
<!-- intake-authoring:end -->
