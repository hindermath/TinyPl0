# TP1-03 · Retrospektive / Retrospective

## Phasennachweis / Phase evidence

`retrospective` · 1/1 · 2026-12-13 · `MergeAndSync` · `codex/009-pcode-format-extensions`

- Lauf / Run `5f0c57e5-4ba4-421e-a9e4-d46bd93badff`
- Versuch / Attempt `2e9d2736-aaa8-498b-8f7e-481a828c4199`
- Prüfpunkt / Checkpoint `6d70b391399de29520ec6452d27fbf2f8d1b8436` mit lokalen Änderungen / with local changes
- R1 und R2 / R1 and R2 · [TP1-03 Prüfprotokoll / Evidence](evidence.md) · SHA-256 `51c774f3bf50b7cdbe901dc04de5d23af9f5c077b11d62a7500afa6639ca8394`
- R2 · [Analyse / Analysis L1](analysis.md) · SHA-256 `d141e30a145cddb80f550143682e8d3164679a0b60b2a1f8e6a19d662a8ea28c`

Der [Laufzustand](autonomous-run-state.json) bestätigt acht Vorphasen und [T001–T006](tasks.md).
Alle 16 Eingabe- und acht Ergebnisprüfsummen stimmen. Sieben Nutzdateien stimmen direkt.
Bei der Aufgabenliste genügt es, die sechs Häkchen im Speicher zurückzusetzen.
Kein Stopp oder Neustart vermerkt. Der Koordinator prüft diesen Versuch vor der Übernahme.

The [run state](autonomous-run-state.json) confirms eight prior phases and all six tasks.
All 16 input hashes and eight result hashes match. Seven payloads match directly.
Clearing only the six task marks in memory restores the original task digest.
No stop or resume was recorded. The coordinator revalidates this attempt before acceptance.

## Beobachtungen und Risiken / Observations and Risk

### R1 · Teststart und Ergebnis / Test startup and outcome · NoPromotion

**Nachweisstruktur · zwei unabhängige Läufe · hohe Sicherheit.**
Wie bei [TP1-02 R2](../008-vm-numeric-architecture/retrospective.md) meldete die
Sandbox Exit 1 vor dem ersten Test. Bei .202 und .207 scheiterte `Socket.Bind`.
Erst der lokale Test `FirstFormatRoundTrip` zeigte bei .202 das erwartete Rot
wegen der fehlenden Datei. Bei .203 las derselbe Test alle 68 Bytes korrekt.
Bei .204 scheiterten fünf Validierungs- und drei Formattests, bei .205 bestanden
beide Gruppen unverändert. Der Koordinator bestätigte unabhängig 436/436 Tests mit Abdeckung.

**Evidence structure · two independent runs · high confidence.**
As in TP1-02 R2, the sandbox returned exit 1 before tests started at .202 and .207.
The in-process test at .202 failed because the file was missing. The unchanged test
passed at .203 after reopening all 68 bytes. Five validation and three format tests
failed at .204. Both groups passed unchanged at .205. The coordinator independently
confirmed 436/436 tests with coverage.

Ein Startfehler könnte fälschlich als Rot gelten. Die bestehende Regel genügt.
Testname, Anzahl und Abweichung belegen, Ersatzlauf getrennt ausweisen.
Gegenprobe ohne zusätzliche Rechte mit zwei synthetischen Protokollen mit Exit 1.
Nur das Protokoll mit einer fehlgeschlagenen Aussage zählt als Rot.
Hilfsprogramm, Socket und Buildnummern bleiben lokal.

A startup failure could be mistaken for red. Keep the existing rule.
Record test name, count and mismatch. Identify fallback runs separately.
Compare two synthetic exit-1 logs without extra permissions. Only the log with
a failed assertion counts as red. The helper, socket and build numbers are local.

### R2 · Ausgabedateien / Output files · RejectProjectSpecific

**Projektanleitung · ein Fall · hohe Sicherheit.** L1 betrifft `compile`.
Die Umleitung von COD allein kann zusätzlich ASM neben die Quelle schreiben.
Das gefährdet vorhandene Dateien und verfälscht den Nachweis. Alle Schreibziele
vorher benennen und den Ordner danach vergleichen. Die Schalter gelten nur hier.
Gegenprobe in einem eigenen leeren Ordner mit einer Kopie der Übungsquelle und
freien Namen wie in [T005](quickstart.md). Bei `--emit cod --out demo-copy.asm > demo.cod`
dürfen nur diese zwei Dateien hinzukommen. Beide müssen über `run-pcode` jeweils 42 ausgeben.

**Project guide · one case · high confidence.** Redirecting COD alone can also write
ASM beside the source, risking existing files and misleading evidence. Name every
output first and compare the directory afterwards. The switches are project-specific.
Use a private empty folder, a copy of the sample source and unused names.
With the options above only the two named files may appear. Each must print 42
through `run-pcode`.

## Ergebnis / Outcome

Keine neue Regel oder separate Übergabe. R1 bestätigt die bisherige Praxis.
R2 bleibt lokal. Nach dem Prüfsummenabgleich sind L1 und die Release-Pfade
in den Anleitungen abzugleichen. Nur diese Retrospektive und der
[Zwischenbericht](completion-report.md) entstanden. Keine Testwiederholung.
Nächster Prüfpunkt des Koordinators ist der geprüfte Lieferstand vor G10.
Freigabe, Pull Request, Merge und Synchronisation stehen aus.

No new rule or separate handoff. R1 confirms current practice. R2 stays local.
After the hash audit, reconcile L1 and the Release paths in the guides.
Only this retrospective and the [interim report](completion-report.md) were written.
No tests were rerun. The coordinator next checks the delivery revision before G10.
Approval, pull request, merge and sync remain pending.
