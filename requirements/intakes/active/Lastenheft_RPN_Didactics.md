<!-- intake-authoring:begin -->
# TP4-28 · Tasten und P-Code vergleichen / Compare keys and P-code

[Begriffe und Lieferbedingungen / Terms and delivery conditions](../../roadmap.md) · Compiler, VM und IDE / Compiler, VM and IDE

Für Auszubildende ab Jahr 1 genügt eine einfache Rechnung. Der erste Schritt ist die Prüfung der Vorgänger. Der PL/0-Stapel enthält auch Aufrufdaten. Der Rechner braucht eigenen Zustand.
Voraussetzung für die Umsetzung / Required before implementation: [RPN_Recording_Export](../active/Lastenheft_RPN_Recording_Export.md).

*First-year learners need only basic arithmetic. Check predecessors first. The PL/0 stack also holds call data. The calculator needs its own state.*

## Auftrag und Grenzen / Scope and limits

**TP4-28-FR** · Verbinde Eingabe, Infix, RPN, Stapel vorher und nachher, IR und P-Code im Lernfenster. Erkläre jeden Schritt in beiden Sprachen. Liefere die M3-Paketnachweise einschließlich begrenzter Ausführung und Export.

*Connect input, infix, RPN, stack before and after, IR and P-code in the learning view. Explain each step in both languages. Supply M3 package evidence including bounded execution and export.*

Ausgenommen sind weitere Arbeiten am Thema „Neue Zielformate“. / *Excluded here: Additional targets.*

## Übung und Abnahme / Exercise and acceptance

**TP4-28-AC** · Bei 7 ENTER 2 - nennt die Textansicht Y=7, X=2, Ergebnis 5 und LAST X=2. Ein unabhängiger Verbraucher wiederholt den Schritt und prüft Halt und Export.

*For 7 ENTER 2 - the text view reports Y=7, X=2, result 5 and LAST X=2. An independent consumer repeats the step and checks halt and export.*

```mermaid
flowchart LR
  P["TP4-27"] --> S["Tasten und P-Code vergleichen / Compare keys and P-code"]
  S --> T["TP4-28-AC · Vergleich / Check"]
```

Nach den oben genannten Voraussetzungen folgt „Tasten und P-Code vergleichen“. Vergleiche anschließend Soll und Ist in TP4-28-AC und halte Abweichungen offen.

*Once the listed prerequisites hold, complete “Compare keys and P-code”. Compare expected and actual results in TP4-28-AC and keep differences open.*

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
$speckit-specify Verwende requirements/intakes/active/Lastenheft_RPN_Didactics.md und alle zugehörigen Voraussetzungen. Nur Spezifikation. Keine Implementierung, Commits oder Remote-Aktionen.
```

### Autonomous
<!-- spec-kit-command-id: speckit.autonomous -->
```text
$speckit-autonomous Bearbeite genau requirements/intakes/active/Lastenheft_RPN_Didactics.md im Modus LocalImplementation unter Beachtung aller Abhängigkeiten und Abnahmeregeln. Keine Veröffentlichung, Remote-Aktion, Umgehung, Geheimnisse oder Folgefeatures.
```
<!-- intake-authoring:end -->
