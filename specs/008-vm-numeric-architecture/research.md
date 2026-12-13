# TP1-02 · Befunde und Entscheidungen / Findings and decisions

## Rahmen erkennen / Recognising frames

[Pl0Parser](../../src/Pl0.Core/Pl0Parser.cs#L281) beginnt mit drei Plätzen und reserviert sie mit `Int`. Die [Sitzung](../../src/Pl0.Vm/VmExecutionSession.cs) startet mit B = 1, T = 0. `Cal` setzt drei Plätze oberhalb von T, ohne T anzuheben. Deshalb aktive Bereiche ausdrücklich markieren. Eine Sperre nach B, T oder Befehlsargument allein würde gültige Daten sperren oder einen Zugriff über eine andere Basis übersehen.

The parser starts with three slots and reserves them with `Int`. The session starts at B = 1, T = 0. `Cal` sets three slots above T without raising T. Mark active ranges explicitly. A rule based only on B, T or the instruction argument would block valid data or miss an access through a different base.

## Zugriffe planen / Planning access

[ADR 0002](../../docs/architecture/adr/0002-shared-vm-execution-session.md) hält beide Betriebsarten in einem Decoder. Heute erhöht `TryPush` T vor der Prüfung der Ladequelle oder Eingabe. `Sto` schreibt vor dem Protokoll. Alle Plätze zuerst prüfen und erst nach erfolgreicher Ein-/Ausgabe ändern. Eine alte Fehlerkopie allein verhindert weder Schreibzugriff noch Eingabeabruf. Ein Typkennzeichen erhält `double` ohne Umwandlung. Ein zweiter Decoder könnte bei Fehlern abweichen.

ADR 0002 keeps one decoder for both modes. Today `TryPush` advances T before checking the load source or reading input. `Sto` writes before tracing. Check all slots first and commit only after successful I/O. An earlier error snapshot alone cannot prevent writes or input calls. A type tag preserves the double without conversion. A second decoder could differ on faults.

## Vergleich sichern / Preserving the reference

[CatalogCasesTests](../../tests/Pl0.Tests/CatalogCasesTests.cs) prüft keinen vollständigen Endzustand. Vor Änderung der VM die 21 ausführbaren Fälle am Ausgangsstand mit denselben Optionen erfassen. Zwei neue Ausführungswege können denselben Fehler teilen. In `VmExecutionBoundaryTests`, `SteppableVirtualMachineTests`, `VmExecutionKernelCoverageTests` und `VirtualMachineParityTests` frühe Sperre samt lokalisierter Meldung prüfen. Den [Protokollfehler](../../tests/Pl0.Tests/VirtualMachineResourceBoundaryTests.cs#L29) mit `Int 0 4`, `Lit 0 7`, `Sto 0 3` getrennt erhalten.

Catalog tests lack full final states. Capture the 21 runnable cases on the original VM with matching options before changes. Both new execution paths could share a fault. Check early rejection and localised messages in the four named suites. Keep the trace failure separate using the three instructions above, with valid slot 4 and source 5.
