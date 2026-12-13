# TP1-01 · Konsistenzanalyse / Consistency analysis

Phase `analyze` · Modus / Mode `LocalImplementation` · Versuch / Attempt `9e9fb052-9634-4906-bb2b-f758f847ca22`

## Deutsch / German

### Ergebnis / Result

**Critical: 0 · High: 0 · Medium: 0 · Low: 1.** Das Analyse-Gate, die Freigabeprüfung vor der Umsetzung, ist erfüllt. Alle vier Anforderungen, vier Abnahmekriterien und zwei Erfolgskriterien haben Aufgaben. Alle sechs Aufgaben sind zugeordnet. Die erneute Prüfung gegen Klärungen, Planreview und Konstitution ergab keine offenen fachlichen Mehrdeutigkeiten, Doppelanforderungen oder Konflikte mit Pflichtregeln.

**L1 · Low.** Schritt 2 der [Kurzanleitung](quickstart.md) verkürzt die Regel für die IDE-Version auf das gemeinsame Erhöhen der drei Versionsfelder. Die verbindliche Anleitung in [T002](tasks.md) und im [Plan](plan.md) ist eindeutig. Vor jedem Build oder Test setzen alle drei Felder Minor auf 7 und Patch auf die Anzahl der Feature-Commits. Nur der Build-Zähler steigt um eins. TinyPl0-Maintainer präzisieren die Kurzanleitung beim Textabgleich in T005. Die Aufgabenfolge braucht dafür keine Änderung.

### Rückverfolgbarkeit / Traceability

| Vorgabe | Aufgaben | Geplanter Nachweis |
| --- | --- | --- |
| FR1 · AC1–AC2 · SC1 | T002, T004 | 41 Referenzfälle mit Falloptionen und 21 Referenz-P-Code-Dateien. Standard `Extended`, explizites `Classic`, Infix, Int32, Klammervergleiche einschließlich Gleichheit, Opcodes 0–7, `Inc`-Lesealias und Datei- und Host-Verträge aus 006. |
| FR2 · AC3–AC4 · SC2 | T003, T004 | Entwurfsvertrag je Einstieg für Wahl, Rückkehr und Auswirkungen. CLI-Kontrolllauf und unbekannte Option mit Diagnose, Exitcode 99 und gleichem Dateihash. Ungültige IDE-Eingabe und Abbruch nach versuchtem Zurücksetzen erhalten die bestätigte Wahl. |
| FR3 · AC3 · SC2 | T004, T005 | Inhaltlicher Abgleich beider Konstitutionen, Grammatik, VM-Regeln und fünf Agentendateien. Betroffene Vorlagen und Einstiege mitprüfen. Leserpfade und Übung auf Deutsch und Englisch prüfen. |
| FR4 | T001, T005, T006 | Plattform und Abhängigkeiten prüfen. Je Pflichtprüfung Revision, Hashes, Eingabe, Soll, Ist und Nachweisgrenze erfassen. Fehlendes oder fehlgeschlagenes Ergebnis bleibt `Open` mit Zuständigkeit und Wiedervorlage. |

FR steht für Anforderung, AC für Abnahmekriterium und SC für Erfolgskriterium. [Lastenheft](../../requirements/intakes/archive/Lastenheft_Constitution_Extensions.007-constitution-extensions.md) · [Spezifikation](spec.md) · [Klärungen](clarifications.md) · [Plan](plan.md) · [Planreview](plan-review.md) · [Aufgaben](tasks.md) · [Entwurfsvertrag](contracts/extension-selection.md)

### Pflichtprüfungen und Grenzen / Required checks and limits

- Sieben Pflichtprüfungen sind zugeordnet. T001 prüft die Lieferkette, T002 Regression auf dem Pflicht-Mac und Kompatibilität, T003 Fehler und Abbruch, T004 Regelabgleich mit dem Entwurfsnachweis aus T003, T005 Textzugang und T006 Sicherheit und Integrität. T006 führt die strukturierten Nachweise zusammen. [Gate-Vertrag](gate-requirements.json)
- NIST SSDF, der Rahmen für sichere Entwicklung, bindet Eingaben und Nachweise an die geprüfte Revision. CWE Top 25, die Liste häufiger Schwachstellen, leitet die Prüfung von Eingaben, Überlauf, Aufrufisolation und Diagnoseinhalten. T003 und T006 prüfen Dateierhalt und Abbruch mit synthetischen Daten. OWASP Cheat Sheets und Proactive Controls sind Prüfhilfen. SAMM und OpenSSF Scorecard gehören zur Projektpflege. [Konstitution und Level-2-Register](../../constitution.md) · [Prüfrahmen](../../requirements/consolidation.md)
- Fünf Gate-Gruppen haben `N/A` mit Wiedervorlage. TDD bei neuer oder korrigierter Logik, XML/DocFX mit Playwright/axe und `lynx` bei öffentlicher API, XML-Änderung oder DocFX-Regeneration, ASVS samt Level sowie Architektur, Bedrohungsmodell/CAPEC, Zero Trust, C3A und C5 bei geänderten Diensten, Architektur- oder Vertrauensgrenzen, SBOM und SLSA bei Paket- oder CI-Lieferung, VEX bei einem Komponentenbefund und AI-SBOM bei KI im betriebenen oder ausgelieferten System. KI dient hier als Entwicklungswerkzeug. [Gate-Vertrag](gate-requirements.json)
- T004 enthält die eigentliche Regelarbeit. Die Roadmap-Regel nennt bereits den historischen Standard und die ausdrückliche Wahl. Die Pflichtangaben zu Schalter, Abschaltweg und betroffenen Verträgen gehören in die gemeinsame Regel und ihre Leserpfade. Eine Korrektur der akzeptierten Planung oder der Programmlogik ist vor der Umsetzung nicht erforderlich. T001 muss den Paketbestand und die Aktualität der lokalen Belege prüfen. Produktläufe, Abdeckung, Geheimnisprüfung und praktische Bedienprüfung bleiben Nachweise der späteren lokalen Abnahme.

### Phasennachweis / Phase evidence

- Lauf `22be7f17-3c7b-4dc9-bbbb-ab5ab8490dbd`, Branch `codex/007-constitution-extensions`, Revision `ca2ac685f3b1a4d1b7e00f1525315f9801b8821c`. Der Zustandsvalidator und der Feature-Pfadcheck mit Aufgabenpflicht waren erfolgreich. Der aktive Versuch erwartet ein Analyseartefakt. Das Manifest führt TP1-01 als `Eligible` und den bindenden Vorgänger 006 als `Completed`. Die Intake-Prüfung steht auf `Ready`. [Laufzustand](autonomous-run-state.json) · [Manifest](../../requirements/intakes/series/tinypl0-delivery/manifest.json) · [Intake-Prüfung](../../requirements/intakes/series/tinypl0-delivery/intake-review-result.json)
- Acht akzeptierte Eingaben, die Aufgabenliste und sechs vorherige Ergebnisse samt Nutzdateien stimmen mit ihren normalisierten SHA-256-Werten überein. Zwei Prüfdurchgänge bestätigten die Zuordnung und den unveränderten Inhalt der 28 erfassten Eingabedateien. Der lesende Katalogabgleich fand 41 Quelltexte (39 Extended, zwei Classic), 21 P-Code-Referenzen, zweimal `1` als erwartete Klammerausgabe und acht Opcode-Zuordnungen. Dies sind geprüfte Referenzwerte für den späteren Lauf.
- Der Text wurde auf Überschriften, lokale Linkziele, Deutsch vor Englisch und vollständige Lesbarkeit in Textreihenfolge nach anwendbarem WCAG 2.2 AA geprüft. Beide optionalen Commit-Hooks entfielen gemäß Phasenauftrag. Das Analyseartefakt erfüllt 1 von 1 Phasenaufgaben. Die Umsetzung steht bei 0 von 6 Aufgaben.

## Englisch / English

### Ergebnis / Result

**Critical: 0 · High: 0 · Medium: 0 · Low: 1.** The analysis gate, the check before implementation, passed. All four requirements, four acceptance criteria and two success criteria have tasks. All six tasks have a purpose in the plan. A second review against the clarifications, plan review and constitution found no unresolved requirement ambiguity, duplicate requirement or conflict with a mandatory rule.

**L1 · Low.** Step 2 of the [quickstart](quickstart.md) shortens the IDE version rule to incrementing all three version fields together. [T002](tasks.md) and the [plan](plan.md) give the full rule. Before each build or test, set minor to 7 and patch to the feature commit count in all three fields. Increase the build counter by one. The TinyPl0 maintainers can clarify the quickstart during the T005 text review. The task sequence already covers this check.

### Rückverfolgbarkeit / Traceability

| Item | Tasks | Planned evidence |
| --- | --- | --- |
| FR1 · AC1–AC2 · SC1 | T002, T004 | All 41 catalog cases with recorded options and 21 reference P-code files. Check default `Extended`, explicit `Classic`, infix, Int32, bracket comparisons including equality, opcodes 0–7, the `Inc` reader alias, and file and host contracts from 006. |
| FR2 · AC3–AC4 · SC2 | T003, T004 | Design contract for selection, reset and effects at each entry point. CLI control run and unknown option with diagnostic, exit code 99 and matching file hashes. Invalid IDE input and cancellation after a draft reset preserve the confirmed choice. |
| FR3 · AC3 · SC2 | T004, T005 | Compare both constitution files, grammar, VM rules and all five agent files. Review affected templates and entry points. Check the reading paths and exercise in German and English. |
| FR4 | T001, T005, T006 | Check platform and dependencies. Record revision, hashes, input, expected and actual results and limits for each required check. A missing or failed result stays `Open` with an owner and recheck trigger. |

FR means requirement, AC means acceptance criterion and SC means success criterion. [Intake](../../requirements/intakes/archive/Lastenheft_Constitution_Extensions.007-constitution-extensions.md) · [Specification](spec.md) · [Clarifications](clarifications.md) · [Plan](plan.md) · [Plan review](plan-review.md) · [Tasks](tasks.md) · [Design contract](contracts/extension-selection.md)

### Pflichtprüfungen und Grenzen / Required checks and limits

- Seven required checks have owners in the task list. T001 covers the supply chain, T002 Mac regression and compatibility, T003 errors and cancellation, T004 rule alignment with design evidence from T003, T005 text access, and T006 security and integrity. T006 assembles the structured records. [Gate contract](gate-requirements.json)
- NIST SSDF, the secure development framework, ties inputs and records to the reviewed revision. CWE Top 25, the list of common weaknesses, guides checks of input, overflow, call isolation and diagnostic content. T003 and T006 cover file preservation and cancellation with synthetic data. OWASP Cheat Sheets and Proactive Controls support the review. SAMM and OpenSSF Scorecard belong to project maintenance. [Constitution and Level-2 registry](../../constitution.md) · [Review criteria](../../requirements/consolidation.md)
- Five gate groups are `N/A` with triggers for reassessment. Recheck test-driven development for new or corrected logic, and XML/DocFX with Playwright/axe and `lynx` for public API or XML changes or DocFX regeneration. Recheck ASVS including its level, architecture, threat modelling/CAPEC, Zero Trust, C3A and C5 for service, architecture or trust-boundary changes. Recheck SBOM and SLSA for package or CI delivery, VEX for a component finding and AI-SBOM if the shipped or operated system includes AI. AI serves as development tooling here. [Gate contract](gate-requirements.json)
- T004 is the required rule work. The roadmap rule already names the historical default and explicit choice. The shared rule and its reading paths need the required details for selection, opting out and affected contracts. The accepted plan and product logic need no correction before implementation. T001 still needs to check package availability and the freshness of local records. Product runs, coverage, secret checks and hands-on usability checks belong to later local acceptance.

### Phasennachweis / Phase evidence

- Run `22be7f17-3c7b-4dc9-bbbb-ab5ab8490dbd`, branch `codex/007-constitution-extensions`, revision `ca2ac685f3b1a4d1b7e00f1525315f9801b8821c`. The state validator and the feature path check with tasks required passed. The active attempt expects one analysis artefact. The manifest marks TP1-01 `Eligible`, the intake review is `Ready`, and required predecessor 006 is `Completed`. [Run state](autonomous-run-state.json) · [Manifest](../../requirements/intakes/series/tinypl0-delivery/manifest.json) · [Intake review](../../requirements/intakes/series/tinypl0-delivery/intake-review-result.json)
- The eight accepted inputs, task list and six prior results with their payloads match their normalised SHA-256 values. Two passes confirmed traceability and byte equality for the 28 recorded input files. The read-only catalog check found 41 source files (39 Extended, two Classic), 21 P-code references, two expected bracket outputs of `1` and eight opcode mappings. These are reviewed reference values for the later run.
- The text review checked headings, local links, German before English and meaning in linear reading order under applicable WCAG 2.2 AA criteria. Both optional commit hooks were skipped under the phase request. The analysis artefact fulfils one of one phase tasks. Implementation stands at zero of six tasks.
