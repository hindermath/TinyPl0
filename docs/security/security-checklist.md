# Sicherheits-Checkliste / Security Checklist: TinyPl0

## Feature 006 / Feature 006

- [x] Optionen und vollständiger P-Code werden vor Stackallokation validiert.
- [x] Ein gemeinsamer Decoder verhindert Run-/Step-Drift.
- [x] Cancellation und Budget wirken vor dem nächsten Dispatch.
- [x] I/O-Diagnosen enthalten weder fremde Exception-Texte noch Stacktraces.
- [x] Nicht darstellbare Integer-Division endet vor Stack-Mutation mit Diagnose 212.
- [x] Beschädigte Nicht-Root-Rücksprungrahmen enden vor Registermutation mit Diagnose 99.
- [x] Pakete enthalten nur die erlaubte exakte Abhängigkeit.
- [x] CI-Actions sind vollständig gepinnt und Jobs nutzen kleinste Rechte.
- [x] OIDC ist der einzige autorisierte Publish-Credentialpfad.
- [x] SBOM, VEX, Provenienz und Paar-Hashes sind lokal reproduzierbar.

*English: Feature 006 validates options and P-Code before allocation, uses one
decoder, applies cancellation and budget before dispatch, sanitises I/O
failures, returns unrepresentable signed division as controlled diagnostic 212
before stack mutation, contains corrupted non-root return frames as diagnostic
99 before register mutation, restricts package dependencies, pins workflow actions,
authorises OIDC only, and generates reproducible supply-chain evidence.*

**Feature**: `004-secure-development-hardening`
**Sprache / Language**: C# 15 / .NET 11; PowerShell 7; Bash; YAML/JSON
**Reviewer**: independent security reviewer
**Stand / Date**: 2026-08-30

## Allgemein / General

- [x] NIST SSDF und CWE Top 25 sind als feste Reviewbasis benannt.
- [x] Trust Boundaries für Source, P-Code, VM, CLI, Datei, IDE, HTTP und Supply
  Chain stehen im Threat Model.
- [x] VM-Konfiguration wird vor Addition, Allokation und Ausführung validiert.
- [x] Fehler geben keine Stack-Traces, Secrets oder internen Pfade aus.
- [x] Fail-safe Defaults, Least Privilege und Defense in Depth sind dokumentiert.
- [x] Keine dynamische Codeausführung oder unsichere Deserialisierung entsteht.
- [x] Neue Dependencies benötigen Quelle, Lizenz, Wartung und CVE-Prüfung.
- [x] Security-/A11Y-/Supply-Chain-Gates bleiben voneinander unabhängig.

## C#/.NET

- [x] C# bleibt MSL; dies ersetzt keine I/O-, Ressourcen- oder API-Prüfung.
- [x] Ganzzahlgrenzen schützen `StackSize + 1` vor Überlauf.
- [x] Das Budget ist positiv und zählt Instruktionen statt Zeit.
- [x] Parserrekursion endet bei Syntax- und Blocktiefe 11 kontrolliert mit E36
  beziehungsweise E32; Hostoptionen können die harte Obergrenze 10 nicht umgehen.
- [x] Batch/Step liefern kontrollierte Resultate statt Konfigurations-Exceptions.
- [x] Öffentliche API erhält vollständige anwendbare XML-Dokumentation.
- [x] SQL, Razor, Auth, CORS, Anti-Forgery und Produktkrypto sind in diesem
  Compiler/VM-Scope `N/A`; Trigger ist die Einführung einer solchen Fläche.

## PowerShell, Bash und Workflows

- [x] PowerShell verwendet StrictMode, validierte Parameter und kein
  `Invoke-Expression`.
- [x] Bash verwendet `set -euo pipefail`, quotierte Variablen und `--` wo
  anwendbar.
- [x] Workflows verwenden minimale Permissions und volle Action-SHAs.
- [x] Credential-/Agent-State-Prüfung verwendet nur synthetische Sentinelpfade.

## Supply Chain, CVD, A11Y und Recovery

- [x] Vorbereitete Dependency-/Vulnerability-Inventare melden keine bekannten
  Critical-/High-Pakete; SBOM 1.7 und Tool-Pin sind lokal validiert.
- [x] CVD und RFC-9116 sind durch `.github/SECURITY.md`, veröffentlichten
  `.well-known/security.txt`-Pfad, Ablaufdatum und lokalen Grün-Validator belegt.
- [x] DocFX, axe und lynx wurden gemeinsam mit der öffentlichen API geprüft.
- [x] Golden-Dateien werden nicht regeneriert.
- [x] Nach Fehlern bleiben VM und lokaler Server in einem kontrollierten Zustand.

English: The same checklist requires boundary validation, controlled errors,
integer and resource limits, dependency/source review, pinned workflows,
coordinated disclosure, accessible documentation, and safe recovery. The local
DocFX, axe, and text-browser gate is complete; remote delivery evidence remains
separate.

## CVD-Abgleich / CVD Reconciliation

Deutsch: `FND-CVD-001` war autorisiert und wurde im kleinsten Dateisatz
umgesetzt. Die Policy nennt Kontakt, Scope, erwartete Reaktion und sicheren
Meldeweg; RFC 9116 wird durch `docfx/.well-known/security.txt` und `docfx.json`
in den öffentlichen DocFX-Pfad aufgenommen. Der gemeinsame T075–T082-Zyklus
hat die lokale HTML-/Textbrowser-Sicht bestanden. Ohne reale Veröffentlichung
wird keine Provider-Verfügbarkeit behauptet.

English: `FND-CVD-001` was authorised and implemented in its smallest file set.
The policy records contact, scope, response expectations, and a safe reporting
path; `docfx/.well-known/security.txt` is included in public DocFX output. The
shared T075–T082 cycle passed the local HTML and text-browser evidence. No
provider availability is claimed without publication.

## TP1-02 · VM

- [x] NIST SSDF und CWE Top 25 geprüft. `VmFrameAccessTests` deckt die neun Steuerplätze, Umwege, fehlende Operanden und 64-Bit-Adressprüfung ab.
- [x] Eingaben vor Wirkung prüfen (OWASP Cheat Sheet Series und Proactive Controls). `VmNumericTransportTests` prüft Abbruch, Typen, sichere Fehlermeldungen und Kopien.

Checked NIST SSDF and CWE Top 25 for nine control slots, aliases, missing operands and 64-bit bounds. Applied OWASP input guidance before effects. The named suites cover cancellation, types, safe diagnostics and copies.

[Rahmenschutz / Frame protection](adr/0003-frame-integrity.md)

**Offenes Risiko TP1-02 · 13.12.2026** Die unveränderten Bereiche IDE (64,18 %) und CLI (55,11 %) unterschreiten 80 % Zeilenabdeckung. Fehler in ungeprüften Bedienpfaden können unbemerkt bleiben. Die geänderte VM erreicht 94,07 % Zeilen und 87,73 % Zweige. Die Lösung erfüllt mit 74,66 % die PR-Schwelle von 70 %. Vor dem nächsten Release die fehlenden Tests ergänzen und neu messen. Wiedervorlage spätestens am 13.01.2027. Keine Releasefreigabe.

**Open risk TP1-02 · 2026-12-13** Unchanged IDE (64.18%) and CLI (55.11%) logic remains below 80% line coverage. Untested user paths may hide errors. The changed VM covers 94.07% of lines and 87.73% of branches. Solution coverage of 74.66% meets the 70% PR threshold. Add tests and measure again before release. Review by 2027-01-13 at the latest. No release approval.

## TP1-03 · P-Code · 2026-12-13

NIST SSDF und CWE Top 25 · Prüfstand und Grenzen im
[Phasennachweis](../../specs/009-pcode-format-extensions/evidence.md).

- [x] Eingaben begrenzen (CWE-20, CWE-190, CWE-400) · 64-Bit-Länge, Felder, Ende und Höchstgröße geprüft. / Checked 64-bit length, fields, end and maximum size.
- [x] Dateierhalt und Vertraulichkeit (CWE-362, CWE-209) · Abbruch und Schreibfehler mit synthetischen Daten geprüft. / Tested cancellation and write faults with synthetic data.
- [x] Keine neue Abhängigkeit oder Ausführung. / No new dependency or execution.
- [ ] Koordinator prüft vor Lieferung Pakete, Geheimnisse und Herkunft. Bei Befund Lieferung stoppen, beheben und erneut testen. / Coordinator checks packages, secrets and provenance before delivery. Stop, fix and retest on findings.

[Dateischutz / File protection](adr/0004-pcode-format.md)
