<!-- intake-authoring:begin -->
# TP1-01 · Historischen Kern von Erweiterungen abgrenzen / Separate the historical core from extensions

[Begriffe und Lieferbedingungen / Terms and delivery conditions](../../roadmap.md) · Compiler, VM und IDE / Compiler, VM and IDE

Für Auszubildende ab Jahr 1 genügt eine einfache Rechnung. Der erste Schritt ist die Prüfung der Vorgänger. Die bisherige VM arbeitet mit ganzen Zahlen.
Voraussetzung für die Umsetzung / Required before implementation: [Embeddable-VM-und-NuGet.006-embeddable-vm-nuget](../archive/Lastenheft_Embeddable-VM-und-NuGet.006-embeddable-vm-nuget.md).

*First-year learners need only basic arithmetic. Check predecessors first. The existing VM uses integers.*

## Auftrag und Grenzen / Scope and limits

**TP1-01-FR** · Die bisherigen Projektregeln beschränken Sprache und Zielmaschine. Beschreibe je Erweiterung Schalter, Abschaltweg und betroffene Verträge. Gleiche die fünf Agentendateien mit Grammatik und VM-Regeln ab.

*Current rules constrain the language and target. Record the switch, opt-out and affected contracts for each extension. Match all five agent files to grammar and VM rules.*

Ausgenommen sind weitere Arbeiten am Thema „Freigabe von Optimierung oder CLR“. / *Excluded here: Approval of optimization or CLR.*

## Übung und Abnahme / Exercise and acceptance

**TP1-01-AC** · Ein Vergleich ohne Schalter erhält alle 41 Referenzfälle, [ und ] sowie die Opcodes 0–7. Eine unbekannte Option darf keine Erweiterung aktivieren.

*A comparison without flags preserves all 41 reference cases, [ and ] and opcodes 0–7. An unknown option cannot activate an extension.*

```mermaid
flowchart LR
  P["Bestand / Baseline"] --> S["Historischen Kern von Erweiterungen abgrenzen / Separate the historical core from extensions"]
  S --> T["TP1-01-AC · Vergleich / Check"]
```

Nach den oben genannten Voraussetzungen folgt „Historischen Kern von Erweiterungen abgrenzen“. Vergleiche anschließend Soll und Ist in TP1-01-AC und halte Abweichungen offen.

*Once the listed prerequisites hold, complete “Separate the historical core from extensions”. Compare expected and actual results in TP1-01-AC and keep differences open.*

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
$speckit-specify Verwende requirements/intakes/active/Lastenheft_Constitution_Extensions.md und alle zugehörigen Voraussetzungen. Nur Spezifikation. Keine Implementierung, Commits oder Remote-Aktionen.
```

### Autonomous
<!-- spec-kit-command-id: speckit.autonomous -->
```text
$speckit-autonomous Bearbeite genau requirements/intakes/active/Lastenheft_Constitution_Extensions.md im Modus LocalImplementation unter Beachtung aller Abhängigkeiten und Abnahmeregeln. Keine Veröffentlichung, Remote-Aktion, Umgehung, Geheimnisse oder Folgefeatures.
```
<!-- intake-authoring:end -->
