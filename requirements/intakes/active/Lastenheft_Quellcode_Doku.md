<!-- intake-authoring:begin -->
# TP3-16 · Rechenwege im Quellcode erklären / Explain calculations in code

[Begriffe und Lieferbedingungen / Terms and delivery conditions](../../roadmap.md) · Compiler, VM und IDE / Compiler, VM and IDE

Für Auszubildende ab Jahr 1 genügt eine einfache Rechnung. Der erste Schritt ist die Prüfung der Vorgänger. Die neue Paketgrenze erweitert den bisherigen Prüfumfang.
Voraussetzung für die Umsetzung / Required before implementation: [RPN_Hardware_And_Emulator_Reference_Tests](../active/Lastenheft_RPN_Hardware_And_Emulator_Reference_Tests.md).

*First-year learners need only basic arithmetic. Check predecessors first. The new package boundary expands previous checks.*

## Auftrag und Grenzen / Scope and limits

**TP3-16-FR** · Erweitere die XML- und Warum-Kommentare auf Float64, Moduswahl, Stapel und Paketgrenzen. Erläutere den Weg vom Token zur Anweisung.

*Extend XML and rationale comments to Float64, mode selection, stacks and package boundaries. Trace a token to an instruction.*

Ausgenommen sind weitere Arbeiten am Thema „Verhaltensänderungen“. / *Excluded here: Behaviour changes.*

## Übung und Abnahme / Exercise and acceptance

**TP3-16-AC** · Verfolge 7 / 2 in beiden Profilen und prüfe die Erklärung im Quelltext und in DocFX mit axe und lynx.

*Follow 7 / 2 in both profiles and verify source and DocFX explanations with axe and lynx.*

```mermaid
flowchart LR
  P["TP2-15"] --> S["Rechenwege im Quellcode erklären / Explain calculations in code"]
  S --> T["TP3-16-AC · Vergleich / Check"]
```

Nach den oben genannten Voraussetzungen folgt „Rechenwege im Quellcode erklären“. Vergleiche anschließend Soll und Ist in TP3-16-AC und halte Abweichungen offen.

*Once the listed prerequisites hold, complete “Explain calculations in code”. Compare expected and actual results in TP3-16-AC and keep differences open.*

## Nachweis / Evidence

**Mac-first · 2026-12-13** — Verbindlich ist macOS auf Apple Silicon mit .NET 11 und C# 15. Rider ist primär, VS Code optional. Windows, WSL2/Ubuntu und Linux sind optionale Kompatibilitätsprüfungen. Fehlende oder fehlgeschlagene Läufe dokumentieren. Sicherheits-, Integritäts- und Lieferkettenprüfungen bleiben unabhängig vom Runner Pflicht.

*Require macOS on Apple Silicon with .NET 11 and C# 15. Prefer Rider. VS Code is optional. Windows, WSL2/Ubuntu and Linux compatibility checks are optional. Report missing or failed runs. Security, integrity and supply-chain checks remain mandatory on any runner.*

Liefere den betroffenen Entwurf, Testfälle und eine zweisprachige Erklärung mit Revision, Eingabe, Soll, Ist und Grenze des Nachweises. Prüfe fehlerhafte Eingaben und Abbruch ohne Datenverlust. Keine privaten Daten in Beispielen oder Protokollen. Nutze den [Prüfrahmen](../../consolidation.md) einschließlich Sicherheits- und Barrierefreiheitsregeln. Das Manifest entscheidet über den Status.

*Deliver the affected design, tests and a bilingual explanation with revision, input, expected and actual results and evidence limits. Check invalid input and cancellation without data loss. Keep private data out of examples and logs. Apply the linked security and accessibility checks. The manifest determines status.*

## Fortgeltende Details / Retained details

**Aktualisiert:** 2026-06-05
**Betrifft:** `src/Pl0.Core/`, `src/Pl0.Vm/`, `src/Pl0.Cli/`, `src/Pl0.Ide/`, relevante Test-Helfer in `tests/` und betroffene Evidence-/Guide-Oberflaechen.

## 1. Ziel / Goal

Deutsch:
TinyPl0 ist ein didaktischer PL/0-Compiler und eine VM fuer Auszubildende. XML-Kommentare bleiben die primaere API- und DocFX-Erklaerung. Dieses Lastenheft ergaenzt gezielt Code-nahe Kommentare dort, wo Lernende oder Maintainer sonst nur sehen, dass ein Compiler-, VM-, IDE- oder Testablauf funktioniert, aber nicht warum er so gebaut wurde.

English:
TinyPl0 is a didactic PL/0 compiler and VM for trainees. XML comments remain the primary API and DocFX explanation. This requirements document adds focused code-near comments where learners or maintainers would otherwise see that a compiler, VM, IDE, or test flow works, but not why it is built that way.

## 2. Scope

In Scope:
- Compiler-Pipeline: Lexer, Parser, Symboltabelle, Codegenerator, Diagnose-Sammlung;
- VM- und P-Code-Flows: Stack, Spruenge, historische Mnemonics, Fehlergrenzen;
- CLI-/IDE-Bruecken, wenn sie Lernpfade oder Debugging-Verhalten erklaeren;
- Test-Helfer, die rote/gruene TDD- oder Proof-Pfade fuer Auszubildende sichtbar machen;
- vorhandene Kommentare, die im geprueften Bereich veraltet, trivial oder irrefuehrend sind.

Out of Scope:
- keine Verhaltensaenderung am Runtime-Code;
- keine neue Compiler-, VM- oder IDE-Funktion;
- keine flaechenhafte Kommentierung jeder Methode;
- keine DocFX-Regeneration, solange nur `//`- oder `/* */`-Kommentare ohne XML-Kommentar- oder API-Aenderung betroffen sind.

## 3. Kommentar-Intensitaet

- Datei-/Modulkommentar: 1 bis 3 Zeilen, wenn eine fachlich gepflegte Datei noch keinen sinnvollen Einstieg hat.
- Block- oder Inline-Kommentar: 1 bis 3 Zeilen vor nicht-trivialer Logik.
- Mehrzeilig nur bei komplexen Compiler-/VM-/IDE-Flows, historischen Abweichungen, Sicherheits-/A11Y-Randbedingungen oder Test-Proof-Pfaden.
- Keine Kommentare, die nur Namen, Operatoren oder offensichtliche Zuweisungen wiederholen.
- German-first/English-second und CEFR-B2 fuer didaktische Erklaerbloecke; technische Lizenz-, Marker- oder Generatorzeilen bleiben unveraendert.

## 4. Review-Modell

Jede gepruefte Datei oder jeder Flow-Bereich erhaelt in der Feature-Evidence eine Entscheidung:

- `CommentAdequate`: vorhandene Kommentare reichen.
- `CommentNeeded`: nicht-triviale Logik braucht eine kurze didaktische Erklaerung.
- `NoCommentNeeded`: Code ist selbsterklaerend; ein Kommentar waere Rauschen.
- `UpdateExistingComment`: vorhandener Kommentar ist veraltet oder zu ungenau.
- `FollowUpHardening`: beim Review wurde ein echtes Code-, Test- oder Architekturproblem sichtbar, das nicht in diesen Kommentar-Lauf gehoert.

## 5. Akzeptanzkriterien

- Eine Feature-Evidence-Datei dokumentiert gepruefte Dateien oder Flow-Bereiche, Entscheidung, Kommentarbedarf, Aenderung und Follow-up-Grenzen.
- Kommentare erklaeren Warum, Trade-off, Randbedingung, historische Abweichung oder Proof-Grenze.
- Triviale Kommentare werden nicht neu eingefuehrt.
- Veraltete Kommentare in geprueften Bereichen werden aktualisiert oder entfernt.
- Agent-Guidance haelt die Regel fuer kuenftige neue oder geaenderte nicht-triviale Logik fest.
- Wenn XML-Kommentare oder API-Signaturen beruehrt werden, gilt der normale DocFX-/A11Y-Nachweispfad.

<!-- intake-authoring:prompts -->
## Getrennte Folgeaufträge / Separate follow-up requests

Spec Kit führt von der Anforderung zur Spezifikation. Wähle erst nach Prüfung der Reihenfolge und eigenem Auftrag eine Alternative. Specify beschreibt das Feature. Autonomous bearbeitet genau dieses Feature lokal.

*Spec Kit turns a requirement into a specification. Check order and obtain a separate request before choosing. Specify describes the feature. Autonomous handles that single feature locally.*

### Specify
<!-- spec-kit-command-id: speckit.specify -->
```text
$speckit-specify Verwende requirements/intakes/active/Lastenheft_Quellcode_Doku.md und alle zugehörigen Voraussetzungen. Nur Spezifikation. Keine Implementierung, Commits oder Remote-Aktionen.
```

### Autonomous
<!-- spec-kit-command-id: speckit.autonomous -->
```text
$speckit-autonomous Bearbeite genau requirements/intakes/active/Lastenheft_Quellcode_Doku.md im Modus LocalImplementation unter Beachtung aller Abhängigkeiten und Abnahmeregeln. Keine Veröffentlichung, Remote-Aktion, Umgehung, Geheimnisse oder Folgefeatures.
```
<!-- intake-authoring:end -->
