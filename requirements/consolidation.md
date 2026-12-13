# TinyPl0 · Konsolidierung / Consolidation · 2026-12-13

Ausgangsstand / Base `0f2d500630a4494c4543ac40c3c4a4a47a3e0293`. [Plan](roadmap.md) · [Zuordnung / Mapping](traceability/requirements-coverage.json) · [Archiv / Archive](https://github.com/hindermath/TinyPl0/tree/main/requirements/intakes/series-archive/tinypl0-delivery/20261213-roadmap/)

| Bestand / Existing | Bewertung / Disposition | Begründung / Reason |
|---|---|---|
| [Quellcode_Doku](intakes/active/Lastenheft_Quellcode_Doku.md) | Erweitern | API-Kommentare fehlen für die geplanten Rechenprofile. Extend API examples to numeric profiles. |
| [Dokumentation_EN](intakes/active/Lastenheft_Dokumentation_EN.md) | Erweitern | Die englische Navigation muss drei Pakete abdecken. Cover three packages in English navigation. |
| [IDE-L10N](intakes/active/Lastenheft_IDE-L10N.md) | Aktualisieren | Die aktive Vorgabe .NET 10/C# 14 ist überholt. Replace the obsolete .NET 10/C# 14 requirement. |
| [A11Y_IDE](intakes/active/Lastenheft_A11Y_IDE.md) | Aktualisieren | Terminal.Gui ist auf 2.6.0 gesetzt. Vorgänger und Archiv getrennt sichern. Use Terminal.Gui 2.6.0 and distinct predecessor and archive files. |
| [Options_Als_Parameter](intakes/active/Lastenheft_Options_Als_Parameter.md) | Abgegrenzt / Aligned | TP1 und TP5 bleiben getrennt. Für `--maxadr` gilt der IDE-Bereich 127 bis 32767 mit Standard 2047. Keep TP1 and TP5 separate. Match the IDE range of 127 through 32767 with a default of 2047. |
| [VM_CLI](intakes/active/Lastenheft_VM_CLI.md) | Erweitern | Die VM braucht beide Dateigenerationen. Cover both VM file generations. |
| [IDE-Erweiterung-Pl0Ide_PAsm_PCod](intakes/active/Lastenheft_IDE-Erweiterung-Pl0Ide_PAsm_PCod.md) | Erweitern | Ladeprüfung gemeinsam mit der VM-CLI verwenden. Share VM CLI load validation. |
| [PL0_Optimierung](intakes/active/Lastenheft_PL0_Optimierung.md) | Gesperrt | Optimierung kann Rundung und Fehler verändern. Block optimization until error and rounding rules are proved. |
| [CLR_Assembly](intakes/active/Lastenheft_CLR_Assembly.md) | Gesperrt | Das CLR-Ziel braucht eine eigene Entscheidung. CLR needs a separate decision. |
| [RL-SE-Checklist-Selbstpruefung](intakes/active/Lastenheft_RL-SE-Checklist-Selbstpruefung.md) | Erweitern | Drei Pakete erfordern eigene Belege. Trace all three packages. |
| [GSDB-Spec-Kit-Intensivpruefung](intakes/active/Lastenheft_GSDB-Spec-Kit-Intensivpruefung.md) | Erweitern | Erneut gegen 14 Presets und M1–M3 prüfen. Recheck 14 presets and M1–M3. |


## Prüfrahmen / Review criteria

Alle Schritte gelten ab dem ersten Ausbildungsjahr für Fachinformatik und beide kaufmännischen IT-Berufe. Nutze Deutsch vor Englisch auf B2-Niveau, erkläre Begriffe und zeige Abläufe mit Mermaid samt Textalternative. Prüfe WCAG 2.2 AA, Tastatur, Textdarstellung und bei Terminaländerungen VoiceOver auf macOS. Dokumentiere Schnittstellen in XML und Entscheidungen direkt im Code. Bei API- oder XML-Änderungen sind DocFX, Playwright/axe und lynx erforderlich. Für neue Logik xUnit-Tests erst rot, dann grün und Regression belegen. Produkt-TDD hier N/A bis zur nächsten Logikänderung. Dokumentiere jeden vollständigen Featurelauf separat.

*Start in training year one for IT specialists and both IT business occupations. Use German then English at B2, explain terms and pair Mermaid with text. Check WCAG 2.2 AA, keyboard, text and VoiceOver on macOS for terminal changes. Explain interfaces in XML and decisions in code. API or XML changes require DocFX, Playwright/axe and lynx. Show failing then passing xUnit tests and regression for new logic. Product TDD is N/A until logic changes. Report each completed feature run separately.*

NIST SSDF und CWE Top 25 gelten durchgehend. Prüfe beschädigte Eingaben, Überlauf, isolierte Aufrufe, Abbruch und vertrauliche Diagnoseinhalte. Nutze CAPEC für zentrale Risiken, OWASP SAMM für Verbesserungen, Cheat Sheets und Proactive Controls für Eingaben. Prüfe OpenSSF Scorecard für öffentliche Abhängigkeiten, SBOM für Lieferungen, VEX bei bekannten Schwachstellen und SLSA für Herkunft. ASVS ist N/A ohne Webdienst, AI-SBOM N/A bei reiner Werkzeugnutzung und Zero Trust N/A für lokale Kerne. Bei verteiltem Betrieb neu bewerten.

*Apply NIST SSDF and CWE Top 25 throughout. Test malformed input, overflow, call isolation, cancellation and diagnostic privacy. Use CAPEC for major threats, OWASP SAMM for improvement, Cheat Sheets and Proactive Controls for input, OpenSSF Scorecard for public dependencies, SBOM for deliveries, VEX for known vulnerabilities and SLSA for provenance. ASVS is N/A without web services, AI-SBOM for tools only and Zero Trust for local cores. Reassess distributed use.*

## Abgleich / Comparison

Lokale Registrierung und preset.yml mit GitHub-Releases am Stichtag verglichen. Keine Installation oder Änderung globaler Vorgaben. / Compared local registry and manifests with GitHub releases on the review date. No upgrade or global changes.

| Preset | Lokal / Installed | Release | Priorität / Priority |
|---|---|---|---:|
| [security-governance](https://github.com/hindermath/spec-kit-preset-security-governance/releases/tag/v0.7.5) | v0.7.5 | v0.7.5 | 10 |
| [secure-development-assurance-governance](https://github.com/hindermath/spec-kit-preset-secure-development-assurance-governance/releases/tag/v0.1.11) | v0.1.10 | v0.1.11 | 15 |
| [architecture-governance](https://github.com/hindermath/spec-kit-preset-architecture-governance/releases/tag/v0.6.6) | v0.6.6 | v0.6.6 | 20 |
| [isaqb-architecture-governance](https://github.com/hindermath/spec-kit-preset-isaqb-architecture-governance/releases/tag/v0.2.6) | v0.2.6 | v0.2.6 | 30 |
| [a11y-governance](https://github.com/hindermath/spec-kit-preset-a11y-governance/releases/tag/v0.4.7) | v0.4.7 | v0.4.7 | 40 |
| [cross-platform-governance](https://github.com/hindermath/spec-kit-preset-cross-platform-governance/releases/tag/v0.2.6) | v0.2.6 | v0.2.6 | 50 |
| [agent-parity-governance](https://github.com/hindermath/spec-kit-preset-agent-parity-governance/releases/tag/v0.4.6) | v0.4.6 | v0.4.6 | 60 |
| [model-routing-governance](https://github.com/hindermath/spec-kit-preset-model-routing-governance/releases/tag/v0.2.9) | v0.2.9 | v0.2.9 | 61 |
| [intake-authoring-governance](https://github.com/hindermath/spec-kit-preset-intake-authoring-governance/releases/tag/v0.3.14) | v0.3.14 | v0.3.14 | 64 |
| [intake-review-governance](https://github.com/hindermath/spec-kit-preset-intake-review-governance/releases/tag/v0.2.9) | v0.2.9 | v0.2.9 | 65 |
| [intake-sequencing-governance](https://github.com/hindermath/spec-kit-preset-intake-sequencing-governance/releases/tag/v0.2.14) | v0.2.14 | v0.2.14 | 66 |
| [autonomous-run-governance](https://github.com/hindermath/spec-kit-preset-autonomous-run-governance/releases/tag/v0.4.12) | v0.4.12 | v0.4.12 | 70 |
| [parallel-autonomous-run-governance](https://github.com/hindermath/spec-kit-preset-parallel-autonomous-run-governance/releases/tag/v0.2.13) | v0.2.13 | v0.2.13 | 80 |
| [project-statistics-governance](https://github.com/hindermath/spec-kit-preset-project-statistics-governance/releases/tag/v0.1.5) | v0.1.4 | v0.1.5 | 90 |

Secure Development Assurance und Projektstatistik liegen je eine Patchversion zurück. Die main-Regelabfrage zeigte Pull Request, Copilot-Review, Lösch- und Force-Push-Schutz, keine vorgeschriebenen Statusjobs. Keine Änderung der Schutzregeln. Die CI für Produktbuilds verwendet macOS, Ubuntu und Windows. Kompatibilitätsfehler getrennt bewerten. Sicherheits- und Integritätsjobs bleiben erforderlich. CI allein belegt keine native Abnahme.

*Assurance and statistics each lag one patch. The main rules query showed pull requests, Copilot review, deletion and non-fast-forward protection and no required status jobs. No changes to protection. Product CI uses macOS, Ubuntu and Windows. Distinguish compatibility failures from mandatory security and integrity checks. CI alone does not establish native acceptance.*

## Ergebnis / Outcome

11 geprüft, 21 ergänzt, 32 offen, 4 abgeschlossen. Der veraltete VM-Review und alte A11Y-Beleg bleiben historische Evidenz. Zusammen 55 offene Ziele. Die neue Serie prüft Dokumente. Produktabnahme, Paketlieferungen, Geräteprüfungen, IDE-Starts und Merge stehen aus. Nächster Kandidat nach gesondertem Auftrag: Constitution_Extensions.

*11 reviewed, 21 added, 32 open, 4 completed. The old VM review and A11Y receipt remain historical. Together 55 open items. Document review only. Product acceptance, package delivery, device checks, IDE launches and merge remain outstanding. Next candidate on separate request: Constitution_Extensions.*
