# S-ADR 0003 · Sichere Rückkehr / Safe return

TP1-02 · AC2 · 2026-12-13 · Umgesetzt / Implemented

Handgeschriebener P-Code kann mit verschiedenen Adressen denselben Platz treffen.
Die VM übernimmt jeden geprüften Befehl einmal. Sie löst Verweise auf, berechnet
Adressen mit 64 Bit und prüft Grenzen sowie Rollen vor jedem Datenzugriff.
Auch ein verschachteltes `Cal` muss drei freie Plätze finden. Nur die
Aufrufverwaltung setzt Steuerdaten. Sie prüft bei Rückkehr die gespeicherten
Verweise und die Fortsetzung gegen den Aufrufstapel. Bei Fehler bleibt der Rahmen aktiv.

[NIST SSDF und CWE Top 25](../security-checklist.md) betreffen hier Eingabeprüfung,
Überlauf und unzulässigen Zugriff. `VmFrameAccessTests` prüft beide Betriebsarten.
Der Host bleibt für eigene externe Wirkungen verantwortlich. Bei neuen Befehlen,
Datentypen oder Ein-/Ausgabewegen die [Tests](../../../specs/008-vm-numeric-architecture/evidence.md) erweitern.

Handwritten P-code can reach one slot through different addresses. The VM keeps
each checked instruction once. It resolves links, calculates addresses in 64 bits
and checks bounds and roles before data access. Even nested calls need three free
slots. Only call management sets control data. On return it checks stored links
and the continuation against the call stack. A fault leaves the frame active.

NIST SSDF and CWE Top 25 cover validation, overflow and invalid access here.
The frame tests cover both modes. Hosts remain responsible for their external
effects. Extend tests when adding instructions, data types or I/O paths.
