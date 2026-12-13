<!-- intake-authoring:begin -->
# TP2-15 · M2 mit Referenzwerten belegen / Support M2 with reference values

[Begriffe und Lieferbedingungen / Terms and delivery conditions](../../roadmap.md) · Compiler, VM und IDE / Compiler, VM and IDE

Für Auszubildende ab Jahr 1 genügt eine einfache Rechnung. Der erste Schritt ist die Prüfung der Vorgänger. Der PL/0-Stapel enthält auch Aufrufdaten. Der Rechner braucht eigenen Zustand.
Voraussetzung für die Umsetzung / Required before implementation: [RPN_Model_Profiles](../active/Lastenheft_RPN_Model_Profiles.md).

*First-year learners need only basic arithmetic. Check predecessors first. The PL/0 stack also holds call data. The calculator needs its own state.*

## Auftrag und Grenzen / Scope and limits

**TP2-15-FR** · Erfasse Startregister, Modus, Eingabe, Soll- und Istwerte, Fehler und Herkunft. Nutze physische 32SII und 42S sowie Handbuch und versionierte Emulatoren für 15C und 41CX. Wiederhole die Tests am veröffentlichten Paket.

*Record initial registers, mode, input, expected and actual output, errors and origin. Use physical 32SII and 42S devices and manuals plus versioned emulators for 15C and 41CX. Repeat on the released package.*

Ausgenommen sind weitere Arbeiten am Thema „Hardwarebeschaffung“. / *Excluded here: Buying equipment.*

## Übung und Abnahme / Exercise and acceptance

**TP2-15-AC** · Prüfe pro Modell ENTER, LAST X, Rundung, Grenzwert und Fehler. Weise Abweichungen separat aus. Ein fehlender Gerätewert bleibt offen, eine mathematische Herleitung zählt nicht als Messung.

*Check ENTER, LAST X, rounding, limits and errors per model. Report differences separately. Missing device values remain open and a derived value cannot count as a measurement.*

```mermaid
flowchart LR
  P["TP2-14"] --> S["M2 mit Referenzwerten belegen / Support M2 with reference values"]
  S --> T["TP2-15-AC · Vergleich / Check"]
```

Nach den oben genannten Voraussetzungen folgt „M2 mit Referenzwerten belegen“. Vergleiche anschließend Soll und Ist in TP2-15-AC und halte Abweichungen offen.

*Once the listed prerequisites hold, complete “Support M2 with reference values”. Compare expected and actual results in TP2-15-AC and keep differences open.*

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
$speckit-specify Verwende requirements/intakes/active/Lastenheft_RPN_Hardware_And_Emulator_Reference_Tests.md und alle zugehörigen Voraussetzungen. Nur Spezifikation. Keine Implementierung, Commits oder Remote-Aktionen.
```

### Autonomous
<!-- spec-kit-command-id: speckit.autonomous -->
```text
$speckit-autonomous Bearbeite genau requirements/intakes/active/Lastenheft_RPN_Hardware_And_Emulator_Reference_Tests.md im Modus LocalImplementation unter Beachtung aller Abhängigkeiten und Abnahmeregeln. Keine Veröffentlichung, Remote-Aktion, Umgehung, Geheimnisse oder Folgefeatures.
```
<!-- intake-authoring:end -->
