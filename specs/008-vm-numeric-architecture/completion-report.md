# TP1-02 · Abschlussbericht / Completion report

> **Abschlussbericht / Completion report** · 2026-12-13 · `MergeAndSync`
> Prüfpunkt / Checkpoint `564894b` · lokaler Stand vor der Retrospektive / local snapshot before retrospective

## Ergebnis / Outcome

Die virtuelle Maschine (VM) trennt Daten von den Verweisen und Rücksprungadressen eines Aufrufs. Die Produktänderung schützt diese Steuerplätze. Der zusätzliche Zahlentyp dient allein dem Transporttest.

The virtual machine (VM) separates data from call links and return addresses. The product change protects these control slots. The extra numeric type is for the transport test only.

| Bereich / Area | Ergebnis und Grenze / Outcome and boundary |
|---|---|
| VM | Nur die Aufrufverwaltung ändert Steuerplätze. Im Hauptprogramm beginnt der Schutz mit der Reservierung durch `Int`, bei Aufrufen sofort mit `Cal`. / Only call management changes control slots. Protection starts when `Int` reserves the main header and immediately on `Cal` for calls. |
| P-Code | Ohne Rahmen bleiben Plätze 1–3 frei. 7 + 2 ergibt einmal 9 und `Halted`. Öffentliche Aufrufe bleiben gleich. / Without a frame, slots 1–3 remain usable. Addition prints 9 once and halts. Public calls stay unchanged. |
| Testadapter / Test adapter | `double 3.75` über Platz 10 genau einmal einlesen, speichern, laden und ausgeben. Keine Rechnung, neue Syntax oder Einstellung. Danach wieder Int32. / Read, store, load and output the exact double once via slot 10. No arithmetic, new syntax or setting. The next run uses Int32. |

## Implementierung und Prüfung / Implementation and validation

[Spezifikation / Specification](spec.md) · [Vertrag / Contract](contracts/numeric.md) · [Kurzanleitung / Quickstart](quickstart.md) · [Umsetzung bis .176 / Implementation through .176](evidence.md)

`VmExecutionSession` prüft in `Run` und `Step` alle tatsächlichen Quellen und Ziele vor jeder Wirkung. Alle neun Steuerplätze, alternative Adressen und indirekte Schreibwege sind erfasst. Änderungen an Zustandskopien beeinflussen den nächsten Schritt nicht. Die Rückkehr stellt Befehl, Basis und Stapelhöhe zuerst auf (5,4,6), dann auf (2,1,3).

Both modes check resolved sources and targets before any effect, covering all nine control slots, aliases and implicit writes. Editing snapshots leaves the next step unchanged. Returns restore the program counter, base and stack top to (5,4,6), then (2,1,3).

**Messungen des Koordinators / Coordinator measurements** · macOS arm64 · .NET SDK 11.0.101 · Release .177–.183 · [Prüfplan / Check definitions](gate-requirements.json)

| Prüfung und Befehl / Check and command | Ergebnis / Result |
|---|---|
| `dotnet restore --locked-mode`, `dotnet build -c Release -warnaserror:CS1591` | Pass · feste Paketversionen und XML-Prüfung / locked dependencies and XML check |
| `dotnet test` mit Filtern / filtered | Pass · FirstProtectedStore 1/1, VmFrameAccessTests 12/12, VmNumericTransportTests 8/8, CatalogCasesTests 44/44, VmCompatibilityTests 2/2 |
| `dotnet test` · Regression | Pass · 423/423 · Zeilen / lines 74.66% · Zweige / branches 72.71% |
| Externer Aufrufer / External caller | Pass · 41/41 bytegleich zur gesicherten Referenz, 20 erwartete Übersetzungsfehler und 21 Läufe / byte match against frozen reference, 20 expected compile errors and 21 runs |
| `docfx build docfx.json --warningsAsErrors` | Pass · 0 Warnungen und Fehler nach vier Linkkorrekturen / zero warnings or errors after four link fixes |
| `npm run test:docs:a11y` · Playwright, axe, lynx | Pass · 7/7 Seiten, zusätzlich vier Tastaturprüfungen mit Zustandsaufnahmen, axe und lynx / pages plus four keyboard snapshots with axe and lynx |
| `test-agent-templates.ps1`, `scan-agent-secrets.ps1 -FailOnHigh` | Pass · Vorlagen und Geheimnissuche / templates and secret scan |
| Lokaler Paketnutzer / Local package consumer | Pass · Version 1.0.0 · keine Veröffentlichung / no publication |

Die Filter überschneiden sich. Die 44 Katalogtests und die 41 Referenzfälle zählen unterschiedliche Dinge. Die vier zusätzlichen [Zugangsprüfungen](../../docs/accessibility/008-vm-numeric.md) betrafen den VM-Befehlssatz, `VmState`, `VirtualMachine` und `SteppableVirtualMachine`. Windows, WSL2/Ubuntu und Linux blieben ungeprüft.

Filters overlap. The 44 catalog tests and 41 reference cases count different things. Extra accessibility checks covered the VM instruction set and the three API pages named above. Windows, WSL2/Ubuntu and Linux were not run.

## Dokumentation und Governance / Documentation and governance

[T001–T006](tasks.md) erledigt, 0 lokale Aufgaben offen. Die XML-Dokumentation erklärt die Kopien. [Architektur](../../docs/architecture/adr/0004-vm-numeric.md) und [Sicherheit](../../docs/security/adr/0003-frame-integrity.md) begründen Speicherbedarf und Schutz vor Überlauf und falschen Zugriffen nach NIST SSDF und CWE Top 25. [Retrospektive](retrospective.md) abgeschlossen. Testgetriebene Entwicklung ist für die beiden reinen Textberichte N/A, bei der nächsten Logikänderung wieder erforderlich.

All six local tasks are complete. XML documentation explains snapshots. The architecture and security decisions cover memory use, overflow and invalid access under NIST SSDF and CWE Top 25. The retrospective is complete. Test-driven development is N/A for these text-only reports and applies again to the next logic change.

Der [Plan](plan.md) ordnet CAPEC, OWASP Cheat Sheets, Proactive Controls und SAMM ein. ASVS samt Level und Zero Trust sind ohne Webdienst oder Fernbetrieb N/A, AI-SBOM bei reiner Werkzeugnutzung und VEX ohne konkreten Befund. Bei Änderungen neu bewerten. SBOM, SLSA und OpenSSF Scorecard bleiben Teil der Lieferprüfung.

The plan covers the threat, input and maturity references above. ASVS and its level and Zero Trust are N/A without web or remote services, AI-SBOM for tooling only and VEX without a finding. Reassess on change. Component inventory, provenance and Scorecard remain delivery checks.

## Lieferumfang in Zahlen / Delivery volume

`main c32746b` → temporärer Git-Index des Koordinators / coordinator's temporary Git index · 2026-12-13 14:46 UTC · vor beiden Berichten / before both reports

| Bereich / Area | Dateien / Files | Hinzu / Added | Entfernt / Deleted |
|---|---:|---:|---:|
| Gesamt / Total | 77 | 4179 | 940 |
| davon / including `src/Pl0.Vm` | 12 | 218 | 110 |
| davon / including `tests` | 11 | 610 | 25 |
| Übrige / Remaining | 54 | 3351 | 805 |

Netto +3239 Zeilen im Vergleich der Stände. Mit `git diff --cached --numstat c32746b` am damaligen Index nachvollziehbar. VM und Testadapter sind nicht getrennt gezählt. Der Rest enthält unter anderem Dokumentation, Review, Governance und Nachweise. Für generierte Nachweise fehlt eine eigene Zählung. Bruttovolumen, Nicht-Merge- und reine Statistik-Commits sind im Indexvergleich nicht erfasst.

The snapshot diff adds 3,239 net lines. The command above describes the comparison against that index. VM and adapter counts are combined. Remaining files include documentation, review, governance and evidence. Generated evidence has no separate count. This comparison does not measure gross commit volume, non-merge commits or statistics-only commits.

## Verlauf und Aufwand / Delivery history and effort

Vom ersten Commit `564894b` um 14:02 UTC bis zur Messung vergingen 44 Minuten. Aktive Arbeitszeit wurde nicht erfasst. Die Sandbox blockierte .161, .162 und .174 vor Testbeginn. Der lokale xUnit-Aufrufer belegte bei `FirstProtectedStore` Rot .163 und Grün .164. Bei .168 wurde der erwartete Befehlszähler korrigiert. Der Renderer meldete zuerst `LIE008`. Danach bestand der Test für aktives `Publish` ohne Lieferlink.

Elapsed time from the first commit at 14:02 UTC to measurement was 44 minutes. Active time was unmeasured. The sandbox blocked three starts before test execution. In-process xUnit showed the store test fail at .163 and pass at .164. The expected instruction count was corrected at .168. The renderer test first failed with `LIE008`, then passed for active `Publish` without a delivery link.

## Abschluss und Restpunkte / Closeout and remaining work

Die Zeilenabdeckung übertrifft 70 %, verfehlt aber 80 %. Bei .176 lagen IDE und CLI mit 64,18 % und 55,11 % unter der Liefergrenze je Projekt. Die geprüfte Schutzlogik erreichte mindestens 85 % Zweigabdeckung. 16 Metadatenwarnungen `ReferencesNewerCompiler` bleiben getrennt vom sauberen DocFX-Build sichtbar.

Line coverage cleared 70% and missed 80%. At .176 IDE and CLI were below the per-project delivery threshold at 64.18% and 55.11%. Checked guards reached at least 85% branch coverage. The 16 metadata warnings remain separate from the clean DocFX build.

## Auslieferung / Delivery

[PR #162](https://github.com/hindermath/TinyPl0/pull/162) · [Prüfung vor dem Merge](evidence/pre-merge.json) · [Nachweis nach dem Merge](evidence/post-merge.json)

Am Stand ab7e1bd55c73b5863209aa2445253ffb7188f2cd bestanden die zehn Prüfungen. Die beiden Statistiken basieren auf eaee529. Der Zeilenumbruch wurde nach der Hashprüfung vereinheitlicht. Die 80-%-Grenze je Projekt gilt für Releases. Für diesen PR gilt das 70-%-Kriterium. Siehe Sicherheitscheckliste zum offenen Risiko. Copilot hatte kein Kontingent. Der genehmigte Admin-Merge ersetzte die fehlende Fremdfreigabe. Der Hauptzweig wurde auf 45aa776b555f42a855bee92928169aca078085a8 synchronisiert. Die Archivierung folgt in einem gesonderten PR. Keine Paketveröffentlichung.

All ten gates passed at the head above. Both statistics use eaee529. A line break was normalised after hash verification. The 80% per-project threshold applies at release. The PR requires 70%. See the security checklist for the outstanding risk. Copilot had no quota. The approved admin merge covered the missing external approval. The main branch was synchronised to the merge commit above. Archival follows in a separate PR. No package release.
