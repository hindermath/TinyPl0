# Sicherheits-Qualitätsszenarien / Security Quality Scenarios

## Feature 006 / Feature 006

| ID | Stimulus | Reaktion / Response | Maß / Measure |
|---|---|---|---|
| SQS-006-1 | P-Code mit fremdem Opcode oder Ziel | vor Allokation terminal | null Dispatches, InvalidProgram |
| SQS-006-2 | Cancellation an Grenze | kein weiterer Seiteneffekt | Zähler und I/O bleiben stabil |
| SQS-006-3 | Host-I/O wirft mit internem Text | sichere Diagnose | kein fremder Text oder Stacktrace |
| SQS-006-4 | nur eine Paket-ID öffentlich | Veröffentlichung blockiert | kein Push und sichtbarer Fehler |
| SQS-006-5 | saubere Consumer-Maschine | Restore, Run und Step | drei OS, gleiche SemVer |
| SQS-006-6 | P-Code dividiert `Int32.MinValue` durch `-1` | kontrollierter Rechenfehler ohne Zustandsmutation | Diagnose 212, Batch-/Step-Parität, kein CLR-Ausbruch |
| SQS-006-7 | P-Code beschädigt dynamischen Link im Nicht-Root-Aufrufrahmen | kontrollierter Stackfehler vor Registermutation | Diagnose 99, Batch-/Step-/Serializer-Parität, kein CLR-Ausbruch |

*English: These scenarios cover malformed P-Code, boundary cancellation, host
I/O disclosure, controlled signed-division overflow without state mutation,
controlled non-root return-frame corruption without state mutation, partial
publication, and clean three-platform consumption.*

**Feature**: `004-secure-development-hardening`
**Methode / Method**: iSAQB CPSA-F quality scenarios, arc42
**Stand / Date**: 2026-08-30

| ID | Quelle und Auslöser / Source and stimulus | Umgebung / Environment | Reaktion / Response | Messwert / Measure |
|---|---|---|---|---|
| QS-01 | PL/0/P-Code erzeugt Endlosschleife | Batch und Step | vor `N+1` terminale Budgetdiagnose | genau `N`, Default `1_000_000`, gleiche Codes |
| QS-02 | Budget `0/-1` | Initialisierung | Diagnose vor Zustand/Allokation | keine Ausführung und keine Exception |
| QS-03 | Stack `<3` oder `>1_000_000` | Initialisierung | stabile Stackdiagnose | keine Addition `StackSize+1`, keine Allokation |
| QS-04 | beschädigtes P-Code/Pointer | VM-Lauf | kontrollierter Fehler | keine interne Exception an Nutzer |
| QS-05 | Pfad/Datei unlesbar | CLI oder IDE | Ursache plus nächste Aktion | kein Stack-Trace, kein Datenverlust |
| QS-06 | Traversal/unerwartete Methode | Loopback-HTTP | sicher ablehnen | ASVS-L1 Applicable IDs erfüllt; High=0 |
| QS-07 | Dependency mit Critical/High-CVE | Restore/Review | Delivery blockieren | Scan-Exit/Evidence und Owner vorhanden |
| QS-08 | veröffentlichbarer Kandidat | Pages/Release | SBOM+Hash+Pin binden | genau ein Kandidatenhash, truthful VEX/SLSA |
| QS-09 | Vulnerability report | öffentliches Repo | sicherer auffindbarer CVD-Pfad | RFC-9116-Felder und Reaktionsziele |
| QS-10 | geänderte API-Seite | DocFX | axe und Textbrowser bestehen | 0 Critical/Serious; verständliche lynx-Reihenfolge |
| QS-11 | Build-/Testfehler | lokaler serialisierter Writer | sicher stoppen | kein falscher Pass, Version bleibt nachvollziehbar |
| QS-12 | Recovery nach VM-Fehler | neuer Lauf | neuer isolierter Zustand | keine Diagnoseverdopplung im alten Step-State |
| QS-13 | PL/0-Quelle überschreitet Syntax- oder Blocktiefe | Compiler, direkter Parser, CLI oder IDE | kontrollierter Abbruch vor weiterem rekursivem Abstieg | Tiefe 10 akzeptiert; Tiefe 11 genau einmal E36 beziehungsweise E32; 10.000 Klammern ohne Hostausbruch |

## Nicht anwendbar / Not applicable

Konten, Authentifizierung, Rollen, Produktkryptografie, personenbezogene Daten
und Cloud-Runtime existieren nicht. Trigger: Einführung einer dieser Flächen.
Die Szenarien sind interne Abnahmeevidence und keine Zertifizierung.

## TP1-02 · VM

SQS-008-1 · Ein Host startet in beiden Modi mit Protokoll die Folge `Int 0 3`, `Lit 0 7`, `Sto 0 2`. Bei P=2 und Zähler 3 genau eine Diagnose 99 erwarten. B=1 und T=4, unveränderte Plätze, null Ein- und Ausgaben. `FirstProtectedStore` wiederholt den Fehlerschritt.

SQS-008-1 · A host runs the sequence above in both modes with tracing. Expect one diagnostic 99 at P=2 and count 3. B=1 and T=4, unchanged slots and zero I/O. `FirstProtectedStore` repeats the failed step.

[Rahmenschutz / Frame protection](adr/0003-frame-integrity.md)

## TP1-03 · P-Code · 2026-12-13

1. SQS-009-1 · Ein lokaler Aufrufer lädt fünf einzeln beschädigte Kopien
   der 68-Byte-Datei. `FiveIndependentFaults` erwartet der Reihe nach
   `PC_SIZE@6`, `PC_REF@46`, `PC_VERSION@4`, `PC_EOF@67`, `PC_MODEL@50`.
   Kein Dokument, null VM-Schritte.
2. SQS-009-2 · Ein Schreiber bricht nach Teildaten ab oder meldet einen
   Schreibfehler. `InterruptedWriterCleansOnlyItsOwnFile` erwartet null
   geänderte Zielbytes, unveränderte Einstellungen und keine neue Datei.

1. A local caller loads five separately damaged copies. Expect the five
   listed codes and zero-based offsets in order, no document and no VM steps.
2. A writer cancels or fails after partial output. Expect zero changed target
   bytes, unchanged settings and no new file.

[Dateischutz / File protection](adr/0004-pcode-format.md)
