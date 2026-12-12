<!-- intake-authoring:begin -->
# TP1-07 · M1 für TinyCalc liefern / Deliver M1 to TinyCalc

[Begriffe und Lieferbedingungen / Terms and delivery conditions](../../roadmap.md) · Compiler, VM und IDE / Compiler, VM and IDE

Für Auszubildende ab Jahr 1 genügt eine einfache Rechnung. Der erste Schritt ist die Prüfung der Vorgänger. Die bisherige VM arbeitet mit ganzen Zahlen.
Voraussetzung für die Umsetzung / Required before implementation: [RPN_Basic](../active/Lastenheft_RPN_Basic.md).

*First-year learners need only basic arithmetic. Check predecessors first. The existing VM uses integers.*

## Auftrag und Grenzen / Scope and limits

**TP1-07-FR** · Binde TinyPl0.Core und TinyPl0.Vm versionsgleich in ein unabhängiges .NET-11-Projekt ein. Prüfe die alten Aufrufe sowie neue Modus-, Diagnose-, Abbruch- und Schrittschnittstellen.

*Pin matching TinyPl0.Core and TinyPl0.Vm in an independent .NET 11 project. Check legacy calls and the new mode, diagnostic, cancellation and step APIs.*

Ausgenommen sind weitere Arbeiten am Thema „Änderungen an TinyCalc“. / *Excluded here: TinyCalc edits.*

## Übung und Abnahme / Exercise and acceptance

**TP1-07-AC** · Ein gesperrter Restore aus NuGet.org kompiliert 7 2 / in beiden Zahlenmodellen. Ein Endloslauf stoppt am Budget. Fehlt ein Paketnachweis, bleibt M1 offen.

*A locked restore from NuGet.org supports compiling 7 2 / in both models. An infinite loop stops at its budget. Missing package evidence keeps M1 open.*

```mermaid
flowchart LR
  P["TP1-06"] --> S["M1 für TinyCalc liefern / Deliver M1 to TinyCalc"]
  S --> T["TP1-07-AC · Vergleich / Check"]
```

Nach den oben genannten Voraussetzungen folgt „M1 für TinyCalc liefern“. Vergleiche anschließend Soll und Ist in TP1-07-AC und halte Abweichungen offen.

*Once the listed prerequisites hold, complete “Deliver M1 to TinyCalc”. Compare expected and actual results in TP1-07-AC and keep differences open.*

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
$speckit-specify Verwende requirements/intakes/active/Lastenheft_NuGet_Numeric_Integration.md und alle zugehörigen Voraussetzungen. Nur Spezifikation. Keine Implementierung, Commits oder Remote-Aktionen.
```

### Autonomous
<!-- spec-kit-command-id: speckit.autonomous -->
```text
$speckit-autonomous Bearbeite genau requirements/intakes/active/Lastenheft_NuGet_Numeric_Integration.md im Modus LocalImplementation unter Beachtung aller Abhängigkeiten und Abnahmeregeln. Keine Veröffentlichung, Remote-Aktion, Umgehung, Geheimnisse oder Folgefeatures.
```
<!-- intake-authoring:end -->
