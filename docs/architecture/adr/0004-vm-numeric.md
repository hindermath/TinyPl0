# ADR 0004 · VM-Datenplätze / VM data slots

TP1-02 · 2026-12-13 · Umgesetzt / Implemented

`Run` und `Step` nutzen den Decoder aus [ADR 0002](0002-shared-vm-execution-session.md).
Ein Platz trägt Wert, Typ und Rolle. Ein eigener Aufrufstapel hält die erwarteten
Rückwege fest. So unterscheidet die VM einen Aufruf an Basis 1 vom Hauptprogramm.
Beim Laden und Speichern wandert der ganze Datenwert. Nur der interne Testadapter
liest und schreibt 3,75 als `double`. Öffentliche Ganzzahlaufrufe und Dateien bleiben gleich.

Die direkte Rollenprüfung kostet je Platz konstante Zeit. Stapel und Kopien wachsen
linear mit der Stapelgrenze. Ein Platz braucht mehr Speicher als eine Ganzzahl.
Darum kopiert die VM den Stapel für sichtbare Schritte und das Endergebnis.
Der Gesamtlauf teilt intern den Stapel bis zum Ende. Das setzt voraus, dass Fehler
vor der Änderung erkannt werden. Bei jedem neuen Befehl [Zugriffe](../../security/adr/0003-frame-integrity.md)
und Speicherverbrauch erneut testen.

`Run` and `Step` share the decoder from ADR 0002. A slot carries value, type and
role. A separate call stack records expected returns, distinguishing a call at
base 1 from main. Loads and stores transfer the entire data value. Only internal
test I/O carries 3.75 as a double. Public integer calls and files stay unchanged.

Direct role checks take constant time per slot. Stack and copies grow linearly
with capacity. Each slot costs more memory than an integer. The VM copies the
stack for visible steps and the final result. Batch mode shares it internally
until completion. This depends on detecting faults before mutation. Retest
access and memory use with each new instruction.
