<!-- intake-authoring:begin -->
# TP1-02 · Adressen von Rechenwerten trennen / Separate addresses and operands

[Begriffe und Lieferbedingungen / Terms and delivery conditions](../../roadmap.md) · Compiler, VM und IDE / Compiler, VM and IDE

Für Auszubildende ab Jahr 1 genügt eine einfache Rechnung. Der erste Schritt ist die Prüfung der Vorgänger. Die bisherige VM arbeitet mit ganzen Zahlen.
Voraussetzung für die Umsetzung / Required before implementation: [Constitution_Extensions](../archive/Lastenheft_Constitution_Extensions.007-constitution-extensions.md).

*First-year learners need only basic arithmetic. Check predecessors first. The existing VM uses integers.*

## Auftrag und Grenzen / Scope and limits

**TP1-02-FR** · Die VM speichert heute alles im int-Stack. Definiere getrennte Zugriffe für Daten und Aufrufrahmen sowie typisierte Ein- und Ausgabe und unveränderliche Debuggerkopien. Erhalte die bisherigen int-Schnittstellen.

*The VM uses an int stack. Define separate access to data and call frames, typed input and output and immutable debugger snapshots. Preserve existing integer APIs.*

Ausgenommen sind weitere Arbeiten am Thema „Dateiformat“. / *Excluded here: File format.*

## Übung und Abnahme / Exercise and acceptance

**TP1-02-AC** · Verfolge einen verschachtelten Aufruf mit 3.75 als Testwert. Rücksprung, P, B und T bleiben ganzzahlig. Ein Schreibversuch auf einen Steuerplatz scheitert vor der Änderung.

*Trace a nested call with 3.75 as a test value. The return address, P, B and T stay integral. A write to a control slot fails before mutation.*

```mermaid
flowchart LR
  P["TP1-01"] --> S["Adressen von Rechenwerten trennen / Separate addresses and operands"]
  S --> T["TP1-02-AC · Vergleich / Check"]
```

Nach den oben genannten Voraussetzungen folgt „Adressen von Rechenwerten trennen“. Vergleiche anschließend Soll und Ist in TP1-02-AC und halte Abweichungen offen.

*Once the listed prerequisites hold, complete “Separate addresses and operands”. Compare expected and actual results in TP1-02-AC and keep differences open.*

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
$speckit-specify Verwende requirements/intakes/active/Lastenheft_VM_Numeric_Architecture.md und alle zugehörigen Voraussetzungen. Nur Spezifikation. Keine Implementierung, Commits oder Remote-Aktionen.
```

### Autonomous
<!-- spec-kit-command-id: speckit.autonomous -->
```text
$speckit-autonomous Bearbeite genau requirements/intakes/active/Lastenheft_VM_Numeric_Architecture.md im Modus LocalImplementation unter Beachtung aller Abhängigkeiten und Abnahmeregeln. Keine Veröffentlichung, Remote-Aktion, Umgehung, Geheimnisse oder Folgefeatures.
```
<!-- intake-authoring:end -->
