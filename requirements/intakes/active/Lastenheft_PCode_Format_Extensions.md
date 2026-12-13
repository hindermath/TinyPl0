<!-- intake-authoring:begin -->
# TP1-03 · P-Code eindeutig laden / Load unambiguous P-code

[Begriffe und Lieferbedingungen / Terms and delivery conditions](../../roadmap.md) · Compiler, VM und IDE / Compiler, VM and IDE

Für Auszubildende ab Jahr 1 genügt eine einfache Rechnung. Der erste Schritt ist die Prüfung der Vorgänger. Die bisherige VM arbeitet mit ganzen Zahlen.
Voraussetzung für die Umsetzung / Required before implementation: [VM_Numeric_Architecture](../archive/Lastenheft_VM_Numeric_Architecture.008-vm-numeric-architecture.md).

*First-year learners need only basic arithmetic. Check predecessors first. The existing VM uses integers.*

## Auftrag und Grenzen / Scope and limits

P-Code ist die Befehlsfolge für die virtuelle Maschine (VM). Die Formatversion
sagt dem Leser, wie die Datei aufgebaut ist. Das Zahlenmodell legt fest,
wie Zahlen dargestellt werden. Int32 steht für ganze Zahlen mit Vorzeichen
und 32 Bit. Float64 steht für binäre Gleitkommazahlen mit 64 Bit, etwa 3.75.
Eine Konstante ist ein fester Wert. Eine Adresse bezeichnet einen Platz im
Speicher oder ein Sprungziel. Ein Verweis zeigt auf einen Eintrag, etwa auf
eine gespeicherte Konstante.

P-code is a sequence of instructions for the virtual machine (VM). The format
version identifies the file layout. The numeric model defines how numbers
are represented. Int32 means signed 32-bit integers. Float64 means 64-bit
binary floating-point numbers such as 3.75. A constant is a fixed value.
An address identifies a memory slot or jump target. A reference points to
an entry such as a stored constant.

**TP1-03-FR**

1. Lies bisherige Dateien als Int32. Ein bisheriger Befehl hat ein ganzzahliges Argument.
2. Speichere Formatversion und Zahlenmodell im erweiterten Format.
3. Halte Float64-Konstanten und ganzzahlige Adressen getrennt.
4. Prüfe Größe, Verweise, Version und passendes Zahlenmodell vor dem ersten Befehl.

**English**

1. Read existing files as Int32. A legacy instruction has an integer argument.
2. Store the format version and numeric model in the extended format.
3. Keep Float64 constants separate from integer addresses.
4. Check size, references, version and numeric model compatibility before the first instruction.

Neue Rechenoperationen bleiben ausgeschlossen. / New arithmetic remains out of scope.

## Übung und Abnahme / Exercise and acceptance

**TP1-03-AC**

1. Lade eine bisherige Datei. Das Ergebnis ist dieselbe Befehlsfolge mit Int32.
2. Schreibe eine erweiterte Datei mit der Konstanten 3.75, einer Speicheradresse
   und einem Sprungziel. Lies sie erneut. Vergleiche Formatversion, Zahlenmodell,
   Konstantenwert, Zuordnung der Verweise und beide Adressen mit dem Original.
   Jeder Wert muss exakt übereinstimmen. Diese Übung prüft Speichern und Laden.
3. Prüfe getrennt eine ungültige Größe, einen ungültigen Verweis, eine unbekannte
   Version, abgeschnittene Daten und ein widersprechendes Zahlenmodell.
   Jeder Fall liefert Fehlercode und Fundstelle bei null ausgeführten VM-Befehlen.

**English**

1. Load a legacy file. Expect the same instruction sequence with Int32.
2. Write an extended file containing the constant 3.75, a memory address and
   a jump target. Read it back. Compare the version, numeric model, constant,
   reference targets and both addresses with the original. Every value must
   match exactly. This exercise tests saving and loading.
3. Separately test an invalid size, an invalid reference, an unknown version,
   truncated data and a conflicting numeric model. Each case must report
   an error code and location with zero VM instructions executed.

```mermaid
flowchart LR
  P["TP1-02"] --> S["P-Code eindeutig laden / Load unambiguous P-code"]
  S --> T["TP1-03-AC · Vergleich / Check"]
```

Nach den oben genannten Voraussetzungen folgt „P-Code eindeutig laden“. Vergleiche anschließend Soll und Ist in TP1-03-AC und halte Abweichungen offen.

*Once the listed prerequisites hold, complete “Load unambiguous P-code”. Compare expected and actual results in TP1-03-AC and keep differences open.*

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
$speckit-specify Verwende requirements/intakes/active/Lastenheft_PCode_Format_Extensions.md und alle zugehörigen Voraussetzungen. Nur Spezifikation. Keine Implementierung, Commits oder Remote-Aktionen.
```

### Autonomous
<!-- spec-kit-command-id: speckit.autonomous -->
```text
$speckit-autonomous Bearbeite genau requirements/intakes/active/Lastenheft_PCode_Format_Extensions.md im Modus LocalImplementation unter Beachtung aller Abhängigkeiten und Abnahmeregeln. Keine Veröffentlichung, Remote-Aktion, Umgehung, Geheimnisse oder Folgefeatures.
```
<!-- intake-authoring:end -->
