<!-- intake-authoring:begin -->
# TP1-06 · Ausdrücke ohne Klammern übersetzen / Compile expressions without parentheses

[Begriffe und Lieferbedingungen / Terms and delivery conditions](../../roadmap.md) · Compiler, VM und IDE / Compiler, VM and IDE

Für Auszubildende ab Jahr 1 genügt eine einfache Rechnung. Der erste Schritt ist die Prüfung der Vorgänger. Die bisherige VM arbeitet mit ganzen Zahlen.
Voraussetzung für die Umsetzung / Required before implementation: [Compiler_Float64](../active/Lastenheft_Compiler_Float64.md).

*First-year learners need only basic arithmetic. Check predecessors first. The existing VM uses integers.*

## Auftrag und Grenzen / Scope and limits

**TP1-06-FR** · Wähle Infix oder Postfix unabhängig von Dialekt und Zahlenmodell über API, IDE und --notation=rpn. Prüfe je Ausdruck die Zahl der Operanden bis zum Trennzeichen. Der rechte Operand liegt oben.

*Select infix or postfix independently of dialect and numeric model through the API, IDE and --notation=rpn. Check operand count at each expression boundary. The right operand is on top.*

Ausgenommen sind weitere Arbeiten am Thema „HP-Register und .rpn-Programme“. / *Excluded here: HP registers and .rpn programs.*

## Übung und Abnahme / Exercise and acceptance

**TP1-06-AC** · 3 4 + 2 * und (3 + 4) * 2 liefern identischen Rechencode und 14. Prüfe 7 2 - auf 5. Weise 3 + sowie 3 4 mit Fundstelle ab.

*3 4 + 2 * and (3 + 4) * 2 emit identical arithmetic and yield 14. Check 7 2 - gives 5. Reject 3 + and 3 4 with locations.*

```mermaid
flowchart LR
  P["TP1-05"] --> S["Ausdrücke ohne Klammern übersetzen / Compile expressions without parentheses"]
  S --> T["TP1-06-AC · Vergleich / Check"]
```

Nach den oben genannten Voraussetzungen folgt „Ausdrücke ohne Klammern übersetzen“. Vergleiche anschließend Soll und Ist in TP1-06-AC und halte Abweichungen offen.

*Once the listed prerequisites hold, complete “Compile expressions without parentheses”. Compare expected and actual results in TP1-06-AC and keep differences open.*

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
$speckit-specify Verwende requirements/intakes/active/Lastenheft_RPN_Basic.md und alle zugehörigen Voraussetzungen. Nur Spezifikation. Keine Implementierung, Commits oder Remote-Aktionen.
```

### Autonomous
<!-- spec-kit-command-id: speckit.autonomous -->
```text
$speckit-autonomous Bearbeite genau requirements/intakes/active/Lastenheft_RPN_Basic.md im Modus LocalImplementation unter Beachtung aller Abhängigkeiten und Abnahmeregeln. Keine Veröffentlichung, Remote-Aktion, Umgehung, Geheimnisse oder Folgefeatures.
```
<!-- intake-authoring:end -->
