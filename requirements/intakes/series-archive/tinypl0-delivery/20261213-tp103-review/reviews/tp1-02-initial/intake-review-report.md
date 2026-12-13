# TP1-02 · Einzelprüfung / Single review

[Auftrag / Request](intake-review-request.json) · [Ergebnis / Result](intake-review-result.json) · `6f29b2a3-fb38-4061-9319-b7d942b01e7e`

## Deutsch

**NeedsRemediation** bedeutet, dass zuerst Korrekturen nötig sind. Die Prüfung gilt für ein Lastenheft, ohne parallele Teilaufträge. Sie ersetzt die Serienprüfung `7b1736a7-d16f-4c1e-86f3-66961def142e` nur für TP1-02. Stand `c32746b`, Profil `level2-lastenheft`, Prüfsumme siehe Ergebnisdatei.

TP1-01 ist abgeschlossen. TP1-02 ist der nächste Kandidat. Die Reihenfolge erlaubt noch keinen Start. Das Ziel ist die Trennung von Rechenwerten und Steuerdaten. Grundrechnen genügt als Vorwissen. Die beiden Sprachfassungen, der Text zum Diagramm und die Verweise sind vorhanden.

| Befund | Stelle | Was fehlt für die Abnahme? |
| --- | --- | --- |
| IR001 · Hoch | Zeilen 13–23 | Prüfe Ein- und Ausgabe mit erhaltenem Wert und Typ, unabhängige Zustandskopien und bisherige Ganzzahlaufrufe. Vergleiche bei einem verbotenen Schreibzugriff den Zustand vor und nach dem Versuch. |
| IR002 · Mittel | Zeilen 17–23 | Begrenze 3.75 auf einen typisierten Testwert. Dateiformat, Gleitkommarechnung und Quelltextliterale folgen in TP1-03 bis TP1-05. |
| IR003 · Mittel | Zeilen 4–23 | Erkläre Stapel, Aufrufrahmen, Steuerplatz, typisierte Ein- und Ausgabe sowie Debuggerkopien beim ersten Gebrauch. |

Alle drei Befunde sind offen. Die Projektverantwortlichen müssen die Präzisierung freigeben. Danach ist die vollständige Einzelprüfung zu wiederholen. Keine akzeptierten Risiken, keine fachlichen Rückfragen. Der aktuelle Lieferauftrag erweitert den lokalen Standard um Statistik und MergeAndSync. Er setzt keine Prüfung außer Kraft.

## English

**NeedsRemediation** requires corrections first. This review covers one intake and no parallel workers. It supersedes the earlier series review only for TP1-02. See the result for the full source revision and digest.

TP1-01 is complete. TP1-02 is eligible, which alone does not start work. The goal is to separate numeric values from control data. Basic arithmetic is sufficient. Both languages, the diagram text and references are present.

| Finding | Lines | Required clarification |
| --- | --- | --- |
| IR001 · High | 13–23 | Check typed input and output for value and type, independent snapshots and existing integer calls. Compare state before and after a rejected write. |
| IR002 · Medium | 17–23 | Restrict 3.75 to a typed test fixture. File format, floating-point arithmetic and source literals belong to TP1-03 through TP1-05. |
| IR003 · Medium | 4–23 | Explain the stack, call frame, control slot, typed input and output and debugger snapshots at first use. |

All findings are open pending maintainer authorization and a full repeat review. No accepted risks or open technical questions. Explicit delivery authority covers statistics and MergeAndSync without waiving checks.

## Prüfgrenzen / Review boundaries

- macOS auf Apple Silicon, .NET 11 und C# 15 sind verbindlich. Windows, WSL2 und Linux bleiben optional. / Apple Silicon macOS, .NET 11 and C# 15 are required. Windows, WSL2 and Linux are optional.
- NIST SSDF und CWE Top 25 gelten für Fehler, Abbruch, Speichergrenzen und Isolation. WCAG 2.2 AA gilt für anwendbare Inhalte. Keine Geheimnisse oder privaten Testdaten gefunden. / NIST SSDF and CWE Top 25 cover faults, cancellation, bounds and isolation. WCAG 2.2 AA applies where relevant. No secrets or personal test data found.
- ASVS, Zero Trust, SBOM, AI-SBOM und VEX sind für diese lokale Textprüfung ohne Dienst, Auslieferung, KI-Laufzeit oder Komponentenbefund nicht anwendbar. SLSA bei Lieferung erneut prüfen. / ASVS, Zero Trust, SBOM, AI-SBOM and VEX are N/A for a local text review without a service, release, AI runtime or component finding. Revisit SLSA at delivery.
