# Abschlussbericht / Completion report · TP1-01

> Basis / Baseline `ca2ac685f3b1a4d1b7e00f1525315f9801b8821c` · 13.12.2026
> Lokaler Abschluss nach neun Phasen / Local completion after nine phases

## Ergebnis / Outcome

| Bereich / Area | Ergebnis / Result |
| --- | --- |
| Regeln / Governance | Historischer Standard mit Extended, Infix, Int32 und P-Code auf der VM. Der Entwurfsvertrag fordert ausdrückliche Wahl, Rückkehr und Nachweis der betroffenen Schnittstellen. / Historical default with Extended, infix, Int32 and P-code on the VM. The design contract requires explicit selection, a way to revert and evidence for affected interfaces. [Spezifikation / Specification](spec.md) · [Vertrag / Contract](contracts/extension-selection.md) |
| Umfang / Scope | Projektregeln, Leserpfade, Kompatibilitätsnachweise und IDE-Versionsfelder. / Project rules, documentation, compatibility evidence and IDE version fields. [Kurzanleitung / Quickstart](quickstart.md) |

## Implementierung und Prüfung / Implementation and validation

| Prüfung auf Apple Silicon macOS / Check on Apple Silicon macOS | Ergebnis / Result |
| --- | --- |
| `dotnet restore --locked-mode` und / and Release `dotnet test` mit / with Coverlet, .NET 11 und / and C# 15 | Pass · 400/400 Tests, 41/41 Katalogfälle / catalog cases, 21 P-Code-Referenzen / references. 74,27 % / 74.27% Zeilenabdeckung / line coverage (Minimum 70%, Ziel / target 80%). [Nachweis / Evidence](evidence.md) |
| CLI `compile --out … --unknown`, IDE-Dialog / IDE dialog, `shasum -a 256` | Pass · Exit 99 wie erwartet, Dateihashes gleich und Classic nach Abbruch bestätigt. / Exit 99 as expected, file hashes match and Classic remains selected after cancellation. [Nachweis / Evidence](evidence.md) |
| `docfx build docfx.json --warningsAsErrors`, Playwright ARIA, axe, `lynx` | Pass · Null Warnungen und Fehler. Sieben Seiten geprüft, darunter Sicherheitsnachweis, Konstitution, Kurzanleitung und je zwei Grammatik- und VM-Seiten. / Zero warnings and errors. Seven pages checked, including security evidence, constitution, quickstart, and both versions of the grammar and VM pages. [Retrospektive / Retrospective](retrospective.md) |
| Lokale Lieferprüfung und Geheimnisscan / Local delivery validation and secret scan | Pass · Arbeitsbaum und temporärer Index geprüft. / Worktree and temporary index verified. [Nachweis / Evidence](retrospective.md) |

## Dokumentation und Governance / Documentation and governance

T001–T006 und sieben Pflichtprüfungen sind erledigt. Der Originalhash der Aufgabenliste stimmt nach Rücksetzen der sechs Kästchen überein. `UpdateRequired` ist für beide Konstitutionen, Grammatik, VM und fünf Agentendateien umgesetzt. NIST SSDF und CWE Top 25 leiten die Integritäts- und Sicherheitsprüfung. [Aufgaben](tasks.md) · [Nachweis](evidence.md)

T001–T006 and all seven required checks are complete. The original task hash matches after restoring the six checkboxes. `UpdateRequired` was implemented for both constitutions, grammar, VM and five agent files. NIST SSDF and CWE Top 25 guide the integrity and security review. [Tasks](tasks.md) · [Evidence](evidence.md)

## Lieferumfang in Zahlen / Delivery volume

32 Dateien, 1403 hinzugefügte und 12 entfernte Zeilen laut `git diff --cached --numstat HEAD` im temporären Index. 16 Feature-Dateien und 16 geänderte Projektdateien. Davon betreffen zwei Dateien den Serienrenderer und seine Tests. Keine neue Produktlogik, Adapter, Commits oder Statistikaktualisierungen.

32 files, 1403 insertions and 12 deletions from the temporary index against HEAD. The 16 feature files and 16 changed project files include the series renderer and its tests. No new product logic, adapters, commits or statistics updates.

### Serienprüfung / Series validation

Der neue Test scheiterte zuerst mit `LIE008`. Der Renderer prüft jetzt auch beim lokalen Abschluss Hash, Pfad und Prüfstatus, ohne eine Lieferung zu verlinken. Der Vorgänger 006 bleibt als Voraussetzung mit eigenem Hash dokumentiert. Ein Positivfall und acht Negativfälle sowie die bisherigen Testfälle bestanden. [Regel](../../docs/security/linked-intake-evidence.md)

The new test initially failed with `LIE008`. The renderer verifies hashes, paths and validation status for local completion without linking a delivery. Predecessor 006 retains its own prerequisite hash. One positive and eight negative cases passed alongside the existing suite. [Rule](../../docs/security/linked-intake-evidence.md)

## Verlauf und Aufwand / Delivery history and effort

Der Koordinator behob 12 DocFX-Linkwarnungen in `docfx.json` und zwei Kontrastbefunde in `main.css`. Git-Wandzeit ist ohne neue Commits nicht ableitbar. Aktive Arbeitszeit wurde nicht erfasst. [DocFX](../../docfx.json) · [CSS](../../docfx/templates/tinypl0/public/main.css)

The coordinator fixed 12 DocFX link warnings and two contrast findings. With zero new commits, Git provides no elapsed delivery time. Active work time was unmeasured. [DocFX](../../docfx.json) · [CSS](../../docfx/templates/tinypl0/public/main.css)

## Lokaler Zwischenstand / Local snapshot

`LocalImplementation`. PR, Merge und Remote-Sync sind `N/A`. Manuelle Prüfungen mit Hilfstechnik und optionale Plattformläufe entfielen. Das Abdeckungsziel bleibt offen. Wiedervorlage bei der nächsten Logik- oder Oberflächenänderung. Die Serie bleibt bis zur gesonderten Lieferung unverändert. [Laufzustand](autonomous-run-state.json) · [Retrospektive](retrospective.md)

`LocalImplementation`. PR, merge and remote sync are `N/A`. Manual assistive technology and optional platform checks did not run. The coverage target remains open. Review at the next logic or interface change. The series stays unchanged pending separate delivery. [Run state](autonomous-run-state.json) · [Retrospective](retrospective.md)

## Lieferung / Delivery

[PR #160](https://github.com/hindermath/TinyPl0/pull/160) · MergeAndSync · b1259d5798376258b2c626a97caee51ebb2794b1

35 Prüfungen bestanden. Zwei nur für main vorgesehene Schritte entfielen. Der einmalige Admin-Bypass galt der fehlenden Fremdfreigabe. Lokales main und origin/main stimmten überein. Beide Statistikprofile wurden aktualisiert. Der Merge enthält keine Paketveröffentlichung.

35 checks passed. Two main-only steps were skipped. The one-time admin bypass covered the missing external approval. Local main matched origin/main. Both statistics profiles were refreshed. No package was published.

[Prüfvertrag / Gate contract](gate-requirements.json) · [Vor dem Merge / Before merge](evidence/pre-merge.json) · [Nach dem Merge / After merge](evidence/post-merge.json)

## Serienübergang / Series transition

TP1-01 ist bytegleich archiviert. Nur der Vorgängerlink in TP1-02 wurde angepasst. Die frühere Serienprüfung bleibt historisch. TP1-02 erfordert eine neue Prüfung und einen eigenen Auftrag.

TP1-01 is archived byte for byte. Only the predecessor link changed in TP1-02. The previous series review is historical. TP1-02 requires a fresh review and separate authorization.
