<!-- intake-authoring:begin -->
# TP3-20 · Compileroptionen abstimmen / Align compiler options

[Begriffe und Lieferbedingungen / Terms and delivery conditions](../../roadmap.md) · Compiler, VM und IDE / Compiler, VM and IDE

Für Auszubildende ab Jahr 1 genügt eine einfache Rechnung. Der erste Schritt ist die Prüfung der Vorgänger. Die neue Paketgrenze erweitert den bisherigen Prüfumfang.
Voraussetzung für die Umsetzung / Required before implementation: [A11Y_IDE](../active/Lastenheft_A11Y_IDE.md).

*First-year learners need only basic arithmetic. Check predecessors first. The new package boundary expands previous checks.*

## Auftrag und Grenzen / Scope and limits

**TP3-20-FR** · Gleiche --numeric, --notation, Dialekt, Grenzen und Diagnosen mit API und IDE ab. Reserviere --opt und --clr bis zur TP5-Entscheidung.

*Align --numeric, --notation, dialect, limits and diagnostics with the API and IDE. Reserve --opt and --clr until TP5 approval.*

Ausgenommen sind weitere Arbeiten am Thema „Implementierung der TP5-Schalter“. / *Excluded here: Implementing TP5 flags.*

## Übung und Abnahme / Exercise and acceptance

**TP3-20-AC** · Vergleiche CLI und IDE für 3 4 +. Ein unbekannter Modus liefert einen Fehler ohne Ausgabedatei. Prüfe für `--maxadr` in CLI und IDE die Grenzen 127 und 32767. Beide Werte sind gültig. Bei 126 und 32768 muss die Eingabe mit Hinweis auf den zulässigen Bereich scheitern. Ohne eigene Angabe gilt 2047.

*Compare CLI and IDE for 3 4 +. An unknown mode fails without output. Check `--maxadr` in the CLI and IDE. Accept 127 and 32767. Reject 126 and 32768 with a message stating the valid range. Use 2047 by default.*

```mermaid
flowchart LR
  P["TP3-19"] --> S["Compileroptionen abstimmen / Align compiler options"]
  S --> T["TP3-20-AC · Vergleich / Check"]
```

Nach den oben genannten Voraussetzungen folgt „Compileroptionen abstimmen“. Vergleiche anschließend Soll und Ist in TP3-20-AC und halte Abweichungen offen.

*Once the listed prerequisites hold, complete “Align compiler options”. Compare expected and actual results in TP3-20-AC and keep differences open.*

## Nachweis / Evidence

**Mac-first · 2026-12-13** — Verbindlich ist macOS auf Apple Silicon mit .NET 11 und C# 15. Rider ist primär, VS Code optional. Windows, WSL2/Ubuntu und Linux sind optionale Kompatibilitätsprüfungen. Fehlende oder fehlgeschlagene Läufe dokumentieren. Sicherheits-, Integritäts- und Lieferkettenprüfungen bleiben unabhängig vom Runner Pflicht.

*Require macOS on Apple Silicon with .NET 11 and C# 15. Prefer Rider. VS Code is optional. Windows, WSL2/Ubuntu and Linux compatibility checks are optional. Report missing or failed runs. Security, integrity and supply-chain checks remain mandatory on any runner.*

Liefere den betroffenen Entwurf, Testfälle und eine zweisprachige Erklärung mit Revision, Eingabe, Soll, Ist und Grenze des Nachweises. Prüfe fehlerhafte Eingaben und Abbruch ohne Datenverlust. Keine privaten Daten in Beispielen oder Protokollen. Nutze den [Prüfrahmen](../../consolidation.md) einschließlich Sicherheits- und Barrierefreiheitsregeln. Das Manifest entscheidet über den Status.

*Deliver the affected design, tests and a bilingual explanation with revision, input, expected and actual results and evidence limits. Check invalid input and cancellation without data loss. Keep private data out of examples and logs. Apply the linked security and accessibility checks. The manifest determines status.*

## Fortgeltende Details / Retained details

## Beschreibung
In diesem Abschnitt werden die Compiler-Optionen beschrieben, die als weitere Parameter übergeben werden können. Diese Optionen können zur Steuerung des Compilierens und der Ausführung des Programms verwendet werden.


## Verfügbare neue Parameter/Switches
Für jeden Switch der Tabelle soll einen einzelnen Implementierungsabschnitt/-phase enthalten, in dem detailiert vorgeschlagen wird, wie dieser umgesetzt werden soll.

| Parameter/Switch | Standard | Maximal | Beschreibung                                                                                                                 |
|:-----------------|:--------:|:-------:|------------------------------------------------------------------------------------------------------------------------------|
| `--symtable`     |          |         | Gibt die Symboltabelle während des Compiliervorgangs aus.                                                                    |
| `--tracelog`     |          |         | Erzeugt ein Trace-Log der Tokenisierung (Scanner).                                                                           |
| `--ast`          |          |         | Zeigt den generierten Abstrakten Syntaxbaum (AST) an.                                                                        |
| `--dialect`      | Extended | Classic | Ausgewählter Sprachdialekt (Standard: Extended).                                                                             |
| `--maxlvl`       |    3     |    8    | Maximale Schachtelungstiefe von Blöcken (Standard: 3). (Maximal: 8)                                                          |
| `--maxadr`       |   2047   |  32767  | Obergrenze für ganzzahlige Literale. CLI und IDE erlauben Einstellungen von 127 bis 32767 einschließlich. |
| `--maxidentlen`  |    10    |   32    | Maximale Länge von Bezeichnern (Standard: 10). (Maximal: 32)                                                                 |
| `--maxnumdigits` |    14    |   20    | Maximale Anzahl an Ziffern in numerischen Literalen (Standard: 14). (Maximal: 20)                                            |
| `--maxsymcnt`    |   100    |   512   | Maximale Anzahl an Symbolen in der Tabelle (Standard: 100). (Maximal: 512)                                                   |
| `--maxcodelen`   |   200    |  8192   | Maximale Anzahl an generierten Befehlen (Standard: 200).                                                                     |

### Implementierungsphasen der Standard-Switches

#### Phase: Debugging & Visualisierung (`--symtable`, `--tracelog`, `--ast`)
* **`--symtable`**: Nach dem Parsing-Vorgang wird der Inhalt der internen Symboltabelle formatiert auf der Konsole ausgegeben (Name, Typ, Level, Adresse).
* **`--tracelog`**: Der Scanner wird so erweitert, dass jedes erkannte Token (Typ und Wert) sofort nach der Identifikation protokolliert wird.
* **`--ast`**: Implementierung einer Tree-Traversal Logik, die den erzeugten AST in einer hierarchischen Textform oder als JSON-Struktur darstellt.

#### Nur als Verweis auf TP5 / TP5 reference only · Code-Generierung (`--clr`)
* Integration eines neuen Backends, das statt des PL/0-Zwischencodes direkt CIL (Common Intermediate Language) erzeugt.
* Nutzung von `System.Reflection.Emit` zur Erstellung der `.dll`.

#### Phase: Sprach-Konfiguration (`--dialect`)
* Classic unterstützt if und while. Extended ergänzt ? und !.

#### Phase: Kapazitäts-Limits (`--max...`)
* Die fest kodierten Konstanten im Compiler werden durch eine zentrale `Config`-Klasse ersetzt, die initial mit den Standardwerten geladen und durch die Kommandozeilenparameter überschrieben wird. Bei Überschreitung der Maximalwerte erfolgt ein Abbruch mit Fehlermeldung.

### Reservierte Schalter für TP5 / Reserved TP5 switches
Diese Switches und Ihre Ausgestaltung sind für die Optimierung des Compilers und die Steuerung der Optimierungsabläufe gedacht. Sie ermöglichen die Aktivierung oder Deaktivierung von verschiedenen Optimierungstechniken und stellen eine flexibele Möglichkeit zur Steuerung der Compiler-Optimierung bereit.
Diese werden in einem separaten Arbeitsschritt unabhängig von den in der oberen Tabelle beschriebenen Switches umgesetzt.

| Switch            | Bedeutung                       | Hinweis/Beispiel                                     | Verweis                                     |
|:------------------|:--------------------------------|:-----------------------------------------------------|:--------------------------------------------|
| `--opt=fold`      | Constant Folding                | z. B. konstante Ausdrücke zur Compile-Zeit auswerten | Details siehe requirements/intakes/active/Lastenheft_PL0_Optimierung.md |
| `--opt=dce`       | Dead Code Elimination           | nicht erreichbaren/wirkungslosen Code entfernen      | Details siehe requirements/intakes/active/Lastenheft_PL0_Optimierung.md |
| `--opt=alg`       | Algebraische Vereinfachungen    | z. B. `x + 0`, `x * 1` vereinfachen                  | Details siehe requirements/intakes/active/Lastenheft_PL0_Optimierung.md |
| `--opt=reg`       | Register-Optimierung            | effizientere Nutzung der (virtuellen) Register       | Details siehe requirements/intakes/active/Lastenheft_PL0_Optimierung.md |
| `--opt=all`       | alle Optimierungen aktivieren   | Sammelschalter                                       | Details siehe requirements/intakes/active/Lastenheft_PL0_Optimierung.md |
| `--no-opt`        | alle Optimierungen deaktivieren | überschreibt ggf. gesetzte `--opt=...`               | Details siehe requirements/intakes/active/Lastenheft_PL0_Optimierung.md |
| `--no-opt=<name>` | eine Optimierung deaktivieren   | z. B. `--no-opt=fold`                                | Details siehe requirements/intakes/active/Lastenheft_PL0_Optimierung.md |

---

*Document symbol tables, token traces, syntax trees, dialect and capacity limits separately. The CLI and IDE accept integer literal limits from 127 through 32767 inclusive. The default is 2047. Classic includes if and while. Extended adds ? and !. Reserve CLR and optimization flags for TP5.*

<!-- intake-authoring:prompts -->
## Getrennte Folgeaufträge / Separate follow-up requests

Spec Kit führt von der Anforderung zur Spezifikation. Wähle erst nach Prüfung der Reihenfolge und eigenem Auftrag eine Alternative. Specify beschreibt das Feature. Autonomous bearbeitet genau dieses Feature lokal.

*Spec Kit turns a requirement into a specification. Check order and obtain a separate request before choosing. Specify describes the feature. Autonomous handles that single feature locally.*

### Specify
<!-- spec-kit-command-id: speckit.specify -->
```text
$speckit-specify Verwende requirements/intakes/active/Lastenheft_Options_Als_Parameter.md und alle zugehörigen Voraussetzungen. Nur Spezifikation. Keine Implementierung, Commits oder Remote-Aktionen.
```

### Autonomous
<!-- spec-kit-command-id: speckit.autonomous -->
```text
$speckit-autonomous Bearbeite genau requirements/intakes/active/Lastenheft_Options_Als_Parameter.md im Modus LocalImplementation unter Beachtung aller Abhängigkeiten und Abnahmeregeln. Keine Veröffentlichung, Remote-Aktion, Umgehung, Geheimnisse oder Folgefeatures.
```
<!-- intake-authoring:end -->
