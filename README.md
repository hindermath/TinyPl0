# TinyPl0

<!-- learner-a11y-baseline:start -->
## Lernenden- und A11Y-Basis / Learner and A11Y Baseline

Dieses Lern- und Referenzprojekt richtet sich ab dem ersten Ausbildungsjahr an
Fachinformatiker*innen, Kaufleute für IT-System-Management und Kaufleute für
Digitalisierungsmanagement. Inhalte stehen auf Deutsch zuerst und Englisch
danach, verwenden ungefähr CEFR B2, erklären Fachbegriffe beim ersten Auftreten
und setzen keine Spec-Kit-Erfahrung voraus. Abhängigkeiten, Zustände und
Entscheidungen bleiben ohne ausschließlich visuelle Darstellung verständlich.
`Programmierung #include<everyone>` und WCAG 2.2 Level AA sind die Prüfbasis,
soweit die Kriterien anwendbar sind.

*This learning and reference project targets IT specialist apprentices and both
IT management occupations from their first training year. Content is
German-first/English-second at about CEFR B2, explains technical terms at first
use, assumes no prior Spec Kit experience, and never relies on visual-only
dependency, state, or decision information. `Programmierung #include<everyone>`
and WCAG 2.2 Level AA are the review baseline wherever applicable.*
<!-- learner-a11y-baseline:end -->

[![Docs](https://img.shields.io/badge/docs-GitHub%20Pages-2ea44f)](https://hindermath.github.io/TinyPl0/)
[![Docs Pages](https://github.com/hindermath/TinyPl0/actions/workflows/docs-pages.yml/badge.svg)](https://github.com/hindermath/TinyPl0/actions/workflows/docs-pages.yml)

## Sprache und Zielgruppe
### DE
Dieses Projekt ist auf die **Fachinformatiker-Ausbildung in Deutschland** ausgerichtet.
Lernrelevante Dokumentation und Kommentare werden **zweisprachig** gepflegt:
zuerst Deutsch, danach Englisch. Beide Textblöcke sollen ein gut verständliches
Sprachniveau **B2 (GER/CEFR)** einhalten, damit auch nicht-muttersprachliche
Auszubildende alle Inhalte sicher nachvollziehen können.

### EN
This project targets **vocational IT training (Fachinformatiker) in Germany**.
Learner-facing documentation and comments are maintained **bilingually**:
German first, English second. Both language blocks are expected to follow
**B2 (CEFR/GER)** readability so non-native trainees can fully understand
compiler construction concepts and project workflows.

## Zielsetzung
Dieses Repository dient der Portierung des historischen PL/0-Beispielcompilers (Pascal) nach C# 15 auf .NET 11.

This repository ports the historical PL/0 sample compiler from Pascal to C# 15 on .NET 11.

Die fachliche und technische Zieldefinition steht im Pflichtenheft:
- [Kanonischer Anforderungsindex](Pflichtenheft.md)
- [Historische Compiler-Baseline](requirements/baseline/Pflichtenheft_PL0_CSharp_DotNet10.pre-intake-split.2026-07-26.md)

## Lizenz
Lizenz: MIT - siehe [LICENSE](LICENSE).

## Referenzverhalten
Die Portierung orientiert sich an zwei klaren Dialekten:

1. `classic`
- Kompatibel zum vorliegenden Pascal-Referenzcode.
- Fokus auf historische Semantik und VM-Verhalten.

2. `extended`
- Konsolidierte EBNF inkl. `? ident` (Input) und `! expression` (Output) auf Basis der ANTLR-PL/0-Grammatik.

Referenzquellen im Repository:
- [PL0.md](PL0.md)
- [pl0c.pas](pl0c.pas)

## Sprachumfang und Einschränkungen
- Datentyp: nur `integer`.
- Prozeduren sind unterstützt, Parameter/Funktionsrückgaben nicht.
- Dialekte:
1. `classic`: ohne `?`/`!`.
2. `extended`: mit Eingabe `? ident` und Ausgabe `! expression`.

## Architektur und Qualität
- Architekturdiagramm und Pascal->C# Mapping:
  - `docs/ARCHITECTURE.md`
- Sprachumfang/EBNF:
  - `docs/LANGUAGE_EBNF.md`
- VM-Befehlssatz:
  - `docs/VM_INSTRUCTION_SET.md`
- Traceability-Matrix (Regel -> Pflichttests):
  - `docs/TRACEABILITY_MATRIX.md`
- Qualitäts- und Coverage-Übersicht:
  - `docs/QUALITY.md`
- Veröffentlichtes DocFX-Handbuch über GitHub Pages:
  - `https://hindermath.github.io/TinyPl0/`

## Build und Ausführung

### Versionskonvention (Pl0.Ide)
Fuer `src/Pl0.Ide` gilt die vierteilige Version `Major.Minor.Patch.Build` mit folgender Bedeutung:
- `Minor`: aktuelle PR-Nummer
- `Patch`: Anzahl Commits im aktuellen PR-Branch
- `Build`: manueller Buildzaehler (vor jedem `dotnet build`/`dotnet test` erhoehen)

### Aktueller Stand (CLI + IDE)
Die .NET-11-Projektmappe enthält diese Projekte:
- `TinyPl0.sln`
- `src/Pl0.Core`
- `src/Pl0.Vm`
- `src/Pl0.Cli`
- `src/Pl0.Ide`
- `tests/Pl0.Tests`

Zusätzlich sind umgesetzt:
- `CliOptionsParser` für die Pascal-kompatiblen Compiler-Switches.
- Ein erster Lexer (`Pl0Lexer`) mit Zeilen-/Spalten-Tracking.
- Parser + Symboltabelle + Codegenerator (`Pl0Parser`/`Pl0Compiler`).
- VM/Interpreter (`VirtualMachine`) inklusive Stack-Maschine und I/O-Adapter (`ConsolePl0Io`, `BufferedPl0Io`).
- CLI-Subcommands: `compile`, `run`, `run-pcode` (inkl. `--out`, `--list-code`, `--emit`).
- P-Code Serialisierung/Deserialisierung (`PCodeSerializer`) für Datei-Workflow.
- End-to-End-Tests für `source -> pcode -> vm` in `tests`.
- Terminal-GUI-IDE (`Pl0.Ide`) mit Quellcode-Editor, Kompilieren/Ausführen, Export (`asm`/`cod`) und Schritt-Debugging über `SteppableVirtualMachine`.
- Vollständiger 8.2-Testdatenkatalog (41 Pflicht-`.pl0`-Fälle) inkl. erwarteter Artefakte:
  - `tests/data/expected/catalog/cases.json`

### Pascal-Referenz (optional)
Voraussetzung: FreePascal (`fpc`) oder Delphi-kompatibler Compiler.

Beispiel:
```bash
fpc pl0c.pas
./pl0c
```

### .NET-Befehle / .NET commands

Verwende zum Bauen und Testen das in `global.json` angegebene .NET 11 SDK.
TinyPl0 verwendet C# 15 und benötigt zur Ausführung die .NET-11-Laufzeit.
Die neuen NuGet-Pakete für Core und VM setzen ein Projekt mit .NET 11 oder höher voraus.

Use the .NET 11 SDK specified in `global.json` to build and test TinyPl0.
TinyPl0 uses C# 15 and requires the .NET 11 runtime.
The new Core and VM NuGet packages require a project that targets .NET 11 or later.

```bash
dotnet restore
dotnet build
dotnet test
```

### CLI-Beispiele
```bash
# Kompilieren nach .pcode
dotnet run --project src/Pl0.Cli -- compile tests/data/pl0/valid/feature_const_var_assignment.pl0 --out /tmp/example.pcode
```
```bash
# PL/0 Quelltext direkt ausführen
dotnet run --project src/Pl0.Cli -- run tests/data/pl0/valid/feature_io_q_bang_relops.pl0
```
```bash
# Vorhandene .pcode Datei ausführen
dotnet run --project src/Pl0.Cli -- run-pcode tests/data/expected/code/feature_io_q_bang_relops.pcode.txt
```
```bash
# Code-Liste ausgeben (didaktisch)
dotnet run --project src/Pl0.Cli -- run tests/data/pl0/valid/feature_const_var_assignment.pl0 --list-code --wopcod
```

### IDE starten

Die IDE läuft direkt im Terminal. Starte sie aus dem Projekt `Pl0.Ide`.
Die NuGet-Pakete `TinyPl0.Core` und `TinyPl0.Vm` stellen Compiler und VM
für eigene .NET-Projekte bereit.

The IDE runs in your terminal. Start it from the `Pl0.Ide` project.
The `TinyPl0.Core` and `TinyPl0.Vm` NuGet packages provide the compiler
and VM for your own .NET projects.

```bash
dotnet run --project src/Pl0.Ide
```

## Repository-Status
- Git-Repository ist initialisiert.
- `.gitignore` für .NET/C#/Visual Studio/JetBrains ist vorhanden.
- Core/VM/CLI sind inklusive End-to-End-Workflow (`source -> pcode -> vm`) umgesetzt.
- `Pl0.Ide` ist als eigenes Projekt in die Solution integriert und durch Tests abgesichert.
- Qualitäts- und Architekturprüfungen laufen über die Test-Suite (`ArchitectureGuardTests`, Traceability-/Golden-/E2E-Tests).

## Beitrags-Workflow (Pull Requests)
- Der Branch `main` ist geschützt; direkte Commits/Pushes auf `main` sind nicht erlaubt.
- Für jede Änderung zuerst einen neuen, sauberen Arbeits-Branch erstellen.
- Änderungen ausschließlich per Pull Request nach `main` integrieren.

## Entwicklung mit Agentic-AI

Dieses Projekt entstand mit starker Unterstützung durch **Agentic-AI-Technologien**. Die Verwendung von KI-Agenten spielte eine zentrale Rolle bei:

- **Architektur & Design:** Automatisierte Analyse von Anforderungen und Ableitung der Systemarchitektur.
- **Code-Generierung:** Unterstützung bei der Implementierung von Lexer, Parser, Compiler und VM.
- **Testing & Validierung:** Systematische Generierung von Testfällen und Überprüfung der Compliance.
- **Dokumentation:** Automatisierte Erstellung von API-Dokumentation, Handbüchern und Architekturdokumentation.
- **Qualitätssicherung:** Statische Codeanalyse, Fehlerdetection und Optimierungsvorschläge.

### Ziel: Agentic-AI in der Ausbildung

Neben der praktischen Implementierung eines Compilers dient dieses Projekt auch als **Fallstudie** zur Untersuchung, wie Agentic-AI sinnvoll in der **Fachinformatiker-Ausbildung** eingesetzt werden kann:

- **Pädagogischer Mehrwert:** Wie können AI-Agenten Auszubildende beim Erlernen komplexer Compilerbau-Konzepte unterstützen?
- **Produktivität:** Wie beschleunigt die Zusammenarbeit mit AI-Agenten die Entwicklung, ohne die Lerneffekte zu schmälern?
- **Qualität:** Wie trägt Agentic-AI zu besserer Code-Qualität, Dokumentation und Testabdeckung bei?
- **Transparenz:** Wie bleibt die Nachvollziehbarkeit und Validierbarkeit der generierten Artefakte gewährleistet?

Dieses Projekt zeigt, dass Agentic-AI nicht als Ersatz für manuelles Lernen gedacht ist, sondern als **produktive Werkzeug und Lernpartner** für professionelle Softwareentwicklung in der Ausbildung.

## Didaktische und sprachliche Klarheit / Pedagogical and Linguistic Clarity

Neue oder geänderte Lerntexte stehen auf Deutsch zuerst und Englisch danach,
verwenden CEFR-B2-Sprache und bleiben für Braillezeilen, Screenreader und
Textbrowser verständlich. WCAG 2.2 Level AA ist die Prüfbasis, soweit die
Kriterien anwendbar sind.

Extern öffentliche C#-APIs erhalten vollständige, fachlich anwendbare
XML-Dokumentation. CS1591 wird weder global noch projektweit unterdrückt.
Geänderte API-Signaturen oder XML-Kommentare verlangen im selben
Arbeitsgegenstand einen aktuellen DocFX-Lauf sowie Playwright/axe- und
`lynx`-Nachweise. Neue Funktionen und Fehlerkorrekturen zeigen beobachtbar TDD
Rot, Grün und Regression; reine Text- oder Governance-Arbeit dokumentiert ein
begründetes `N/A` mit Wiedervorlage bei der nächsten Logikänderung.

*New or changed learning content is German-first and English-second at CEFR B2
and remains understandable with Braille displays, screen readers, and text
browsers. WCAG 2.2 Level AA applies where relevant. Externally public C# APIs
receive complete applicable XML documentation without global or project-wide
CS1591 suppression. API-signature or XML-comment changes require current DocFX,
Playwright/axe, and `lynx` evidence in the same work item. New features and fixes
record observable TDD red, green, and regression evidence; text-only or
governance-only work records a reasoned `N/A` and re-evaluation trigger.*

## Spec-Kit-Governance-Presets / Spec Kit Governance Presets

Das registrierte Standardprofil dieser Workspace-Familie umfasst auf Level 0,
Level 1 und Level 2 alle acht Governance-Presets. Eine Teilmenge ist nur als
begründete, dokumentierte Projektausnahme zulässig.

Standard-Preset-Set:

- `security-governance` v0.6.2, Priority 10
- `architecture-governance` v0.5.2, Priority 20
- `isaqb-architecture-governance` v0.2.2, Priority 30
- `a11y-governance` v0.4.3, Priority 40
- `cross-platform-governance` v0.2.2, Priority 50
- `agent-parity-governance` v0.4.2, Priority 60
- `autonomous-run-governance` v0.4.2, Priority 70
- `parallel-autonomous-run-governance` v0.2.6, Priority 80

Die ursprünglichen sechs Presets sind seit 2026-05-04 im `github/spec-kit`
Community-Katalog enthalten; `autonomous-run-governance` v0.2.2 wurde dort am
2026-07-17 verifiziert. `parallel-autonomous-run-governance` v0.2.1 wurde mit
`github/spec-kit#3591` für den Katalog eingereicht. Installation startet keinen
autonomen oder parallelen Lauf und erteilt keine zusätzlichen Rechte.

Alle acht Presets erzeugen oder verlangen audit-ready Spec-Kit-Run-Evidenz mit
`Applicable` / `N/A` / `Open`, Begründung, Evidenzpfad, Reviewer, Restrisiko und
Follow-up. Die Feldtesterkenntnisse ergänzen exakte Head-/Review-/Check-Gates,
fortsetzbare Closeouts, barrierearme Statusausgabe und geheimnisfreie,
agentenneutrale Runner-Metadaten.

Nach Installation oder Update prüfen:

```bash
bash scripts/install-spec-kit-governance-presets.sh --check-only --repo .
specify preset list
specify preset info security-governance
specify preset resolve constitution-template.md
```

Wenn Presets Projekt-Policy sind, `.specify/presets/` und erzeugte
Agenten-/Command-Dateien committen; `.specify/presets/.cache/` nicht committen.

*The registered standard profile for this workspace family includes all eight
governance presets at level 0, level 1, and level 2. A subset requires a
justified, documented project exception. Installation starts no autonomous or
parallel run and grants no additional authority. Verify the exact matrix with
`install-spec-kit-governance-presets.* --check-only` / `-CheckOnly`, then use
`specify preset list`, `info`, and `resolve` as applicable. Commit
`.specify/presets/` and generated agent/command files when presets are project
policy; do not commit `.specify/presets/.cache/`.*

## API-Dokumentation erzeugen / Generate API documentation

Bearbeite die XML-Kommentare im C#-Code und die Anleitungen unter `docfx/api/`.
Führe im Projektverzeichnis zuerst `dotnet tool restore` und dann
`dotnet tool run docfx docfx.json` aus. DocFX erzeugt die API-Daten unter
`api/` und daraus die Website unter `_site/`. Beide Ausgabeordner bleiben
lokal. Ein reiner HTML-Build setzt bereits erzeugte API-Daten voraus.

Edit the C# XML comments and the guides in `docfx/api/`. From the repository
root, run `dotnet tool restore`, then `dotnet tool run docfx docfx.json`.
DocFX generates metadata in `api/` and uses it to build the site in `_site/`.
Keep both output directories out of Git. An HTML-only build requires existing
API metadata.

## Inklusion und Barrierefreiheit / Inclusion and Accessibility

- Folge dem Leitsatz `Programmierung #include<everyone>`: Lernmaterialien, Guides und erzeugte HTML-/API-Dokumentation muessen fuer Braille-Zeile, Screenreader und Textbrowser nutzbar bleiben.
- Follow `Programmierung #include<everyone>`: learner-facing material, guides, and generated HTML/API documentation must stay usable on Braille displays, with screen readers, and in text browsers.
- Fuer erzeugte HTML-Dokumentation gilt WCAG 2.2 Konformitaetsstufe AA als praktische Basis.
- For generated HTML documentation, WCAG 2.2 conformance level AA is the practical baseline.
- Nach jedem `docfx`-Neubau soll ein textorientierter A11y-Review folgen, bevorzugt mit Playwright + `@axe-core/playwright` und `lynx`.
- After every `docfx` regeneration, a text-oriented accessibility review should follow, preferably with Playwright + `@axe-core/playwright` and `lynx`.
- Fuer lokale DocFX-A11y-Pruefpfade sollen `Node 24 LTS`, `npm`, Playwright, `@axe-core/playwright` und `lynx` als gepflegte Voraussetzung verfuegbar sein.
- For local DocFX accessibility review paths, keep `Node 24 LTS`, `npm`, Playwright, `@axe-core/playwright`, and `lynx` available as maintained prerequisites.

## Spec-kit-Workflow

Neue Features in diesem Workspace werden nach dem **Specification-Driven Development (SDD)**-Workflow entwickelt.
Der Workflow verwendet das `speckit`-CLI-Tool (GitHub Copilot Skill).

Schritte für ein neues Feature:

1. **Spezifikation erstellen** — `speckit specify "Feature-Name"` → `specs/{branch}/spec.md`
2. **Klärungsfragen** — `speckit clarify` → offene Fragen in `spec.md` beantworten
3. **Implementierungsplan** — `speckit plan` → `specs/{branch}/plan.md`
4. **Aufgabenliste** — `speckit tasks` → `specs/{branch}/tasks.md`
5. **Implementieren** — `speckit implement` → Aufgaben aus `tasks.md` abarbeiten
6. **Validieren** — `bash scripts/check-homogeneity.sh` → Compliance-Score prüfen

Alle Spec-Artefakte werden im Branch-Verzeichnis `specs/{branch}/` gespeichert und versioniert.

---

## Spec-kit Workflow

New features in this workspace are developed following the **Specification-Driven Development (SDD)** workflow.
The workflow uses the `speckit` CLI tool (GitHub Copilot Skill).

Steps for a new feature:

1. **Create specification** — `speckit specify "Feature Name"` → `specs/{branch}/spec.md`
2. **Clarification questions** — `speckit clarify` → answer open questions in `spec.md`
3. **Implementation plan** — `speckit plan` → `specs/{branch}/plan.md`
4. **Task list** — `speckit tasks` → `specs/{branch}/tasks.md`
5. **Implement** — `speckit implement` → work through tasks in `tasks.md`
6. **Validate** — `bash scripts/check-homogeneity.sh` → check compliance score

All spec artefacts are stored and versioned in the branch directory `specs/{branch}/`.

---

## Homogeneity Guardian — Skript-Kurzreferenz / Script Quick Reference

### `scripts/check-homogeneity.sh` / `scripts/check-homogeneity.ps1`

Prüft dieses Projekt auf Compliance (constitution.md, A11Y, Spec-kit, Azubis-Abschnitte, STATS.md).
*Checks this project for compliance (constitution.md, A11Y, Spec-kit, Azubis sections, STATS.md).*

```bash
bash scripts/check-homogeneity.sh

# JSON-Ausgabe für CI/Scripting / JSON output for CI/scripting
bash scripts/check-homogeneity.sh --json
```

```powershell
pwsh scripts/check-homogeneity.ps1
pwsh scripts/check-homogeneity.ps1 -Json
```

---

### `scripts/init-stats.sh` / `scripts/init-stats.ps1`

Schreibt einen Baseline-Eintrag in `STATS.md`. Einmalig nach dem Einrichten ausführen.
*Writes a baseline entry to `STATS.md`. Run once after initial setup.*

```bash
bash scripts/init-stats.sh
```

```powershell
pwsh scripts/init-stats.ps1
```

---

### `scripts/rename-lastenheft.sh` / `scripts/rename-lastenheft.ps1`

Benennt eine Lastenheft-Datei via `git mv` um und committet — fügt Branch-Suffix hinzu.
*Renames a Lastenheft file via `git mv` and commits — adds branch suffix.*

```bash
# Datei umbenennen und committen / Rename and commit
bash scripts/rename-lastenheft.sh Lastenheft_foo.md 002-feature-branch
# Ergebnis / Result: Lastenheft_foo.002-feature-branch.md
```

```powershell
pwsh scripts/rename-lastenheft.ps1 -File Lastenheft_foo.md -Branch 002-feature-branch
```

---

### `scripts/install-hooks.sh` / `scripts/install-hooks.ps1`

Installiert den `pre-push`-Hook nach dem Clonen auf einem neuen Gerät.
*Installs the `pre-push` hook after cloning on a new device.*

```bash
bash scripts/install-hooks.sh
```

```powershell
pwsh scripts/install-hooks.ps1
```

## Für Azubis / For Apprentices

Willkommen! Diese Sektion beschreibt den Einstieg in die Entwicklungsumgebung
für Fachinformatiker-Azubis und andere Einsteiger.

**Voraussetzungen:**

- Git (macOS: `brew install git` / Windows: `winget install Git.Git`)
- PowerShell 7+ (Windows: `winget install Microsoft.PowerShell`)
- ripgrep (macOS: `brew install ripgrep` / Windows: `winget install BurntSushi.ripgrep.MSVC`)
- GitHub CLI (macOS: `brew install gh` / Windows: `winget install GitHub.cli`)

**Ersten Schritt ausführen:**

```bash
# Repository klonen
git clone <repo-url>
cd <projekt-verzeichnis>

# Hooks installieren
bash scripts/install-hooks.sh

# Compliance prüfen
bash scripts/check-homogeneity.sh
```

**Hilfreiche Befehle:**

| Befehl | Beschreibung |
|--------|--------------|
| `bash scripts/check-homogeneity.sh` | Compliance-Bericht anzeigen |
| `bash scripts/init-stats.sh` | Compliance-Baseline in STATS.md schreiben |
| `git log --oneline -10` | Letzte 10 Commits anzeigen |

Bei Fragen: Issue im GitHub-Repository erstellen oder Mentor ansprechen.

---

Welcome! This section describes how to get started with the development
environment for apprentice software developers (Fachinformatiker-Azubis) and
other beginners.

**Prerequisites:**

- Git (macOS: `brew install git` / Windows: `winget install Git.Git`)
- PowerShell 7+ (Windows: `winget install Microsoft.PowerShell`)
- ripgrep (macOS: `brew install ripgrep` / Windows: `winget install BurntSushi.ripgrep.MSVC`)
- GitHub CLI (macOS: `brew install gh` / Windows: `winget install GitHub.cli`)

**First steps:**

```bash
# Clone the repository
git clone <repo-url>
cd <project-directory>

# Install hooks
bash scripts/install-hooks.sh

# Check compliance
bash scripts/check-homogeneity.sh
```

**Useful commands:**

| Command | Description |
|---------|-------------|
| `bash scripts/check-homogeneity.sh` | Show compliance report |
| `bash scripts/init-stats.sh` | Write compliance baseline to STATS.md |
| `git log --oneline -10` | Show last 10 commits |

For questions: open an issue in the GitHub repository or ask your mentor.

<!-- statistics-profile-2-readme:begin -->
## Statistikprofil 2 / Statistics Profile 2

Die lebende Projektstatistik steht in `docs/project-statistics.md`. Sie wird reproduzierbar aus `docs/project-statistics.config.json` mit `scripts/render-project-statistics.sh` oder `scripts/render-project-statistics.ps1` erzeugt. Alle Diagramme sind ASCII-only, hoechstens 100 Zeichen breit und durch genaue Werte sowie eine deutsche und englische Textalternative ergaenzt.

*The living project statistics are stored in `docs/project-statistics.md`. They are rendered reproducibly from `docs/project-statistics.config.json` with the Bash or PowerShell renderer. Every chart is ASCII-only, at most 100 characters wide, and accompanied by exact values plus German and English text alternatives.*
<!-- statistics-profile-2-readme:end -->

## Secure Development Assurance – Projektintegration / Project Integration

Die erhaltene 13-Preset-Assurance-Basis wird im aktuellen 14er-Profil um Statistik ergänzt. [Assurance-Bedienung und historischer Integrationsnachweis](docs/maintenance/secure-development-assurance-integration.md).

*The current fourteen-preset profile adds statistics to the preserved thirteen-preset assurance base. See the linked historical assurance integration record.*

## Reproduzierbare Projekttransparenz / Reproducible project transparency

Das Statistik-Preset v0.1.0 ergänzt Profil 2 um einen getrennten, Git- und
hashgebundenen Bericht. Es misst keine KI-Produktivität oder Lernleistung.
Voraussetzungen: Git, PowerShell 7 und die installierte 14er-Matrix.
[Einstieg und sichere Statusprüfung](docs/project-statistics/README.md) führen
zum Bericht, zur Konfiguration und zum abnahmegebundenen Pflegeablauf.

*Statistics v0.1.0 adds a separate Git/hash-bound report without replacing
Profile 2 or measuring AI productivity or learning. Requires Git, PowerShell 7
and fourteen installed presets. Follow the linked guide for read-only status,
configuration and the approval-bound maintenance workflow.*

<!-- BEGIN spec-kit-diagrams-completion -->
## Diagramme und Ergebnisberichte / Diagrams and outcome reports

[Mermaid- und Abschlussbericht-Regeln](docs/spec-kit-diagrams-and-completion-reports.md)
führen vom neuen Lastenheft zum belegten Feature-Ergebnisbericht. / The linked
rules explain accessible intake diagrams and evidence-based feature reports.
<!-- END spec-kit-diagrams-completion -->
