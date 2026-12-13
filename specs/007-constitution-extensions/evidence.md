# TP1-01 · Nachweise / Evidence

Basis / Baseline ca2ac685f3b1a4d1b7e00f1525315f9801b8821c · LocalImplementation · macOS arm64

T001 · `dotnet restore TinyPl0.sln --locked-mode` · Exit 0 · Gesperrte Paketversionen wiederhergestellt. / Locked dependencies restored.

T002 · IDE 1.7.981.157 · `dotnet test TinyPl0.sln --configuration Release --no-restore --collect:"XPlat Code Coverage" --logger trx --results-directory "$results"` · Exit 0 · TRX und Abdeckung lokal / TRX and coverage local.

## Deutsch

### Phase und Prüfbasis

- Phase `implement`, Lauf `22be7f17-3c7b-4dc9-bbbb-ab5ab8490dbd`, Versuch `e25448b2-42e8-41fc-8c05-8601165f5a8f`. Branch `codex/007-constitution-extensions`. Neun akzeptierte Eingaben, sieben Vorgängerergebnisse samt Payload und die ursprüngliche Aufgabenliste stimmten mit ihren Hashes überein. Laufzustandsvalidator und PowerShell-Voraussetzungsprüfung liefen mit Exit 0. Die Anforderungscheckliste enthält 10 von 10 erledigte Punkte.
- `uname -srm` meldete `Darwin 27.2.0 arm64`. `dotnet --info` meldete Apple Silicon macOS 27.2, SDK 11.0.101 und Runtime 11.0.1. `global.json` bindet .NET 11 und `Directory.Build.props` C# 15. C# erfüllt für verwalteten Code die Regel zur Speichersicherheit. Alle drei IDE-Versionsfelder standen beim gelieferten Lauf auf `1.7.981.157`. Minor 7 bezeichnet das Feature. Patch 981 entspricht dem protokollierten Git-Zähler. Der Build-Zähler stieg von 156 auf 157. Diese Phase verwendete die vorhandenen Release-Dateien und startete keinen neuen Build oder Test.
- Basisrevision `ca2ac685f3b1a4d1b7e00f1525315f9801b8821c`. Der SHA-256 des [Gate-Vertrags](gate-requirements.json) lautet `28a89313b30802eff5aba5be8fceb411ca7d0dfb78027855e487175b335ad52d`. Diese beiden Werte und die Dateihashes unten binden die primären Nachweiszeilen an den geprüften Arbeitsstand.

### Regression und Kompatibilität · T002

- Der gelieferte Testlauf hatte **400/400 bestanden, 0 Fehler und 0 übersprungen**. Die 41 Katalogausführungen umfassen 39 Extended- und zwei Classic-Fälle. Der Katalogtest verwendet Dialekt, Optionen und erwartete Ergebnisse je Fall. `All_Compile_Success_Cases_Match_Golden_Code` vergleicht die 21 erfolgreichen Fälle mit ihren Referenz-P-Code-Dateien. Der TRX bestätigt außerdem Modulgrenzen, Serializer, VM und Diagnosen.
- Coverlet meldete 2 411 von 3 246 Zeilen (**74,27 %**) und 1 157 von 1 628 Zweigen (**71,06 %**). Das Zeilenminimum von 70 % ist erreicht. Das Ziel von 80 % blieb offen.
- `dotnet run --project src/Pl0.Cli --configuration Release --no-build -- run "$sample"` ergab im Dialekt Extended `5, 1, 1` (Exit 0). Dieselben Werte ergaben sich mit `2 [ 2` und `3 ] 3`. Der vorhandene Fall `tests/data/pl0/valid/compat_relop_brackets.pl0` ergab `1, 1` (Exit 0). `--list-code` zeigte `opr 0 13` und `opr 0 11`.
- Die Standardoptionen der Compiler-API, CLI und IDE verwenden Extended, Infix und `Int32`. Die Classic-Katalogfälle weisen `?` und `!` mit E19 ab. Der IDE-Test `OpenCompilerSettingsDialog_Changes_Options_For_Next_Compile` belegt die Wirkung der bestätigten Dialektwahl. Der echte Dialog startete ebenfalls mit Extended. Die VM verwendet P, B und T. Der Quellabgleich bestätigte `0 Lit, 1 Opr, 2 Lod, 3 Sto, 4 Cal, 5 Int, 6 Jmp, 7 Jpc`. Die Serializer-Tests lesen `Inc`, schreiben `Int` und prüfen den Dateirundlauf. Der CLI-Kontroll-P-Code lief mit `run-pcode` (Exit 0, `5, 1, 1`). VM-Tests belegen `Run`, den Startzustand nach `Initialize` und Einzelbefehle mit `Step` nach dem [Host-Vertrag 006](../006-embeddable-vm-nuget/contracts/host-api.md).

### Fehlerpfade und Entwurf · T003

- `dotnet run --project src/Pl0.Cli --configuration Release --no-build -- compile "$sample" --out "$control"` erzeugte eine eigene P-Code-Datei (Exit 0). Der getrennte Aufruf mit `--out "$sentinel" --unknown` lieferte eine Diagnose auf stderr und Exit 99. Die vorbereitete Datei enthielt weiterhin `keep`. Die künftigen Optionen `--numeric=float64` und `--notation=rpn` wurden heute jeweils als unbekannt mit Exit 99 abgewiesen. Die Hashes blieben unverändert.
- Im echten Terminal.Gui-Dialog der vorhandenen IDE bestätigte ein lokaler `expect`-Ablauf Classic und öffnete die Einstellungen erneut. Nach Eingabe von `MaxLevel=-1` blieb der Dialog beim Drücken von OK geöffnet und zeigte den ungültigen Entwurf weiter an. „Zuruecksetzen“ zeigte Extended. Nach „Abbrechen“ und erneutem Öffnen war Classic gewählt. IDE und Ablauf beendeten sich mit Exit 0. Der Mitschnitt bei 134 × 34 Zeichen belegt den Zustand. Ein sichtbarer IDE-Fehlertext wurde dabei nicht bestätigt. Menüs und Dialogaktionen wurden per Tastatur bedient, das Zahlenfeld per Zeiger fokussiert.
- `shasum -a 256 "$sample" "$sentinel"` ergab vor und nach CLI- und IDE-Prüfung dieselben Werte. Quelle `b8f08075fb807a8581ff7b58743375fb86add91c1e23788d09e6628da245bf36`. Ausgabe `6ca7ea2feefc88ecb5ed6356ed963f47dc9137f82526fdd25d618ea626d0803f`. Die IDE-Prüfung testete den Einstellungsdialog. Der CLI-Lauf prüfte das vorbereitete Ausgabeziel direkt.
- Der Entwurfsabgleich nach AC3 und AC4 deckt beide Beispieloptionen je CLI, IDE und API ab. Die [Kurzanleitung](quickstart.md) beschreibt Standard, Auswahl, bestätigten Sitzungszustand oder Aufruferbindung, Abschalten, ungültigen Wert und ungültige Kombination. Sie nennt die Vertragsfolgen für Grammatik, Zahlentyp, P-Code, VM, Dateien und öffentliche Aufrufe. Produktnachweise für künftige Werte folgen in den jeweiligen Aufträgen. [Entwurfsvertrag](contracts/extension-selection.md)

### Regelabgleich und Textzugang · T004 und T005

- Das lesende `git diff` und der Inhaltsvergleich bestätigten dieselbe TP1-01-Regel einzeln in `AGENTS.md`, `CLAUDE.md`, `GEMINI.md`, `.github/copilot-instructions.md` und `.github/agents/copilot-instructions.md`. `constitution.md` und `.specify/memory/constitution.md` sind bytegleich. [Grammatik](../../docs/LANGUAGE_EBNF.md) und [VM-Befehlssatz](../../docs/VM_INSTRUCTION_SET.md) stimmen mit Standard und Kompatibilitätsvertrag überein. In den gepflegten Spec-, Plan-, Aufgaben- und Agentenvorlagen sowie den Spec-Kit-Einstiegen fand der Abgleich keine widersprechende Projektregel. Die allgemeinen Vorlagen brauchen keine TP1-01-spezifische Änderung. [Vorlage für Agentenparität](../../.specify/presets/agent-parity-governance/templates/agent-parity-checklist-template.md)
- Der Mac-Textcheck prüfte Überschriften, lokale Linkziele, Deutsch vor Englisch und die Reihenfolge der Rechenübung. `pandoc` und `lynx -dump` lieferten lesbare Textfassungen der Kurzanleitung, Grammatik und VM-Seite. Die Übung und die Dialogschritte lassen sich im Text nachvollziehen. Texte und Zahlen tragen die Bedeutung. L1 ist behoben. Minor und Patch werden gesetzt, nur Build wird erhöht. Geltung sind die anwendbaren Kriterien von WCAG 2.2 AA für diese Markdown-Änderung. Eine Prüfung mit Braille-Hardware oder VoiceOver war nicht Teil dieses Textchecks. TinyPl0-Maintainer prüfen bei einer Änderung der Oberfläche oder des Veröffentlichungsformats erneut.

### Lieferkette, Sicherheit und Integrität · T001 und T006

- Der Projekt-, Lockfile- und CI-Vergleich gegen HEAD ergab bei der IDE nur die drei Versionsfelder. Die fünf NuGet-Lockfiles und Paketbindungen blieben gleich. `Terminal.Gui 2.6.0` und `Terminal.Gui.Editor 2.5.7` entsprechen dem Auditnachtrag vom 24. November. Der Projektpin `Microsoft.Build.Tasks.Git 11.0.100` bleibt an den bestehenden Paketstand gebunden. Die ursprüngliche Wiederherstellung aus dem gelieferten Log hatte Exit 0. Ihre erzeugten Assets enthielten auch einen konfigurierten Remote-Quelleneintrag.
- Der zusätzliche Offline-Nachweis verwendete `MSBUILDUSESERVER=0 dotnet restore TinyPl0.sln --locked-mode --configfile "$offline_config" --artifacts-path "$temp_artifacts" --no-http-cache --disable-build-servers -m:1 -p:NuGetAudit=false`. Eingabe waren die fünf bestehenden Projekte, ihre Lockfiles, der lokale Paketcache und die lokalen SDK-Pakete. Die temporäre Konfiguration leerte Paket- und Auditquellen. Die erzeugten Assets zeigen nur lokale SDK-Pakete als Quelle. Soll und Ist sind fünf erfolgreiche Wiederherstellungen (Exit 0). Die macOS-Meldung `CSSM_ModuleLoad` unterbrach den Restore nicht.
- Der separate Offline-Abgleich mit `pwsh -NoProfile -File "$probe/audit-cache.ps1"` prüfte 34 eindeutige Paketversionspaare aus fünf Lockfiles gegen beide lokalen NuGet.org-Advisory-Seiten vom 12. Dezember 2026, 05:31:20 UTC. NuGet-Versionierungsregeln ergaben null Treffer (Exit 0). Der ältere Auditnachtrag belegt die Aufnahmeentscheidung. Der aktuellere Cache belegt den verfügbaren Schwachstellenstand. Ein Vergleich mit neuesten Paketversionen braucht einen passenden lokalen Paketfeed und war hier außerhalb des belegten Umfangs. [Abhängigkeitsaudit](../../docs/security/dependency-audit.md) · [Lieferkettennachweis](../../docs/security/supply-chain-evidence.md)
- NIST SSDF bindet Revision, Arbeitsdateien und Prüfartefakte. Die CWE-Top-25-Prüfung nutzt synthetische Eingaben, bestehende Grenztests und den Fehlerlauf. Der Serializer gibt keine Steuerzeichen in Diagnosen zurück. Ganzzahldivision meldet Überlauf kontrolliert. VM-Tests prüfen Aufrufgrenzen, getrennte Ausführungszustände und Abbruch vor oder während der Ausführung. CLI und IDE belegen Dateierhalt und begrenzte Fehlermeldungen im geprüften Ablauf. OWASP Cheat Sheet Series und Proactive Controls dienen als Prüfhilfe. SAMM und OpenSSF Scorecard gehören zur Projektpflege. [Sicherheitscheckliste](../../docs/security/security-checklist.md) · [Sicherheitsdokumente](../../docs/security/)

### Primäre Gate-Nachweise / Primary gate evidence

Gemeinsame Bindung sind der oben genannte SHA-256 des Gate-Vertrags, die Basisrevision, die Arbeitsdateihashes unten und Apple Silicon macOS 27.2 mit .NET 11 und C# 15. Jede Zeile ist ein primärer Nachweis. / Each row is primary evidence tied to the gate contract hash and base revision above, the working file hashes below and the same Mac platform.

| Gate-ID | Nachweis / Evidence | Ergebnis / Result |
|---|---|---|
| TP1-01-MAC-REGRESSION | T002 · Release-`dotnet test TinyPl0.sln` · TRX, Katalog, Referenz-P-Code und Coverlet | Pass · Exit 0 · 400/400, 41/41, 21 Referenzen, 74,27 % Zeilen |
| TP1-01-COMPATIBILITY | T002 · `dotnet test`, CLI ohne Build, Opcode- und Host-Vertrag / CLI without build, opcode and host contracts | Pass · `5, 1, 1` auch bei Gleichheit / also for equality · `1, 1` Klammerfall / bracket case · acht Opcodes / eight opcodes |
| TP1-01-INVALID-AND-CANCEL | T003 · `compile --out "$sentinel" --unknown`, echter IDE-Dialog, `shasum -a 256` / live IDE dialog | Pass · CLI Exit 99 wie erwartet, IDE Exit 0, Classic bestätigt, beide Hashes gleich / CLI exit 99 as expected, IDE exit 0, Classic confirmed, both hashes match |
| TP1-01-RULE-PARITY | T004 · `git diff`, zwei Konstitutionen, fünf Agentenpfade, Grammatik, VM und AC3/AC4 / two constitutions, five agent paths, grammar, VM and AC3/AC4 | Pass · Exit 0 · 5/5, Spiegel bytegleich / mirror byte-identical |
| TP1-01-TEXT-A11Y | T005 · `pandoc`, `lynx -dump`, `quickstart.md`, Link- und Textprüfung / link and text review | Pass · Exit 0 · lineare, zweisprachige Übung, L1 behoben / linear bilingual exercise, L1 resolved |
| TP1-01-SECURITY-INTEGRITY | T006 · `scan-agent-secrets.ps1 -FailOnHigh`, zusätzlicher Scan, TRX und `shasum -a 256` / additional scan, TRX and hashes | Pass · Exit 0 · kein High-Befund / no high finding |
| TP1-01-SUPPLY-CHAIN | T001 · `git diff`, `dotnet restore --locked-mode`, Abgleich des lokalen Advisory-Cache / local advisory cache comparison | Pass · Exit 0 · 5/5 Projekte, 34 Paketversionspaare, 0 Treffer / projects, package-version pairs, advisory matches |
| TP1-01-PUBLIC-API-DOCFX | Regeltext / Rule text | N/A · Bei API-/XML-Änderung oder DocFX-Regeneration erneut prüfen / Recheck on API or XML changes or DocFX regeneration |
| TP1-01-TEST-FIRST | Regeltext und Bestandstests / Rule text and existing tests | N/A · Rot, Grün und Regression bei geänderter Logik / Red, green and regression when logic changes |
| TP1-01-RELEASE-AND-REMOTE | Lokale Implementierungsphase / Local implementation phase | N/A · SBOM, SLSA und Lieferung bei Paket-, CI- oder Remote-Auftrag / SBOM, SLSA and delivery for package, CI or remote work |
| TP1-01-ARCHITECTURE-SERVICES | Lokale Vertrauensgrenzen und Architektur / Local trust boundaries and architecture | N/A · ASVS samt Level, CAPEC und Bedrohungsmodell, S-ADR, Zero Trust, C3A und C5 bei Dienst-, Architektur- oder Bereitstellungsänderung prüfen / Recheck on service, architecture or deployment changes |
| TP1-01-COMPONENT-DISPOSITION | Entwicklung mit KI-Werkzeug / AI development tooling | N/A · VEX bei Komponentenbefund, AI-SBOM bei KI im Produkt oder Betrieb / VEX for component findings, AI-SBOM for AI in production |

Optionale Plattformen Windows, WSL2/Ubuntu und Linux wurden in dieser lokalen Phase nicht ausgeführt. Skriptparität, Cmdlet, Manpage und Trockenlauf sind bis zu einer Werkzeugänderung `N/A`. Statistikpflege benötigt einen eigenen Auftrag. Die Abdeckungsvorgabe von 80 % ist ein Ziel. TinyPl0-Maintainer prüfen sie bei der nächsten Logikänderung erneut. Die sichtbare Rückmeldung im IDE-Dialog und der Zugang zum Zahlenfeld per Tastatur sind Beobachtungsgrenzen dieser Prüfung. Bei der nächsten Änderung am Dialog erneut prüfen.

## English

- **Phase and baseline.** The state validator and PowerShell prerequisite check passed. All nine accepted input hashes, seven predecessor result and payload pairs and the original task manifest matched. The requirements checklist had 10 of 10 items complete. Apple Silicon macOS 27.2, .NET SDK 11.0.101 and C# 15 match the project baseline. The supplied Release run used IDE version `1.7.981.157` in all three version fields.
- **T001.** The supplied locked restore passed. A separate local-only locked restore used the package cache and SDK packages, and verified all five lockfiles (exit 0). The project comparison found only three IDE version field changes. The offline NuGet.org advisory snapshot dated December 12, 2026 matched none of 34 locked package and version pairs. The November 24 audit addendum supplies the prior dependency approval. A suitable local feed would be needed to compare latest package versions.
- **T002.** The supplied TRX shows 400 of 400 tests passed, with all 41 catalog cases using their recorded options (39 Extended and two Classic), 21 golden P-code comparisons, architecture, serializer and VM checks. Coverlet shows 74.27% line coverage and 71.06% branch coverage. Line coverage meets the 70% minimum and falls below the 80% target. The CLI arithmetic and equality exercises returned `5, 1, 1`. The catalog bracket program returned `1, 1` and listed both expected instructions. The default uses Extended, infix and `Int32`. Explicit Classic rejects `?` and `!`. The eight opcode values, `Inc` read alias, existing source and P-code use, and `Run`, `Initialize` and `Step` have regression or direct check evidence. No build or test was repeated for this phase.
- **T003.** The valid CLI compile wrote a separate control file. The unknown option and both future example flags returned exit 99 and a diagnostic on stderr. In the live IDE dialog, OK rejected `MaxLevel=-1` by keeping the dialog open. Reset showed Extended, and cancel followed by reopening showed the previously confirmed Classic. The IDE exited 0. The source and prepared output hashes match the before values. The terminal transcript confirms the dialog state. The visible validation message and keyboard focus of the numeric field were outside the observed proof. The quickstart demonstrates future selection, cancellation, reset and contract effects for CLI, IDE and API. Those example features are unavailable today.
- **T004–T005.** Both constitutions match byte for byte, and five of five agent files carry the same TP1-01 rule. Grammar and VM reader paths agree. Generic Spec Kit templates and entry points had no conflicting project rules. The Mac text review used local Markdown link checks and linear `pandoc` and `lynx` output. The quickstart uses German first and English second, covers the first-year audience, and clarifies the IDE version rule from analysis item L1. The checks cover applicable text criteria from WCAG 2.2 AA. They are limited to the documented review paths.
- **T006.** NIST SSDF informs the revision and hash binding. CWE Top 25 informs the checks for validation, overflow, call isolation, cancellation, file preservation and safe diagnostics. The secret checks cover tracked files and new untracked evidence. The table records the seven required gates and five conditional cases. Windows, WSL2/Ubuntu and Linux were optional and did not run. TinyPl0 maintainers can recheck coverage at the next logic change and the visible message and keyboard field focus at the next dialog change.

### Reproduzierbare Nachweise / Reproducible evidence

Die sechs Aufgaben wurden nach den Prüfungen abgehakt. Der Rückvergleich mit dem akzeptierten Aufgabenhash bestätigt, dass sich nur die sechs Kontrollkästchen geändert haben. Die Schemaprüfung des temporären Gate-Nachweises meldete Exit 0 und `Pass` für zwölf primäre Einträge, sieben Pflichtprüfungen und fünf begründete `N/A`-Fälle. / All six tasks were checked off after verification. The accepted task hash confirms that only six checkboxes changed. The temporary gate snapshot passed schema validation for twelve primary entries, with seven required checks and five justified `N/A` cases.

`pwsh -NoProfile -File scripts/scan-agent-secrets.ps1 -FailOnHigh` und `gitleaks dir --redact --no-banner --log-level warn --exit-code 2 specs/007-constitution-extensions` ergaben Exit 0. Der erste Scan deckt getrackte Dateien und Agentenflächen ab. Der zweite deckt die unversionierten Feature-Dateien ab. Der Agentencheck meldete vorhandene Hinweise der Stufen medium und low außerhalb der geänderten Flächen. / Both commands returned exit 0. The first covers tracked files and agent surfaces. The second covers untracked feature files. The agent check reported existing medium and low observations outside the changed surfaces.

SHA-256-Werte aus `shasum -a 256`. Artefakte des Koordinators liegen unter `/private/tmp/tp101.wBYoPv`. Die übrigen temporären Prüfdaten liegen im unten genannten Prüfverzeichnis. / SHA-256 values from `shasum -a 256`. Coordinator artifacts are under `/private/tmp/tp101.wBYoPv`. Other temporary check data is in the verification directory below.

Prüfverzeichnis / Verification directory `/private/tmp/tp101-implement.XfkvO0DV`.

| Geprüfte Arbeitsdatei / Checked working file | SHA-256 |
|---|---|
| `constitution.md` | `432ec9d9128e2c460ba8c28f8b3675008f5d04e04fb64ad009983ffe7d846115` |
| `.specify/memory/constitution.md` | `432ec9d9128e2c460ba8c28f8b3675008f5d04e04fb64ad009983ffe7d846115` |
| `AGENTS.md` | `b770ae8499d8942759b33a502be0bb80b3fc9e3c881af9b97f4a72268967ff40` |
| `CLAUDE.md` | `a82fa87a9f208aa3bc9712878c3672d6e0403b91343fe38fe416036f185e8294` |
| `GEMINI.md` | `86e6b9ca1b8e86547455e00ee29dadb5d9d35c323a01d12261f4d18c9d89335a` |
| `.github/copilot-instructions.md` | `21a34019e7f5d24c8fb45b6ca796bd838205a49f5c61a609362a500706d78432` |
| `.github/agents/copilot-instructions.md` | `4d4fff14bfdc40dc48f22044ac10346546fadba24c25998cb224efdc6fab95b4` |
| `docs/LANGUAGE_EBNF.md` | `45e63779aac2006a15d1b7a9ceb232c93a46187952f5c8763d5529e7660c5e67` |
| `docs/VM_INSTRUCTION_SET.md` | `6afed5aa9ae4f1c7ddb3fe55fdc03184ef257536adf58582d76d5a392d94a075` |
| `src/Pl0.Ide/Pl0.Ide.csproj` | `260270b976512ab5c1c0969655e242bc3c9fe433c60ac9d4dafe808806d61714` |
| `specs/007-constitution-extensions/quickstart.md` | `8b7498a4ad2e8a7592c539594f3de28f9c9d33b22d2086dd5ac23025bf05f3ce` |
| `specs/007-constitution-extensions/tasks.md` | `aaa63f12d5c1faba728f871ddb85e91c016e4d1312d5fee0d1a282d19b10f946` |
| `tests/data/expected/catalog/cases.json` | `01db25c1c7d2e92da2af7325dfd4643e737065f73204ead2133c402a9794be33` |
| `src/Pl0.Core/packages.lock.json` | `b3c5e4a8ca8e8e9b867124355fd997226d6a45ef7924fb06460bf389050392c5` |
| `src/Pl0.Cli/packages.lock.json` | `7fcd205618ba880a901dfe4d41179a389c331ef96adcfa7b8ed3483e88584511` |
| `src/Pl0.Ide/packages.lock.json` | `9f4ca7d433c68fc9f728697298907046a8749e066b6b7dbedf5f7f53c469b91f` |
| `src/Pl0.Vm/packages.lock.json` | `2ffd6fb6121971816a7c4bc4c695a2686c52fa3f4cb4ebe4b8362c97ca3ff032` |
| `tests/Pl0.Tests/packages.lock.json` | `15634032f3514048405e57ddb8b4d139e7c5054e611db122f2317579a6920999` |

| Prüfartefakt / Verification artifact | SHA-256 |
|---|---|
| `restore.log` | `b36d79844b5ae620ec9e2c472496bfc47c9602cb739e2176073d2cbb38036420` |
| `tests.log` | `130dd15e3dd81ec4924040655de41a456e0c652c4a3e698177c08cbf7ae6393c` |
| `results/_Mac-mini_2026-12-13_10_13_38_net11.0.trx` | `6d3529fdd75287f03d5e4d3af86bbed1b3a3097bdf3d7daac1ec2e6488add226` |
| `results/6b96e4c1-f4ea-4bc8-926a-e63af89c0177/coverage.cobertura.xml` | `37fedae497386061a1988e4178f5b85c493c3753b3ba93ebacc2775f2de81529` |
| `restore-isolated.log` | `a9e405fb9264913c7634cd4f15388365c7fc6e2a1d3530c4c3bd4538e8ade5f4` |
| `audit-cache.log` | `f8ab7f49085dc0382308b9883e4f3166f06f2ed12fb8e041c734836d8e9dd7c4` |
| `ide-dialog.log` | `76a175a29d1db16315178c908610ceacf2e6d0f8af75bea95ad9a31c9d24deda` |
| `invalid.stderr` | `c96ea8a74529db5f8758b16e92c418e84d7e9434e9c21fc220bb418b7fc5734f` |
| `brackets.stderr` | `a54d26aafc4fbac9a0482f9d8310cdf0280b5e6f0f0ce56db617ebc0da324f8e` |
| `after-cli.sha256` | `a41fcb16f9dbb8c924cd0993c47e5e9b8f45e55bf7b4dea614063feea19ac12b` |
| `after-ide.sha256` | `a41fcb16f9dbb8c924cd0993c47e5e9b8f45e55bf7b4dea614063feea19ac12b` |
| `quickstart.md.txt` | `adf68fff0391e7ea405ed7e5f47862438354408f2dee0252ee36b626b4820a53` |
| `scan-agent-secrets.log` | `b72859ee111ae0d803c669976c549b22075b65bd6a23817808c6aa66a1fc169f` |
| `gate-evidence.json` | `e134d59afbd3dbebe45147e1cf40564a5c1746639338202136aa4f366ffa3e0b` |
| `src/Pl0.Cli/bin/Release/net11.0/Pl0.Cli.dll` | `38a1a67da213715799e0bdaff84ffe22bb3724d1b6cf7a7b6b00ae1ecfd3691f` |
| `src/Pl0.Cli/bin/Release/net11.0/Pl0.Core.dll` | `a2e4c782fb7d99c4a441257a0b0995cc54b7810d7c867a08a2b2550644fc62f8` |
| `src/Pl0.Cli/bin/Release/net11.0/Pl0.Vm.dll` | `870b943a162a5c34d4bb3869df143b480a0edd5846cfb5e48f62943419fe71c9` |
| `src/Pl0.Ide/bin/Release/net11.0/Pl0.Core.dll` | `a2e4c782fb7d99c4a441257a0b0995cc54b7810d7c867a08a2b2550644fc62f8` |
| `src/Pl0.Ide/bin/Release/net11.0/Pl0.Ide.dll` | `6eaaad9bf8d479b70c199e05a3e1bb1eddd9d3d8a95e4c4a1a2d7c47e4d70528` |
| `src/Pl0.Ide/bin/Release/net11.0/Pl0.Vm.dll` | `870b943a162a5c34d4bb3869df143b480a0edd5846cfb5e48f62943419fe71c9` |
| `tests/Pl0.Tests/bin/Release/net11.0/Pl0.Tests.dll` | `f0570ec6a0285d91a5fdda3d1acb9240cc12bc021cef7693a6c99f317d453835` |

Ein erster, isolierter Offline-Restore-Versuch endete mit Exit 1 nach einer MSBuild-Server-Zeitüberschreitung. Die erfolgreiche Wiederholung oben schaltete den Build-Server aus und schrieb ihre Assets in ein eigenes temporäres Verzeichnis. / An initial isolated offline restore ended with exit 1 after an MSBuild server timeout. The successful retry above disabled the build server and wrote its assets to a separate temporary directory.
