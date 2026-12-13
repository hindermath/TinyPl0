<!-- intake-authoring:begin -->
# TP5-30 · Ein optionales .NET-Ziel untersuchen / Study an optional .NET target

[Begriffe und Lieferbedingungen / Terms and delivery conditions](../../roadmap.md) · Compiler, VM und IDE / Compiler, VM and IDE

Für Auszubildende ab Jahr 1 genügt eine einfache Rechnung. Der erste Schritt ist die Prüfung der Vorgänger. Die neue Paketgrenze erweitert den bisherigen Prüfumfang.
Voraussetzung für die Umsetzung / Required before implementation: [PL0_Optimierung](../active/Lastenheft_PL0_Optimierung.md).

*First-year learners need only basic arithmetic. Check predecessors first. The new package boundary expands previous checks.*

## Auftrag und Grenzen / Scope and limits

**TP5-30-FR** · Begrenze das alternative Ziel auf separat genehmigte Programme. Dokumentiere Unterschiede zur VM sowie Grenzen der Ausführungsumgebung.

*Restrict the alternative target to separately approved programs. Document VM differences and execution boundaries.*

Ausgenommen sind weitere Arbeiten am Thema „TinyCalc-Zellfunktionen“. / *Excluded here: TinyCalc cell functions.*

## Übung und Abnahme / Exercise and acceptance

**TP5-30-AC** · Vergleiche freigegebene Beispiele mit der VM. Nicht unterstützte Profile dürfen keine Assembly erzeugen. Ohne Architekturentscheidung bleibt das Ziel blockiert.

*Compare approved examples with VM output. Unsupported profiles produce no assembly. Keep blocked until an architecture decision.*

```mermaid
flowchart LR
  P["TP5-29"] --> S["Ein optionales .NET-Ziel untersuchen / Study an optional .NET target"]
  S --> T["TP5-30-AC · Vergleich / Check"]
```

Nach den oben genannten Voraussetzungen folgt „Ein optionales .NET-Ziel untersuchen“. Vergleiche anschließend Soll und Ist in TP5-30-AC und halte Abweichungen offen.

*Once the listed prerequisites hold, complete “Study an optional .NET target”. Compare expected and actual results in TP5-30-AC and keep differences open.*

## Nachweis / Evidence

**Mac-first · 2026-12-13** — Verbindlich ist macOS auf Apple Silicon mit .NET 11 und C# 15. Rider ist primär, VS Code optional. Windows, WSL2/Ubuntu und Linux sind optionale Kompatibilitätsprüfungen. Fehlende oder fehlgeschlagene Läufe dokumentieren. Sicherheits-, Integritäts- und Lieferkettenprüfungen bleiben unabhängig vom Runner Pflicht.

*Require macOS on Apple Silicon with .NET 11 and C# 15. Prefer Rider. VS Code is optional. Windows, WSL2/Ubuntu and Linux compatibility checks are optional. Report missing or failed runs. Security, integrity and supply-chain checks remain mandatory on any runner.*

Liefere den betroffenen Entwurf, Testfälle und eine zweisprachige Erklärung mit Revision, Eingabe, Soll, Ist und Grenze des Nachweises. Prüfe fehlerhafte Eingaben und Abbruch ohne Datenverlust. Keine privaten Daten in Beispielen oder Protokollen. Nutze den [Prüfrahmen](../../consolidation.md) einschließlich Sicherheits- und Barrierefreiheitsregeln. Das Manifest entscheidet über den Status.

*Deliver the affected design, tests and a bilingual explanation with revision, input, expected and actual results and evidence limits. Check invalid input and cancellation without data loss. Keep private data out of examples and logs. Apply the linked security and accessibility checks. The manifest determines status.*

## Fortgeltende Details / Retained details

## Implementierungsphase: Code-Generierung (`--clr`)
* Integration eines neuen Backends, das statt des PL/0-Zwischencodes direkt CIL (Common Intermediate Language) erzeugt.
* Nutzung von `System.Reflection.Emit` zur Erstellung einer Assembly entweder im Speicher oder als Assembly-Datei mit der Dateiendung`.dll`.

| Parameter/Switch | Beschreibung                                                                                                                 |
|:----------------:|------------------------------------------------------------------------------------------------------------------------------|
|   --clr=inmem    | Erzeugt eine ausführbare .Net Assembly im Speicher und führt diese aus.                                                      |
|   `--clr=dll`    | Erzeugt eine ausführbare .Net Assembly-Datei mit der Datei-Endung '.dll', die mit dem Befehl 'dotnet' ausgeführt werden kann |

---

*After approval, evaluate CIL with System.Reflection.Emit, in-memory execution (--clr=inmem) and runnable DLL output (--clr=dll).*

<!-- intake-authoring:prompts -->
## Getrennte Folgeaufträge / Separate follow-up requests

Spec Kit führt von der Anforderung zur Spezifikation. Wähle erst nach Prüfung der Reihenfolge und eigenem Auftrag eine Alternative. Specify beschreibt das Feature. Autonomous bearbeitet genau dieses Feature lokal.

*Spec Kit turns a requirement into a specification. Check order and obtain a separate request before choosing. Specify describes the feature. Autonomous handles that single feature locally.*

### Specify
<!-- spec-kit-command-id: speckit.specify -->
```text
$speckit-specify Verwende requirements/intakes/active/Lastenheft_CLR_Assembly.md und alle zugehörigen Voraussetzungen. Nur Spezifikation. Keine Implementierung, Commits oder Remote-Aktionen.
```

### Autonomous
<!-- spec-kit-command-id: speckit.autonomous -->
```text
$speckit-autonomous Bearbeite genau requirements/intakes/active/Lastenheft_CLR_Assembly.md im Modus LocalImplementation unter Beachtung aller Abhängigkeiten und Abnahmeregeln. Keine Veröffentlichung, Remote-Aktion, Umgehung, Geheimnisse oder Folgefeatures.
```
<!-- intake-authoring:end -->
