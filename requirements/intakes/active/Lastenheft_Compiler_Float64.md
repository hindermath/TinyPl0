<!-- intake-authoring:begin -->
# TP1-05 · Dezimalliterale erkennen / Recognise decimal literals

[Begriffe und Lieferbedingungen / Terms and delivery conditions](../../roadmap.md) · Compiler, VM und IDE / Compiler, VM and IDE

Für Auszubildende ab Jahr 1 genügt eine einfache Rechnung. Der erste Schritt ist die Prüfung der Vorgänger. Die bisherige VM arbeitet mit ganzen Zahlen.
Voraussetzung für die Umsetzung / Required before implementation: [VM_Float64](../active/Lastenheft_VM_Float64.md).

*First-year learners need only basic arithmetic. Check predecessors first. The existing VM uses integers.*

## Auftrag und Grenzen / Scope and limits

**TP1-05-FR** · Erweitere die Tokenisierung nur im Float64-Profil um Dezimalpunkt und vorzeichenbehaftete Exponenten. Unterscheide den Programmabschluss vom Punkt im Literal. Binde den Modus in Compileroptionen und Ausgabe.

*Extend tokenisation only in Float64 with a decimal point and signed exponents. Distinguish the program terminator from a decimal point. Bind the mode to options and output.*

Ausgenommen sind weitere Arbeiten am Thema „Neue Variablentypdeklarationen“. / *Excluded here: New type declarations.*

## Übung und Abnahme / Exercise and acceptance

**TP1-05-AC** · 1.5E3 + 25 ergibt 1525. Die Eingabe 1E+ scheitert mit Zeile und Spalte. Ein abschließender Punkt bleibt erhalten. Int32 weist 3.75 ab.

*1.5E3 + 25 produces 1525. Reject 1E+ with line and column. Preserve the final period. Int32 rejects 3.75.*

```mermaid
flowchart LR
  P["TP1-04"] --> S["Dezimalliterale erkennen / Recognise decimal literals"]
  S --> T["TP1-05-AC · Vergleich / Check"]
```

Nach den oben genannten Voraussetzungen folgt „Dezimalliterale erkennen“. Vergleiche anschließend Soll und Ist in TP1-05-AC und halte Abweichungen offen.

*Once the listed prerequisites hold, complete “Recognise decimal literals”. Compare expected and actual results in TP1-05-AC and keep differences open.*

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
$speckit-specify Verwende requirements/intakes/active/Lastenheft_Compiler_Float64.md und alle zugehörigen Voraussetzungen. Nur Spezifikation. Keine Implementierung, Commits oder Remote-Aktionen.
```

### Autonomous
<!-- spec-kit-command-id: speckit.autonomous -->
```text
$speckit-autonomous Bearbeite genau requirements/intakes/active/Lastenheft_Compiler_Float64.md im Modus LocalImplementation unter Beachtung aller Abhängigkeiten und Abnahmeregeln. Keine Veröffentlichung, Remote-Aktion, Umgehung, Geheimnisse oder Folgefeatures.
```
<!-- intake-authoring:end -->
