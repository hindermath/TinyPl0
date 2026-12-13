# TP1-02 · Prüfnachweise / Evidence

## Ausgangspunkt / Baseline

Revision `564894b5ad994fdbca900b5d5236d51a051f89cd` · macOS arm64 · .NET 11.0.101 · C# 15 · [Einzelprüfung / Intake review](../../requirements/intakes/series/tinypl0-delivery/intake-review-result.json)

Vor der ersten Änderung bestanden 400 von 400 Tests mit Release und gesperrter Wiederherstellung. Ein getrennt kompilierter Aufrufer erfasste 41 Übersetzungen. 20 scheiterten wie erwartet. Die 21 Läufe endeten 18-mal regulär und jeweils einmal mit Rechenfehler, Eingabeende und Formatfehler. Der Vergleich umfasst die Diagnosenummern, den erzeugten P-Code der Läufe, Ausgaben, Zähler, Register und alle Stapelplätze. SHA-256 der lokalen Referenzdatei `cf52e3f3797caa33c0ec7ee6ec4fe5d5aa87fc08f35a47b828517425b238bccd`.

Before the first change, 400 of 400 tests passed in Release with locked restore. An independently compiled caller captured 41 compilations including 20 expected failures. Of 21 runs, 18 halted normally and one each ended with an arithmetic fault, end of input or format error. Compare diagnostic codes, emitted P-code for runnable cases, output, counts, registers and every stack slot against the local digest above.

## Lieferung / Delivery

Der Koordinator erfasst die Prüfungen für den genauen PR-Stand vor und nach dem Merge in `evidence/pre-merge.json` und `evidence/post-merge.json` beim Serienabschluss. Keine Paketveröffentlichung. / The coordinator records checks for the reviewed revision before and after the merge in those files during series closeout. No package publication.

## Implement · TP1-02 · 2026-12-13

Versuch / Attempt `ab8cd8f4-d5c9-4609-8eca-698f4227334f` · Implement/Active ·
[Aufgaben / Tasks](tasks.md) · [Vertrag / Contract](contracts/numeric.md)

Neun Eingaben und die ursprüngliche Aufgabenliste stimmten mit den Prüfsummen
des Laufs überein. Alle 14 Prüfpunkte waren abgehakt. Die sechs Aufgaben
betreffen die lokale Umsetzung. Die zehn Lieferprüfungen bleiben beim Koordinator.

Nine input hashes and the initial task list matched the run state. All 14
checks were marked done. The six tasks cover local implementation. The
coordinator retains all ten delivery gates.

### Befehle und Version / Commands and version

`Version`, `AssemblyVersion`, `FileVersion` vor jedem Build/Test auf
`1.8.991.N` gesetzt. Start gemäß Auftrag nach .160, lokale Datei zunächst .159.
Endstand **1.8.991.176**. Die folgenden drei Testbefehle endeten jeweils mit
Exit 1 vor der Testausführung. Bei .161 blockierte die Sandbox die benannte
MSBuild-Pipe, bei .162 und .174 den lokalen VSTest-Socket
(`System.Net.Sockets.SocketException (13): Permission denied`, `Socket.Bind`).
Kein fachliches Rot. Kein erfolgreicher XPlat-Lauf.

All three fields advanced before each build/test from the instructed .160
baseline through .176. The file initially showed .159. The three commands
below exited 1 before tests started. Sandbox restrictions blocked the MSBuild
pipe and then the VSTest socket. These failures do not count as red tests.
XPlat did not complete.

```powershell
# 161
dotnet test TinyPl0.sln -c Release --no-restore --filter 'FullyQualifiedName~VmCompatibilityTests'
# 162
dotnet test TinyPl0.sln -c Release --no-restore --filter 'FullyQualifiedName~VmCompatibilityTests' -m:1 -p:UseSharedCompilation=false
# 174
dotnet test TinyPl0.sln -c Release --no-restore --collect:"XPlat Code Coverage" --logger trx -m:1 -p:UseSharedCompilation=false
```

.163–.173 und .175–.176 jeweils mit nachstehendem Release-Build, Exit 0.
Lokaler Ersatz ab .162 im Testausgabeverzeichnis. Der temporäre, mit dem
SDK kompilierte Aufrufer `Local.dll` nutzt xUnit 2.9.3
(`XunitTestFramework`, Find und RunTests im selben Prozess). Argumente
filtern den Anzeigenamen, ohne Argument laufen alle Tests. Keine neue
Abhängigkeit. Die Helfer im ignorierten Buildverzeichnis sind lokal.
In einer Umgebung mit Socket-Zugriff gelten die [Standardbefehle](quickstart.md).

Builds .163–.173 and .175–.176 used the following Release command and exited
0. From .162 the temporary SDK-compiled runner used xUnit discovery and
execution in process. Arguments select display names. No arguments run all
tests. Helpers stay in the ignored build directory. Use the linked standard
commands on a host with sockets.

```powershell
dotnet build TinyPl0.sln -c Release --no-restore -warnaserror:CS1591 -m:1 -p:UseSharedCompilation=false
Push-Location tests/Pl0.Tests/bin/Release/net11.0
dotnet exec --depsfile Pl0.Tests.deps.json --runtimeconfig Pl0.Tests.runtimeconfig.json Local.dll FirstProtectedStore
dotnet exec --depsfile Pl0.Tests.deps.json --runtimeconfig Pl0.Tests.runtimeconfig.json Local.dll VmFrameAccessTests
dotnet exec --depsfile Pl0.Tests.deps.json --runtimeconfig Pl0.Tests.runtimeconfig.json Local.dll VmNumericTransportTests
dotnet exec --depsfile Pl0.Tests.deps.json --runtimeconfig Pl0.Tests.runtimeconfig.json Local.dll CatalogCasesTests
dotnet exec --depsfile Pl0.Tests.deps.json --runtimeconfig Pl0.Tests.runtimeconfig.json Local.dll VmCompatibilityTests
dotnet exec --depsfile Pl0.Tests.deps.json --runtimeconfig Pl0.Tests.runtimeconfig.json Local.dll ArchitectureGuardTests
dotnet exec --depsfile Pl0.Tests.deps.json --runtimeconfig Pl0.Tests.runtimeconfig.json Local.dll
Pop-Location
pwsh -NoProfile -File tests/Pl0.Tests/bin/Release/net11.0/Measure.ps1
```

### T001–T005 · Rot und Grün / Red and green

Die Tabelle nennt die Argumente des lokalen Aufrufers. Fehlerzahlen stehen vor
der Gesamtzahl. / Arguments below select local tests. Counts show failures
over total tests.

| N | Auswahl / Selection | Exit | Fehler / Failures |
|---|---|---:|---:|
| 162 | VmCompatibilityTests, CatalogCasesTests einzeln / separately | 0, 0 | 0/2, 0/44 |
| 163 | FirstProtectedStore | 1 | 1/1 |
| 164 | FirstProtectedStore | 0 | 0/1 |
| 165 | A | 1 | 16/149 |
| 166 | A VmCompatibilityTests | 0 | 0/151 |
| 167 | B | 1 | 4/6 |
| 168 | B VmCompatibilityTests VmFrameAccessTests | 1 | 2/14 |
| 169 | B VmCompatibilityTests VmFrameAccessTests | 0 | 0/14 |
| 170 | B VmFrameAccessTests | 1 | 2/15 |
| 171 | B VmFrameAccessTests | 0 | 0/15 |
| 171 | alle / all | 0 | 0/415 |
| 172 | B VmFrameAccessTests | 1 | 2/19 |
| 173 | B VmFrameAccessTests | 0 | 0/19 |
| 175 | alle / all | 0 | 0/421 |
| 176 | alle / all | 0 | 0/423 |

- A = `VmFrameAccessTests VmExecutionBoundaryTests SteppableVirtualMachineTests VirtualMachineParityTests VmExecutionKernelCoverageTests L10nTests`
- B = `VmNumericTransportTests VirtualMachineResourceBoundaryTests`

1. **T001** Vor VM-Änderungen und nachher stimmte der Hash oben in beiden
   Modi. Die Tests verwenden Optionen und Eingaben der Katalogsuite.
   41 Übersetzungen, 20 erwartete Fehler ohne Lauf, 21 vollständige Endzustände.
   Drei freie Plätze und 7 + 2 → einmal 9 mit `Halted` separat bestätigt.
2. **T002/T003** `Int 0 3, Lit 0 7, Sto 0 2` mit Protokoll ergab zunächst
   `RuntimeFault/Running`. Der gleiche Test ergab danach zweimal `StackFault`,
   genau eine 99, P=2, B=1, T=4, Zähler 3. Keine Änderung der Plätze, kein
   Lesen, Schreiben oder Entfernen. Weitere Schritte wiederholen das Ergebnis.
   .165 zeigte zu späte Fehler (P=4 statt 2) und Zugriffe auf aktive Rahmen.
   .166 bestätigte alle neun Plätze, beide Umwege, fehlende Operanden,
   Adressüberlauf und Freigabe. Nach `Cal 0 2` scheitert `Lit` bei P=2,
   Zähler 2. .172/.173 trennen geteilte Reservierung und drei Datenwerte
   sowie den geschützten Platz vom Überlauf in beiden Sprachen.
3. **T004** Ohne typisierten Zugriff kam 211 statt regulärem Ende, 97, 99
   oder 210. .168 deckte einen Zählfehler im Test auf. Der Abruf an P=7 ist
   der sechste. Die Sollzähler bis P=10 wurden berichtigt. .169 bestätigt
   genau einmal `double 3.75` über Platz 10, Rückwege (5,4,6), (2,1,3)
   und anschließend Int32. Format 97, Ende 98, Abbruch 210 vor Abruf,
   Hostfehler 211 auch bei Protokoll auf Platz 4. Keine Teilausgabe oder
   privaten Fehlertexte. Keine Datei oder Einstellung beteiligt.
4. **T005** Kopien vor P=10 bearbeitet, Folgeschritt, Rollen, Typen und
   Neustart mit dem unberührten Lauf verglichen. .170 zeigte 24 658 648 Byte
   bei 100 Ladevorgängen und einen zweiten Programmabruf mit abweichendem
   Inhalt. .171 blieb unter 4 000 000 Byte und führte nur geprüfte Befehle aus.

**English**

1. Both modes matched the independent digest before and after VM edits using
   catalog inputs and options. Checked all 41 compilations, 20 expected failures
   and 21 full results. Three low slots remained usable. Addition printed 9 once.
2. The traced store initially returned RuntimeFault/Running. The unchanged
   test then stopped both modes at P=2 with one 99 and count 3. No stack or I/O
   effects, stable repeated steps. The early literal after Cal stops at P=2,
   count 2. Covered all nine slots, aliases, missing operands, overflow, release,
   split allocation and localised diagnostics.
3. Integer input initially caused 211. Corrected the test counts at .168
   because P=7 is fetch six. Verified one exact double, both returns, normal
   integer I/O and separate errors 97, 98, 210 and 211. No partial test output,
   private messages, file or settings changes.
4. Editing copies before P=10 preserved the typed state across step and restart.
   Batch allocation fell from 24 658 648 to below 4 000 000 bytes. The VM
   now retains the exact validated instructions.

### T006 · Regression, XML und Sicherheit / Regression, XML and security

.176 · 0 Warnungen, 0 Fehler. Einzelfilter in Befehlsreihenfolge
**1/1, 12/12, 8/8, 44/44, 2/2, 4/4**. Alle Exit 0. Vollständiger Lauf
**423/423**, keine übersprungenen Tests. Dasselbe mit Coverlet aus dem
lokalen Paket `coverlet.collector` 10.1.1 auf einer Kopie der vier
Produktmodule, Exit 0. Cobertura meldet **2 449/3 280 Zeilen** (74,66 %).
70 % erreicht, Ziel 80 % verfehlt. Windows, WSL2/Ubuntu und Linux nicht ausgeführt.

Zero build warnings or errors. All six filters passed in command order.
Full suite passed twice, including local Coverlet instrumentation of copies
of the four product modules. No skipped tests. The 70% run threshold passed.
The 80% target was missed. Windows, WSL2/Ubuntu and Linux were not run.

| Modul / Module | Zeilen / Lines | Zweige / Branches |
|---|---:|---:|
| Core | 94.72% | 86.23% |
| VM | 94.07% | 87.73% |
| IDE | 64.18% | 63.41% |
| CLI | 55.11% | 55.09% |
| VmExecutionSession | 98.32% | 92.24% |

**Liefergrenze / Delivery limit** · IDE und CLI bleiben unter 80 % Zeilen.
Schutzprüfungen IsData, TryPeek, CanPush je 100 % Zweige, ResolveBase 90 %,
ExecuteReturn 87,50 %. Keine Lieferfreigabe. / IDE and CLI remain below 80%
lines. The named access guards clear 85% branches. No delivery approval.

SHA-256 · .176

- Pl0.Tests.dll `16bff9179b9e799a31444d7316deb47f4e0f7ab63375ad1e906d99ad4bb62191`
- Pl0.Vm.dll `cda76b7e57c766bc149b7ba747fa59a14587a6f511ccddc028fa51ace3a63f75`
- coverage.cobertura.xml `c624b866e9d67ff92028634009ff7d3abc31791d190f3c0e060b08874588ee2e`

Öffentliche Signaturen unverändert. XML und Warum-Kommentare geprüft.
`node --check tests/a11y/docfx-a11y.spec.mjs` und `git diff --check -- src tests docs`
bestanden. [A11Y](../../docs/accessibility/008-vm-numeric.md) enthält den
Prüfweg, [ADR 0004](../../docs/architecture/adr/0004-vm-numeric.md) die
Speicherfolgen und [S-ADR 0003](../../docs/security/adr/0003-frame-integrity.md)
die Kontrollen für NIST SSDF und CWE Top 25. ASVS, Zero Trust, C3A/C5 N/A
ohne Web-, Fern- oder Cloudbetrieb. AI-SBOM N/A bei reiner Werkzeugnutzung.
VEX N/A ohne konkreten Befund. Bei Änderungen erneut prüfen.

Koordinator übernimmt DocFX, axe, lynx, Tastatur, Paketstand, SBOM, SLSA,
OpenSSF Scorecard, Sicherheits- und Lieferprüfungen am jeweiligen Stand.
Sperrdateien unverändert. Für die Paketprüfung Version 1.0.0 erneut bestätigen.
Kein Git-Schreibzugriff, Netzwerk, Statistiklauf oder Release in dieser Phase.

Public signatures stayed unchanged. XML, explanatory comments, syntax and
whitespace checks passed. The linked records cover accessibility, memory and
security. ASVS, Zero Trust and cloud controls are N/A for this local VM.
AI-SBOM is N/A for development tooling only. Reassess VEX on findings and
other exclusions on scope change. The coordinator retains measured documentation,
supply, security and delivery gates. Recheck package version 1.0.0. Locks
unchanged. No Git writes, network, statistics update or release in this phase.
