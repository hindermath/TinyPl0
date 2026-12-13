<!-- intake-authoring:begin -->
# TP1-02 · Adressen von Rechenwerten trennen / Separate addresses and operands

[Begriffe und Lieferbedingungen / Terms and delivery conditions](../../roadmap.md) · Compiler, VM und IDE / Compiler, VM and IDE

Für Auszubildende ab Jahr 1 genügt eine einfache Rechnung. Der erste Schritt ist die Prüfung der Vorgänger. Die bisherige VM arbeitet mit ganzen Zahlen.
Voraussetzung für die Umsetzung / Required before implementation: [Constitution_Extensions](../archive/Lastenheft_Constitution_Extensions.007-constitution-extensions.md).

*First-year learners need only basic arithmetic. Check predecessors first. The existing VM uses integers.*

## Auftrag und Grenzen / Scope and limits

Die virtuelle Maschine (VM) nutzt einen Stapel (Stack) aus ganzen Zahlen (`int`). Ein Aufrufrahmen ist der Bereich eines Prozeduraufrufs im Stapel. Seine Steuerplätze enthalten Verweise auf andere Rahmen und die Rücksprungadresse. P bezeichnet den nächsten Befehl, B den Rahmenanfang und T die Stapelspitze.

**TP1-02-FR**

1. Trenne den Zugriff auf Rechenwerte vom Zugriff auf Steuerplätze. Nur die Aufrufverwaltung darf Steuerplätze ändern.
2. Ermögliche typisierte Ein- und Ausgabe. Dabei bleibt neben dem Wert auch sein Zahlentyp erhalten.
3. Der Debugger zeigt eine unveränderliche Kopie eines Zustands. Spätere Schritte und Änderungen an ausgelesenen Kopien dürfen diesen Zustand nicht verändern.
4. Erhalte die bisherigen öffentlichen Ganzzahlaufrufe und ihr Verhalten für gültige Programme.

`3.75` dient ausschließlich als typisierter Testwert. Dateiformat (TP1-03), Gleitkommarechnung (TP1-04) und neue Zahlenschreibweisen im Quelltext (TP1-05) bleiben ausgeschlossen.

The virtual machine (VM) uses a stack of integers (`int`). A call frame is the stack area for one procedure call. Its control slots hold links to other frames and the return address. P points to the next instruction, B to the frame base and T to the top of the stack.

1. Separate data access from control access. Only call management may change control slots.
2. Support typed input and output, preserving both the value and its numeric type.
3. The debugger shows an immutable copy of a state. Later steps and changes to returned copies must leave this snapshot unchanged.
4. Preserve existing public integer calls and their behavior for valid programs.

Use `3.75` only as a typed test value. File formats (TP1-03), floating-point arithmetic (TP1-04) and new source literals (TP1-05) are out of scope.

## Übung und Abnahme / Exercise and acceptance

**TP1-02-AC**

1. Verfolge zwei verschachtelte Aufrufe. Gib `3.75` als `double` (Gleitkommazahl) über die Testschnittstelle ein und unverändert als `double` aus. Rücksprungadressen, P, B und T bleiben ganzzahlig. Nach jeder Rückkehr stimmen Fortsetzung, Rahmen und Stapelhöhe mit dem erwarteten Aufrufer überein.
2. Versuche, jeden Steuerplatz im eigenen und im erreichbaren äußeren Rahmen als Datenziel zu beschreiben. Erwarte eine Diagnose vor dem Schreiben. Vergleiche Steuerdaten, Rechenwerte, B, T und Ausgabe vor und nach dem Zugriff. Sie bleiben gleich. Unterscheide das Holen des Befehls von der Speicheroperation.
3. Sichere eine Debuggerkopie. Verändere einen ausgelesenen Stapel und führe einen weiteren Schritt aus. Die gesicherte Kopie bleibt gleich und die externe Änderung erreicht die VM nicht.
4. Prüfe die bisherigen Ganzzahlaufrufe mit unverändertem Aufrufer sowie alle 41 Katalogfälle. Vergleiche Ausgabe, Diagnosen und Endzustand mit den bisherigen Erwartungen.

1. Trace two nested calls. Feed `3.75` as a `double` (floating-point value) through the test interface and receive the same value and type. Return addresses, P, B and T stay integral. Each return restores the expected caller continuation, frame and stack height.
2. Try a data write to each control slot in the current and reachable outer frame. Expect a diagnostic before writing. Compare control data, values, B, T and output before and after the access. They stay unchanged. Distinguish instruction fetch from memory access.
3. Capture a debugger snapshot. Modify a returned stack and advance one step. The snapshot stays unchanged and the external edit does not reach the VM.
4. Exercise existing integer APIs with an unchanged caller and run all 41 catalog cases. Compare output, diagnostics and final state against existing expectations.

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
