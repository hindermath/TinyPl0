# TP1-03 · Erste Einzelprüfung / Initial review

**NeedsRemediation** · 13.12.2026 · Single · level2-lastenheft · [Auftrag / Request](intake-review-request.json) · [Ergebnis / Result](intake-review-result.json)

[Lastenheft / Intake](../../../../history/20261213-tp103-review/Lastenheft_PCode_Format_Extensions.md) · SHA-256 `bf1bc5d2d68dd87249724d964672f589ebf3b993c281c39ac175bc99accb74ca`

Ein Lastenheft, keine parallelen Aufträge. Acht von zehn Punkten erfüllt.
TP1-02 ist abgeschlossen. TP1-03 ist der nächste Kandidat. Der frühere
Prüfbericht gilt nur für TP1-02. Die Freigabe für MergeAndSync ersetzt
keinen fachlichen Nachweis.

One intake, zero workers. Eight of ten checks passed. TP1-02 is complete.
TP1-03 is next. The earlier review covers TP1-02 only. MergeAndSync
authority does not satisfy the acceptance checks.

## Offene Befunde / Open findings

- **IR001 · High · Zeilen 13–23, 41.** Die Anforderung verlangt Größen- und
  Verweisprüfungen. Für beide fehlen ausdrückliche Fehlerfälle in der Abnahme.
  Fordere Fehlercode und Fundstelle bei null ausgeführten Befehlen. Prüfe nach
  dem Schreiben und Lesen einer Datei auch Version, Zahlenmodell, den Wert
  3.75 und unveränderte Adressen. Der interne Transporttest aus TP1-02
  prüft keine Datei.
- **IR002 · Medium · Zeilen 4–23.** Erkläre Zahlenmodell, Int32, Float64,
  Konstanten, Adressen und Verweise beim ersten Auftreten in beiden Sprachen.
  Zeige etwa den Unterschied zwischen einem gespeicherten Wert und dem Ziel
  eines Sprungs.

**English**

- **IR001 · High · Lines 13–23, 41.** Size and reference checks lack explicit
  acceptance cases. Require a code and location before any instruction runs.
  After writing and reading a file, check the version, numeric model, value
  3.75 and unchanged addresses. The TP1-02 transport test uses no file.
- **IR002 · Medium · Lines 4–23.** Explain numeric model, Int32, Float64,
  constants, addresses and references on first use in both languages.
  Contrast a stored value with a jump target.

## Entscheidung / Decision

Beide Befunde liegen bei TP1. Keine akzeptierten Risiken, keine offenen
fachlichen Fragen. Nach Freigabe der Änderungen erneut vollständig prüfen.
Bis dahin kein Featurestart. Syntax, Versionsnummer, Grenzen und konkrete
Diagnosecodes bleiben Entwurfsentscheidungen.

TP1 owns both findings. No accepted risks or open design questions.
Repeat the full review after authorised changes. Do not start the feature
yet. Syntax, version number, limits and specific codes remain design choices.

NIST SSDF, CWE Top 25, Datenschutz und WCAG 2.2 AA gelten.
ASVS, Zero Trust, AI-SBOM, SBOM, VEX und SLSA sind für diese Textprüfung
ohne Dienst, KI-Laufzeit, Auslieferung oder Komponentenbefund nicht anwendbar.
Bei Umsetzung und Lieferung neu prüfen.

NIST SSDF, CWE Top 25, privacy and WCAG 2.2 AA apply. ASVS, Zero Trust,
AI-SBOM, SBOM, VEX and SLSA are N/A for this text review without services,
runtime AI, delivery or component findings. Reassess at implementation and delivery.
