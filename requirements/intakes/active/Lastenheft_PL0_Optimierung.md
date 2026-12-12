<!-- intake-authoring:begin -->
# TP5-29 · Optionale Optimierung untersuchen / Evaluate optional optimization

[Begriffe und Lieferbedingungen / Terms and delivery conditions](../../roadmap.md) · Compiler, VM und IDE / Compiler, VM and IDE

Für Auszubildende ab Jahr 1 genügt eine einfache Rechnung. Der erste Schritt ist die Prüfung der Vorgänger. Die neue Paketgrenze erweitert den bisherigen Prüfumfang.
Voraussetzung für die Umsetzung / Required before implementation: [RPN_Didactics](../active/Lastenheft_RPN_Didactics.md).

*First-year learners need only basic arithmetic. Check predecessors first. The new package boundary expands previous checks.*

## Auftrag und Grenzen / Scope and limits

**TP5-29-FR** · Verlange eine eigene Architekturentscheidung vor Aktivierung. Belege je Schalter, dass Fehler, Reihenfolge und Rundung erhalten bleiben.

*Require an architecture decision before enabling each option. Preserve errors, order and rounding.*

Ausgenommen sind weitere Arbeiten am Thema „Standardoptimierung“. / *Excluded here: Optimizing by default.*

## Übung und Abnahme / Exercise and acceptance

**TP5-29-AC** · Vergleiche optimierten und normalen Lauf bei Division durch null und bei Float64-Grenzfällen. Ohne Freigabe bleibt die Option blockiert.

*Compare optimized and normal runs for division by zero and Float64 boundaries. Keep blocked pending approval.*

```mermaid
flowchart LR
  P["TP4-28"] --> S["Optionale Optimierung untersuchen / Evaluate optional optimization"]
  S --> T["TP5-29-AC · Vergleich / Check"]
```

Nach den oben genannten Voraussetzungen folgt „Optionale Optimierung untersuchen“. Vergleiche anschließend Soll und Ist in TP5-29-AC und halte Abweichungen offen.

*Once the listed prerequisites hold, complete “Evaluate optional optimization”. Compare expected and actual results in TP5-29-AC and keep differences open.*

## Nachweis / Evidence

**Mac-first · 2026-12-13** — Verbindlich ist macOS auf Apple Silicon mit .NET 11 und C# 15. Rider ist primär, VS Code optional. Windows, WSL2/Ubuntu und Linux sind optionale Kompatibilitätsprüfungen. Fehlende oder fehlgeschlagene Läufe dokumentieren. Sicherheits-, Integritäts- und Lieferkettenprüfungen bleiben unabhängig vom Runner Pflicht.

*Require macOS on Apple Silicon with .NET 11 and C# 15. Prefer Rider. VS Code is optional. Windows, WSL2/Ubuntu and Linux compatibility checks are optional. Report missing or failed runs. Security, integrity and supply-chain checks remain mandatory on any runner.*

Liefere den betroffenen Entwurf, Testfälle und eine zweisprachige Erklärung mit Revision, Eingabe, Soll, Ist und Grenze des Nachweises. Prüfe fehlerhafte Eingaben und Abbruch ohne Datenverlust. Keine privaten Daten in Beispielen oder Protokollen. Nutze den [Prüfrahmen](../../consolidation.md) einschließlich Sicherheits- und Barrierefreiheitsregeln. Das Manifest entscheidet über den Status.

*Deliver the affected design, tests and a bilingual explanation with revision, input, expected and actual results and evidence limits. Check invalid input and cancellation without data loss. Keep private data out of examples and logs. Apply the linked security and accessibility checks. The manifest determines status.*

## Fortgeltende Details / Retained details

## Beschreibung
In diesem Abschnitt werden die Strategien und Techniken zur Optimierung des generierten PL/0-Codes beschrieben. Ziel ist es, die Effizienz des Zielcodes zu steigern und die Ausführungszeit sowie den Speicherbedarf zu minimieren.

## Optimierungstechniken
* **Constant Folding:** Berechnungen mit konstanten Werten werden bereits zur Kompilierzeit durchgeführt.
* **Dead Code Elimination:** Nicht erreichbarer Code oder Anweisungen ohne Auswirkung werden entfernt.
* **Algebraische Vereinfachungen:** Mathematische Ausdrücke werden vereinfacht (z.B. `x + 0` oder `x * 1`).
* **Register-Optimierung:** Effizientere Nutzung der virtuellen Register der Zielmaschine.

## Compiler-Switches
| Switch            | Bedeutung                       | Hinweis/Beispiel                                     |
|-------------------|---------------------------------|------------------------------------------------------|
| `--opt=fold`      | Constant Folding                | z. B. konstante Ausdrücke zur Compile-Zeit auswerten |
| `--opt=dce`       | Dead Code Elimination           | nicht erreichbaren/wirkungslosen Code entfernen      |
| `--opt=alg`       | Algebraische Vereinfachungen    | z. B. `x + 0`, `x * 1` vereinfachen                  |
| `--opt=reg`       | Register-Optimierung            | effizientere Nutzung der (virtuellen) Register       |
| `--opt=all`       | alle Optimierungen aktivieren   | Sammelschalter                                       |
| `--no-opt`        | alle Optimierungen deaktivieren | überschreibt ggf. gesetzte `--opt=...`               |
| `--no-opt=<name>` | eine Optimierung deaktivieren   | z. B. `--no-opt=fold`                                |
So kann man in Tests einzelne Optimierungen gezielt prüfen.

---

*After approval, compare constant folding, unreachable code removal, algebraic simplification and register use. Test selective and combined flags, including explicit opt-out.*

<!-- intake-authoring:prompts -->
## Getrennte Folgeaufträge / Separate follow-up requests

Spec Kit führt von der Anforderung zur Spezifikation. Wähle erst nach Prüfung der Reihenfolge und eigenem Auftrag eine Alternative. Specify beschreibt das Feature. Autonomous bearbeitet genau dieses Feature lokal.

*Spec Kit turns a requirement into a specification. Check order and obtain a separate request before choosing. Specify describes the feature. Autonomous handles that single feature locally.*

### Specify
<!-- spec-kit-command-id: speckit.specify -->
```text
$speckit-specify Verwende requirements/intakes/active/Lastenheft_PL0_Optimierung.md und alle zugehörigen Voraussetzungen. Nur Spezifikation. Keine Implementierung, Commits oder Remote-Aktionen.
```

### Autonomous
<!-- spec-kit-command-id: speckit.autonomous -->
```text
$speckit-autonomous Bearbeite genau requirements/intakes/active/Lastenheft_PL0_Optimierung.md im Modus LocalImplementation unter Beachtung aller Abhängigkeiten und Abnahmeregeln. Keine Veröffentlichung, Remote-Aktion, Umgehung, Geheimnisse oder Folgefeatures.
```
<!-- intake-authoring:end -->
