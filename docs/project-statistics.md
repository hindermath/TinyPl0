# Projektstatistik TinyPl0

Stand: 2026-09-08 (Secure Development Assurance v0.1.3-Feldtest)

## Zweck und Pflege

Diese Datei ist das fortlaufende Statistik-Register fuer TinyPl0. Sie wird
nach jeder abgeschlossenen Spec-Kit-Implementierungsphase, nach jeder
agentischen Aenderung am Repository und auf explizite Anforderung
fortgeschrieben.

## Methodik

- Quellen: Git-Historie, sichtbare Branch-Referenzen und aktueller Dateistand.
- Ausgeschlossen: `.codex/`, `_site/`, `api/`, `bin/`, `obj/` sowie sonstige
  generierte Artefakte.
- Produktionscode: `src/**/*.cs`
- Testcode: `tests/**/*.cs`
- Dokumentation: Markdown-Dateien in Repository-Wurzel, `docs/`, `specs/`,
  `.github/`, `.specify/`, `examples/` und `docfx/`.
- Die konservative Handarbeits-Basis in dieser Datei zaehlt Produktionscode,
  Testcode und Dokumentation gemeinsam als manuell zu erstellenden Umfang.
- Die konservative Handarbeits-Basis folgt dem Beitrag
  [Adapt or Disappear: How AI Turned a 2-Year Project into a 1-Week Sprint](https://www.holgerscode.com/blog/2026/02/23/adapt-or-disappear-how-ai-turned-a-2-year-project-into-a-1-week-sprint/#a-note-on-the-orm-29000-lines-you-never-have-to-write):
  maximal 80 manuell erstellte Zeilen pro Arbeitstag fuer einen erfahrenen
  Entwickler.
- Umrechnung in Zeitraeume:
  durchschnittlich 21.5 Arbeitstage pro Monat (Mittel aus 21-22 Arbeitstagen);
  unter TVoeD-Annahme mit 30 Urlaubstagen pro Jahr bis einschliesslich 2026 und
  31 Urlaubstagen pro Jahr ab 2027 (jeweils 5-Tage-Woche) ergeben sich
  `21.5 * 12 - 30 = 228` produktive Arbeitstage pro Jahr fuer Zeitraeume bis
  2026 bzw. `21.5 * 12 - 31 = 227` produktive Arbeitstage pro Jahr ab 2027.
- TVoeD-Stundenbasis in dieser Datei:
  `7.8 Stunden` bzw. `7 Stunden 48 Minuten` pro Arbeitstag fuer zusaetzliche
  Stundenumrechnungen.
- Abgeleitete Formeln in dieser Datei:
  Einzelentwickler `((Produktionscode + Testcode + Dokumentation) / 80)`;
  3er-Team `Einzelentwickler / 3 * 1.2` mit 20 % Koordinationsaufschlag.
- Zusatzannahmen fuer die erfahrungsadjustierte Thorsten-Referenz:
  - Allgemeiner Expertenaufschlag `* 1.25`, weil Thorsten seit Februar 1985
    mehr als 40 Jahre Softwareentwicklungspraxis einbringt und seit 2001 mit
    .NET/C# arbeitet.
  - Legacy-Portierungsaufschlag `* 1.25`, weil TinyPl0 als Pascal-basierte
    Portierung von 10 bis 15 Jahren Turbo-Pascal-/Legacy-Erfahrung profitiert.
  - Daraus ergibt sich fuer TinyPl0 eine erfahrungsadjustierte Solo-Referenz
    von `80 * 1.25 * 1.25 = 125` manuell erstellten Zeilen pro Arbeitstag.
- Beschleunigungsfaktoren vergleichen Referenz-Arbeitstage mit sichtbaren
  `Git-Aktivtagen`. Sie sind als repo-weiter Output-zu-Aktivtag-Indikator zu
  lesen und nicht als exakte Zeiterfassung.

## Erfahrungsprofil und Beschleunigungsmodell

- Referenzprofil fuer die erfahrungsadjustierte Zweitrechnung:
  - mehr als 40 Jahre Softwareentwicklung seit Februar 1985
  - langjaehrige .NET-/C#-Praxis seit 2001
  - 10 bis 15 Jahre Turbo-Pascal-/Legacy-Portierungserfahrung
- Neben der konservativen 80-Zeilen-Referenz fuehrt TinyPl0 daher eine zweite
  Thorsten-Solo-Referenz mit `125 Zeilen/Arbeitstag`.
- Die Beschleunigungsfaktoren beantworten die repo-weite Verdichtungsfrage
  gegenueber einer klassischen Portierung mit demselben fachlichen Zielbild.

## Gesamtstand des Repositories

| Kennzahl | Wert |
|---|---:|
| Beobachtbarer Projektzeitraum | 2026-02-08 bis 2026-05-05 |
| Git-Commits gesamt | 252 |
| Autoren laut Git | 2 |
| Git-Aktivtage | 43 |
| Produktionscode aktuell | 88 Dateien / 6950 Zeilen |
| Testcode aktuell | 22 Dateien / 3536 Zeilen |
| Dokumentation aktuell | 562 Dateien / 36625 Zeilen |
| Davon Spec-Kit-Artefakte | 155 Dateien / 11436 Zeilen |
| Davon Governance/Agent-Dateien | 5 Dateien / 2263 Zeilen |
| Gesamtbasis fuer Handschaetzung (inkl. Dokumentation) | 47111 Zeilen |
| Erfahrener Entwickler, konservative Untergrenze | 588.9 Arbeitstage |
| Erfahrener Entwickler, konservative Untergrenze in Stunden | 4593.3 Stunden (588.9 * 7.8) |
| Erfahrener Entwickler, brutto | 27.4 Arbeitsmonate (21.5 Tage/Monat) |
| Erfahrener Entwickler, TVoeD-Annahme | 31.0 Kalendermonate bzw. 2.6 Jahre |
| Thorsten solo, erfahrungsadjustierte Untergrenze | 376.9 Arbeitstage |
| Thorsten solo, erfahrungsadjustierte Untergrenze in Stunden | 2939.8 Stunden (376.9 * 7.8) |
| Thorsten solo, brutto | 17.5 Arbeitsmonate (21.5 Tage/Monat) |
| Thorsten solo, TVoeD-Annahme | 19.8 Kalendermonate bzw. 1.7 Jahre |
| Kleines Team (3 Personen, +20 % Koordination), Untergrenze | 235.6 Arbeitstage |
| Kleines Team (3 Personen, +20 % Koordination), TVoeD-Annahme | 12.4 Kalendermonate |
| Repo-weiter Beschleunigungsfaktor vs. konservative Referenz | 13.7x (588.9 / 43 Git-Aktivtage) |
| Repo-weiter Beschleunigungsfaktor vs. Thorsten-Referenz | 8.8x (376.9 / 43 Git-Aktivtage) |

## Branch-Ueberblick

| Branch/Ref | Letzte sichtbare Aktivitaet | Einordnung |
|---|---|---|
| `002-vm-inc-compat` | 2026-03-27 | Aktiver Feature-Branch fuer die SPEC-Kit-Spezifikation zur `Inc`-/`Int`-VM-Kompatibilitaet |
| `codex/constitution-preset-sync` | 2026-05-05 | Arbeitsbranch fuer die Governance-Pruefung nach Installation der sechs neuen Spec-Kit-Presets |
| `main` | 2026-03-15 | Integrationsbranch |
| `origin/main` | 2026-03-15 | Remote-Tracking-Branch |

Hinweis: Im aktuellen Git-Stand sind keine laenger lebenden Feature-Branches
mehr sichtbar. Die folgenden Phasen wurden deshalb aus der Commit-Historie
rekonstruiert.

## Rekonstruierte Phasen und grundlegende Arbeiten

### 0. Compiler-Basis

- Status: abgeschlossen und in `main` enthalten
- Beobachtbarer Zeitraum: 2026-02-08 bis 2026-02-10
- Commit-Bild: 19 Commits an 3 Git-Aktivtagen
- Grundlegende Arbeiten: Grundgeruest, Lexer, Parser, Symboltabelle,
  Codegenerator, VM, CLI, Katalogtests, Architekturtests und erste
  Pflichtenheft-Abdeckung
- Git-Aenderungsvolumen netto:
  - Produktionscode: 2297
  - Testcode: 1313
  - Dokumentation: 1698
- Konservative Handarbeits-Basis fuer Code und Dokumentation:
  - 5308 Zeilen netto gesamt
  - 66.4 Arbeitstage fuer einen erfahrenen Entwickler
  - 3.1 Arbeitsmonate brutto bzw. 3.5 TVoeD-Kalendermonate
  - 26.5 Arbeitstage fuer ein 3er-Team (+20 % Koordination), entsprechend ca.
    1.4 TVoeD-Kalendermonaten

### 1. Dokumentations- und API-Welle

- Status: abgeschlossen und in `main` enthalten
- Beobachtbarer Zeitraum: 2026-02-11 bis 2026-02-19
- Commit-Bild: 78 Commits an 7 Git-Aktivtagen
- Grundlegende Arbeiten: DocFX, API-Referenzen, Handbuecher, Beispiele,
  Lasten-/Pflichtenhefte, XML-Dokumentation und CLI-/Web-Help-Dokumentation
- Git-Aenderungsvolumen netto:
  - Produktionscode: 1066
  - Testcode: 44
  - Dokumentation: 11366
- Konservative Handarbeits-Basis fuer Code und Dokumentation:
  - 12476 Zeilen netto gesamt
  - 156.0 Arbeitstage fuer einen erfahrenen Entwickler
  - 7.3 Arbeitsmonate brutto bzw. 8.2 TVoeD-Kalendermonate
  - 62.4 Arbeitstage fuer ein 3er-Team (+20 % Koordination), entsprechend ca.
    3.3 TVoeD-Kalendermonaten

### 2. IDE-Implementierungswelle

- Status: abgeschlossen und in `main` enthalten
- Beobachtbarer Zeitraum: 2026-02-20 bis 2026-02-22
- Commit-Bild: 42 Commits an 3 Git-Aktivtagen
- Grundlegende Arbeiten: `Pl0.Ide`, Terminal.Gui-v2-Integration, Editor,
  Syntax-Highlighting, Kompilieren/Ausfuehren, Exporte, Debug-Ansicht,
  Register-/Stack-Visualisierung und zugehoerige Tests
- Git-Aenderungsvolumen netto:
  - Produktionscode: 3073
  - Testcode: 1474
  - Dokumentation: 578
- Konservative Handarbeits-Basis fuer Code und Dokumentation:
  - 5125 Zeilen netto gesamt
  - 64.1 Arbeitstage fuer einen erfahrenen Entwickler
  - 3.0 Arbeitsmonate brutto bzw. 3.4 TVoeD-Kalendermonate
  - 25.6 Arbeitstage fuer ein 3er-Team (+20 % Koordination), entsprechend ca.
    1.3 TVoeD-Kalendermonaten

### 3. Governance, Spec-Kit und `001-l10n-backend`

- Status: abgeschlossen und in `main` enthalten
- Beobachtbarer Zeitraum: 2026-03-01 bis 2026-03-06
- Commit-Bild: 15 Commits an 3 Git-Aktivtagen
- Grundlegende Arbeiten: Agent-Dateien, Constitution, Spec-Kit-Templates,
  L10N-Backend-Featurephase, Dokumentationsrichtlinien und Test-/DocFX-Regeln
- Git-Aenderungsvolumen netto:
  - Produktionscode: 295
  - Testcode: 653
  - Dokumentation: 7731
- Konservative Handarbeits-Basis fuer Code und Dokumentation:
  - 8679 Zeilen netto gesamt
  - 108.5 Arbeitstage fuer einen erfahrenen Entwickler
  - 5.0 Arbeitsmonate brutto bzw. 5.7 TVoeD-Kalendermonate
  - 43.4 Arbeitstage fuer ein 3er-Team (+20 % Koordination), entsprechend ca.
    2.3 TVoeD-Kalendermonaten

### 4. Pages-, CI- und DocFX-Haertung

- Status: abgeschlossen und in `main` enthalten
- Beobachtbarer Zeitraum: 2026-03-14 bis 2026-03-15
- Commit-Bild: 21 Commits an 2 Git-Aktivtagen
- Grundlegende Arbeiten: GitHub-Pages-Pipeline, Node-24-Anpassungen,
  Smoke-Tests fuer Pages, DocFX-Bereinigung und Build-Haertung
- Git-Aenderungsvolumen netto:
  - Produktionscode: 0
  - Testcode: 0
  - Dokumentation: 14
- Konservative Handarbeits-Basis fuer Code und Dokumentation:
  - 14 Zeilen netto gesamt
  - 0.2 Arbeitstage fuer einen erfahrenen Entwickler
  - 0.0 Arbeitsmonate brutto bzw. 0.0 TVoeD-Kalendermonate
  - 0.1 Arbeitstage fuer ein 3er-Team (+20 % Koordination), entsprechend ca.
    0.0 TVoeD-Kalendermonaten
- Einordnung: vor allem CI-/Operations- und Prozesshaertung; die
  Zeilen-Schaetzung bleibt hier nur ein grober Naeherungswert.

### 5. Branch `002-vm-inc-compat` - SPEC-Kit-Spezifikation und Implementierung fuer `Inc`/`Int`

- Status: Implementierung und Verifikation im Arbeitsbaum des Feature-Branches
  abgeschlossen; noch nicht in `main`
- Beobachtbarer Zeitraum: 2026-03-27 bis 2026-03-27
- Commit-Bild: noch nicht in `main`, aktueller Aenderungssatz vor dem ersten Branch-Commit
- Grundlegende Arbeiten: Lastenheft fuer die historische `Inc`-Alias-Anforderung
  in eine SPEC-Kit-taugliche Feature-Beschreibung ueberfuehrt, `spec.md` fuer
  die VM-Kompatibilitaet erstellt, Qualitaets-Checkliste fuer die
  Planungsfreigabe angelegt, die Planungsartefakte (`plan.md`, `research.md`,
  `data-model.md`, `quickstart.md`, `contracts/pcode-text-contract.md`)
  erzeugt, die Planungs-Checkliste abgearbeitet, `tasks.md` fuer die
  Implementierungsphase erstellt und der Codex-Agent-Kontext auf den Branch
  aktualisiert
- Git-/Arbeitsbaum-Aenderungsvolumen fuer den aktuellen Aenderungssatz:
  - Produktionscode: 0 Zeilen
  - Testcode: 0 Zeilen
  - Dokumentation: 1557 Zeilen in bearbeiteten oder neu angelegten
    Markdown-Dateien inklusive Governance- und Statistik-Fortschreibung
- Konservative Handarbeits-Basis fuer Code und Dokumentation:
  - 1557 Zeilen netto gesamt
  - 19.5 Arbeitstage fuer einen erfahrenen Entwickler
  - 152.0 Stunden auf TVoeD-Basis (`19.5 * 7.8`)
  - 0.9 Arbeitsmonate brutto bzw. 1.0 TVoeD-Kalendermonate
- Thorsten-Solo-Referenz:
  - 12.5 Arbeitstage
  - 97.2 Stunden auf TVoeD-Basis (`12.5 * 7.8`)
  - 0.6 Arbeitsmonate brutto bzw. 0.7 TVoeD-Kalendermonate
- Blended Repository Speedup gegen sichtbare 1 Git-Aktivtag fuer diesen
  Aenderungssatz:
  - 19.5x gegen die konservative 80-Zeilen-Referenz
  - 12.5x gegen die Thorsten-Solo-Referenz mit 125 Zeilen pro Arbeitstag
- Planungsfortschritt innerhalb desselben Branch-Fensters:
  - Nach der Clarify-Runde wurden `plan.md`, `research.md`, `data-model.md`,
    `quickstart.md` und ein Vertragsartefakt unter `contracts/` angelegt bzw.
    fortgeschrieben.
  - Dadurch ist der Branch nicht mehr nur spezifiziert, sondern fuer die
    nachfolgende Task-Zerlegung technisch und organisatorisch vorbereitet.
  - Mit `checklists/planning-quality.md` wurde die Planungsqualitaet formell
    gegen die aktuellen Artefakte geprueft und dokumentiert.
  - Mit `tasks.md` liegt jetzt die vollstaendige, story-orientierte
    Implementierungszerlegung fuer die naechste Spec-Kit-Phase vor.
  - Nach einer nachgelagerten `speckit-analyze`-Pruefung wurden `plan.md` und
    `tasks.md` noch einmal gegen Constitution-, DocFX- und
    Statistikpflege-Luecken nachgeschaerft.
- Implementierungs- und Verifikationsfortschritt innerhalb desselben
  Branch-Fensters:
  - `src/Pl0.Core/PCodeSerializer.cs` akzeptiert jetzt ausschliesslich den
    historischen Alias `inc` zusaetzlich zu `int`, ohne die kanonische Ausgabe
    `int` oder numerisches Opcode-Parsing zu aendern.
  - `tests/Pl0.Tests/PCodeSerializerTests.cs` wurde um Baseline-,
    Alias-, Laufzeitgleichheits-, Kanonform- und Near-Miss-Regressionsfaelle
    erweitert; der gezielte Lauf ergab danach 19/19 gruene Tests.
  - `docs/VM_INSTRUCTION_SET.md` erklaert jetzt zweisprachig die Beziehung
    zwischen historischem `Inc`, internem `Int` und kanonischem `int`; der
    kuratierte Einstieg in `docfx/curated/vm-instruction-set.md` blieb
    unveraendert auf dieselbe Quelle verdrahtet.
  - Vor dieser Ledger-Fortschreibung betraegt der Netto-Aenderungssatz fuer die
    eigentliche Feature-Implementierung `+4` Produktionscode-Zeilen,
    `+92` Testcode-Zeilen und `+16` Dokumentationszeilen; in
    `specs/002-vm-inc-compat/tasks.md` wurden zusaetzlich 14 offene Aufgaben
    auf erledigt gesetzt, was netto 0 Dokumentationszeilen ergibt.
  - Daraus folgen fuer die manuelle Referenz `112 / 80 = 1.4`
    Arbeitstage bzw. `1.4 * 7.8 = 10.9` Stunden auf TVoeD-Basis sowie fuer die
    Thorsten-Solo-Referenz `112 / 125 = 0.9` Arbeitstage bzw.
    `0.9 * 7.8 = 7.0` Stunden.
  - Gegen sichtbare 1 Git-Aktivtag in diesem Branch-Fenster ergibt sich fuer
    diesen Implementierungssatz ein blended repository speedup von `1.4x`
    gegen die konservative 80-Zeilen-Referenz und `0.9x` gegen die
    Thorsten-Solo-Referenz.
  - Die Abschlussvalidierung verlief erfolgreich mit `docfx docfx.json`
    ohne Warnungen oder Fehler sowie `dotnet test` mit 264/264 gruenen Tests.
    Der `docfx`-Lauf regenerierte ausserdem ausgeschlossene `api/*.yml`-
    Artefakte, die gemaess Methodik nicht in die Handarbeitsbasis eingehen.

### 6. Constitution-/Preset-Synchronisierung nach sechs neuen Spec-Kit-Presets

- Status: im Arbeitsbranch `codex/constitution-preset-sync` fuer Commit und
  Push vorbereitet; noch nicht in `main`
- Beobachtbarer Zeitraum: 2026-05-05 bis 2026-05-05
- Commit-Bild: aktueller Governance-Aenderungssatz vor dem Branch-Commit
- Grundlegende Arbeiten: Pruefung der bestehenden Verfassung gegen die sechs
  neu installierten Presets (`a11y-governance`, `agent-parity-governance`,
  `architecture-governance`, `cross-platform-governance`,
  `isaqb-architecture-governance`, `security-governance`), Ergaenzung eines
  neuen allgemeinen Architektur-Grundsatzes in
  `.specify/memory/constitution.md`, Synchronisierung der Spec-Kit-Templates
  und Command-Templates sowie gleichlautende Nachpflege in `AGENTS.md`,
  `CLAUDE.md`, `GEMINI.md` und `.github/copilot-instructions.md`.
- Git-/Arbeitsbaum-Aenderungsvolumen fuer den aktuellen Aenderungssatz vor
  dieser Ledger-Fortschreibung:
  - Produktionscode: 0 Zeilen
  - Testcode: 0 Zeilen
  - Dokumentation: 162 Zeilen netto in Governance-, Template- und
    Agent-Dateien
- Konservative Handarbeits-Basis fuer Code und Dokumentation:
  - 162 Zeilen netto gesamt
  - 2.0 Arbeitstage fuer einen erfahrenen Entwickler
  - 15.8 Stunden auf TVoeD-Basis (`2.0 * 7.8`)
  - 0.1 Arbeitsmonate brutto bzw. 0.1 TVoeD-Kalendermonate
- Thorsten-Solo-Referenz:
  - 1.3 Arbeitstage
  - 10.1 Stunden auf TVoeD-Basis (`1.3 * 7.8`)
  - 0.1 Arbeitsmonate brutto bzw. 0.1 TVoeD-Kalendermonate
- Blended Repository Speedup gegen sichtbare 1 Git-Aktivtag fuer diesen
  Aenderungssatz:
  - 2.0x gegen die konservative 80-Zeilen-Referenz
  - 1.3x gegen die Thorsten-Solo-Referenz mit 125 Zeilen pro Arbeitstag
- Vor dem Commit-/Push-Schritt wurden zusaetzlich die Versionsfelder in
  `src/Pl0.Ide/Pl0.Ide.csproj` auf den neuen Commit-Zielstand synchronisiert;
  diese Projektmetadatenpflege liegt ausserhalb der reinen
  Produktionscode-/Testcode-/Markdown-Taxonomie.

## Einordnung der KI-/Spec-Kit-Wirkung

- Die beobachtbare manuelle Gesamtbasis liegt bereits bei 29573 Zeilen
  (Produktionscode + Tests + Dokumentation).
- Selbst mit der konservativen Obergrenze von 80 manuell erstellten Zeilen pro
  Arbeitstag ergibt sich bereits eine Untergrenze von 369.7
  Entwickler-Arbeitstagen.
- Unter TVoeD-Annahme mit 30 Urlaubstagen pro Jahr entspricht das fuer einen
  erfahrenen Entwickler ca. 19.5 Kalendermonaten bzw. 1.6 Arbeitsjahren; fuer
  ein 3er-Team mit 20 % Koordinationsaufschlag ca. 7.8 Kalendermonaten.
- Unter Einbezug von Thorstens Erfahrungsprofil sinkt die klassische
  Solo-Referenz fuer TinyPl0 auf ca. 236.6 Arbeitstage bzw.
  12.5 TVoeD-Kalendermonate.
- Gegen die sichtbaren 20 Git-Aktivtage ergibt sich damit ein repo-weiter
  Beschleunigungsfaktor von ca. 18.5x gegen die konservative Referenz und
  ca. 11.8x gegen die erfahrungsadjustierte Thorsten-Referenz.
- Die Historie zeigt eine massive Verdichtung durch agentische KI und
  spec-getriebene Arbeit: hoher Output in Code, Tests, Spezifikation,
  Lehrdokumentation und Infrastruktur innerhalb weniger Wochen.

## Fortschreibungsprotokoll

| Datum | Ausloeser | Eintrag |
|---|---|---|
| 2026-03-21 | Erstanlage | Basisstatistik fuer TinyPl0 angelegt; sichtbare Branch-Referenzen ausgewertet, historische Phasen aus Commits rekonstruiert, Constitution, Templates und Agent-Dateien auf Pflegepflicht synchronisiert. |
| 2026-03-22 | Methodik-Update fuer Handarbeits-Schaetzung | Die Statistik rechnet Handarbeit jetzt auf Basis von Produktionscode, Testcode und Dokumentation gemeinsam; zusaetzlich werden Monatswerte auf Basis von 21.5 Arbeitstagen pro Monat sowie TVoeD-Kalenderwerte mit 30 Urlaubstagen pro Jahr ausgewiesen. |
| 2026-03-22 | Governance-Synchronisierung zur Statistiklogik | Constitution sowie die gemeinsamen Agent-Hinweise (`AGENTS.md`, `CLAUDE.md`, `GEMINI.md`, `.github/copilot-instructions.md`) wurden auf die neue Statistiklogik synchronisiert: Handarbeits-Schaetzung umfasst nun Code, Tests und Dokumentation gemeinsam; Monats- und TVoeD-Annahmen muessen explizit genannt werden. |
| 2026-03-22 | GitHub-Codex-Spec-Kit-Skills installiert | Die lokale Codex-Skill-Struktur `.agents/skills/` mit den neun `speckit-*`-Skills wurde aus TuiVision in TinyPl0 uebernommen, damit die Spec-Kit-Kommandos auch in diesem Repository direkt als Skills verfuegbar sind. |
| 2026-03-25 | Erfahrungsadjustierte Beschleunigungsrechnung erweitert | Die Statistik fuehrt jetzt zusaetzlich zur konservativen 80-Zeilen-Referenz eine explizite Thorsten-Solo-Referenz mit Legacy-Portierungsaufschlag; dieselbe Methodik wurde in `AGENTS.md`, `CLAUDE.md`, `GEMINI.md` und `.github/copilot-instructions.md` synchronisiert. |
| 2026-03-25 | TVoeD-Stundenbasis ergänzt | Die Statistik weist zusaetzlich Stundenwerte auf Basis von `7,8 Stunden` bzw. `7 Stunden 48 Minuten` pro Arbeitstag aus; dieselbe Umrechnungsregel wurde in die gemeinsamen Agent-Dateien aufgenommen. |
| 2026-03-27 | TVoeD-Urlaubsregel ab 2027 nachgezogen | Die Statistik- und Agentenmethodik wurde auf die neue Stichtagsregel umgestellt: 30 Urlaubstage pro Jahr gelten nur bis einschliesslich 2026, ab dem Kalenderjahr 2027 werden unter TVoeD-Annahme 31 Urlaubstage bei unveraenderter 5-Tage-Woche verwendet. |
| 2026-03-27 | Agentische Spezifikationsarbeit auf `002-vm-inc-compat` | Lastenheft fuer die historische `Inc`-/`Int`-Kompatibilitaet zu einer SPEC-Kit-tauglichen Feature-Beschreibung umgebaut, `specs/002-vm-inc-compat/spec.md` und die Qualitaets-Checkliste angelegt, Branch-Einordnung und Handschaetzung fuer den Aenderungssatz fortgeschrieben. |
| 2026-03-27 | Clarify-Runde fuer `002-vm-inc-compat` | Die Spezifikation wurde in mehreren Klarstellungsschritten an die reale TinyPl0-P-Code-Logik angepasst: Scope auf textuelle VM-/P-Code-Artefakte eingegrenzt, bestehende case-insensitive Eingabelogik fuer Mnemonics uebernommen, textuelle Ausgabe auf das aktuelle lowercase-Mnemonic `int` statt auf eine neue Schreibweise festgelegt und die Terminologie zwischen historischem `Inc`, internem `Int` und textuellem `int` bereinigt. |
| 2026-03-27 | Governance-Update zur IDE-Versionslogik | Die gemeinsame Agent-Governance (`AGENTS.md`, `CLAUDE.md`, `GEMINI.md`, `.github/copilot-instructions.md` und `.specify/memory/constitution.md`) wurde so angepasst, dass fuer `Pl0.Ide` die Spec-Kit-Feature-/Branch-Nummer kuenftig sofort als kanonische PR-Nummer fuer `Minor` gilt, auch wenn die GitHub-PR noch nicht existiert. |
| 2026-03-27 | Sortierung des Fortschreibungsprotokolls vereinheitlicht | Die Eintraege im Fortschreibungsprotokoll wurden auf strikt chronologische Reihenfolge gebracht: aeltester Eintrag oben, juengster und zuletzt eingetragener Eintrag unten. Dieselbe Regel wurde in der gemeinsamen Agent-Governance fuer dieses Repository festgeschrieben. |
| 2026-03-27 | Planungsphase fuer `002-vm-inc-compat` | Auf Basis der geklaerten Spezifikation wurden die Spec-Kit-Planungsartefakte `plan.md`, `research.md`, `data-model.md`, `quickstart.md` und `contracts/pcode-text-contract.md` erzeugt, die Implementierungsschneise auf `PCodeSerializer`, Serializer-Tests und VM-Dokumentation eingegrenzt, der Codex-Agent-Kontext in `AGENTS.md` aktualisiert sowie die Statistik fuer den erweiterten agentischen Dokumentationssatz fortgeschrieben. |
| 2026-03-27 | Review- und Task-Phase fuer `002-vm-inc-compat` | Die Planungsartefakte wurden mit `checklists/planning-quality.md` formal geprueft und punktuell nachgeschaerft; anschliessend wurde `specs/002-vm-inc-compat/tasks.md` mit 14 umsetzbaren, story-orientierten Tasks fuer `PCodeSerializer`, `PCodeSerializerTests`, VM-Dokumentation, `docfx` und Statistikpflege erstellt. |
| 2026-03-27 | Analyse-Remediation fuer `002-vm-inc-compat` | Nach `speckit-analyze` wurden `specs/002-vm-inc-compat/plan.md` und `specs/002-vm-inc-compat/tasks.md` im Arbeitsbaum nachgeschaerft: DE-/EN-B2-Pflichten jetzt explizit, `docfx/curated/vm-instruction-set.md` als Touchpoint im Plan sichtbar, DocFX-Reihenfolge gegen spaete Doku-Aenderungen abgesichert und Statistikpflege auf die Implementierungsphase umformuliert; Aenderungsumfang dieser Runde vor dieser Ledger-Fortschreibung: 0 Produktionscode-Zeilen, 0 Testcode-Zeilen, +9 Dokumentationszeilen aus dem aktuellen Arbeitsbaum, konservative Handarbeits-Untergrenze 0.1 Arbeitstage bzw. 0.8 Stunden auf TVoeD-Basis, Thorsten-Solo-Referenz 0.1 Arbeitstage bzw. 0.6 Stunden, Monatsannahme weiterhin 21.5 Arbeitstage brutto bzw. 19.0 TVoeD-produktive Tage pro Kalendermonat. |
| 2026-03-27 | Formale Status-Nachschaerfung fuer `002-vm-inc-compat` | `specs/002-vm-inc-compat/spec.md` wurde nach abgeschlossener Analyse- und Remediation-Runde von `Draft` auf `Ready for Implementation` gesetzt, damit Spezifikation, Plan und Tasks denselben Reifegrad signalisieren; Aenderungsumfang dieser Runde vor dieser Ledger-Fortschreibung: 0 Produktionscode-Zeilen, 0 Testcode-Zeilen, +1 Dokumentationszeile im Arbeitsbaum, konservative Handarbeits-Untergrenze 0.0 Arbeitstage bzw. 0.1 Stunden auf TVoeD-Basis, Thorsten-Solo-Referenz 0.0 Arbeitstage bzw. 0.1 Stunden, Monatsannahme weiterhin 21.5 Arbeitstage brutto bzw. 19.0 TVoeD-produktive Tage pro Kalendermonat. |
| 2026-03-27 | Commit-/Push-Vorbereitung fuer `002-vm-inc-compat` | Vor dem angeforderten Commit/Pull-Request-Branch-Push wurden in `src/Pl0.Ide/Pl0.Ide.csproj` die Versionsfelder gemaess Governance auf `1.2.200.11` synchronisiert; dieser Schritt betrifft ein projektmetadatenbezogenes Build-Artefakt ausserhalb der Produktionscode-/Testcode-/Markdown-Taxonomie, plus diese Ledger-Fortschreibung mit +1 Dokumentationszeile im Arbeitsbaum, konservative Handarbeits-Untergrenze 0.0 Arbeitstage bzw. 0.1 Stunden auf TVoeD-Basis, Thorsten-Solo-Referenz 0.0 Arbeitstage bzw. 0.1 Stunden, Monatsannahme weiterhin 21.5 Arbeitstage brutto bzw. 19.0 TVoeD-produktive Tage pro Kalendermonat. |
| 2026-03-27 | Implementierungs- und Verifikationsphase fuer `002-vm-inc-compat` | `src/Pl0.Core/PCodeSerializer.cs` akzeptiert jetzt den historischen Alias `inc` fuer `Opcode.Int`, `tests/Pl0.Tests/PCodeSerializerTests.cs` deckt Baseline-, Alias-, Laufzeitgleichheits-, Kanonform- und Near-Miss-Faelle ab, `docs/VM_INSTRUCTION_SET.md` erklaert die Bruecke `Inc` / `Int` / `int` zweisprachig, `specs/002-vm-inc-compat/tasks.md` wurde vollstaendig abgehakt und die Abschlussvalidierung lief mit 19/19 gezielten Serializer-Tests, `docfx docfx.json` ohne Warnungen/Fehler sowie `dotnet test` mit 264/264 gruenen Tests; Aenderungsumfang dieser Runde vor dieser Ledger-Fortschreibung: +4 Produktionscode-Zeilen, +92 Testcode-Zeilen, +16 Dokumentationszeilen netto, zusaetzlich 14/14 Task-Haken in `tasks.md` ohne Nettoeffekt, konservative Handarbeits-Untergrenze 1.4 Arbeitstage bzw. 10.9 Stunden auf TVoeD-Basis, Thorsten-Solo-Referenz 0.9 Arbeitstage bzw. 7.0 Stunden, Monatsannahme weiterhin 21.5 Arbeitstage brutto bzw. 19.0 TVoeD-produktive Tage pro Kalendermonat; der DocFX-Lauf regenerierte ausserdem ausgeschlossene `api/*.yml`-Artefakte ausserhalb der Handarbeitsbasis. |
| 2026-03-28 | Lastenheft-Benennungsregel fuer implementierte Feature-Branches | Das umgesetzte Lastenheft wurde von `Lastenheft_VM_INC_OpCode.md` nach `Lastenheft_VM_INC_OpCode.002-vm-inc-compat.md` umbenannt, die Referenzen in `specs/002-vm-inc-compat/` nachgezogen und die neue Governance-Regel in `AGENTS.md`, `CLAUDE.md`, `GEMINI.md` sowie `.github/copilot-instructions.md` festgeschrieben: Sobald ein dedizierter Feature-Branch die Anforderungen eines Lastenhefts umgesetzt hat, traegt die Lastenheft-Datei den Branch-Suffix zur dauerhaften Rueckverfolgbarkeit; Aenderungsumfang dieser Runde vor dieser Ledger-Fortschreibung: 0 Produktionscode-Zeilen, 0 Testcode-Zeilen, +9 Dokumentationszeilen netto im Arbeitsbaum zuzueglich einer Dateiumbenennung, konservative Handarbeits-Untergrenze 0.1 Arbeitstage bzw. 0.7 Stunden auf TVoeD-Basis, Thorsten-Solo-Referenz 0.1 Arbeitstage bzw. 0.5 Stunden, Monatsannahme weiterhin 21.5 Arbeitstage brutto bzw. 19.0 TVoeD-produktive Tage pro Kalendermonat. |
| 2026-03-28 | Lastenheft-Benennungsregel rueckwirkend auf `001-l10n-backend` angewendet | Das bereits umgesetzte L10N-Lastenheft wurde von `Lastenheft_L10N.md` nach `Lastenheft_L10N.001-l10n-backend.md` umbenannt, die Verweise in `specs/001-l10n-backend/` und im Dokument selbst auf den neuen Dateinamen umgestellt und damit die neue Traceability-Regel auch fuer den ersten Spec-Kit-Feature-Branch rueckwirkend konsistent angewendet; Aenderungsumfang dieser Runde vor dieser Ledger-Fortschreibung: 0 Produktionscode-Zeilen, 0 Testcode-Zeilen, +6 Dokumentationszeilen netto im Arbeitsbaum zuzueglich einer Dateiumbenennung, konservative Handarbeits-Untergrenze 0.1 Arbeitstage bzw. 0.5 Stunden auf TVoeD-Basis, Thorsten-Solo-Referenz 0.0 Arbeitstage bzw. 0.3 Stunden, Monatsannahme weiterhin 21.5 Arbeitstage brutto bzw. 19.0 TVoeD-produktive Tage pro Kalendermonat. |
| 2026-03-30 | Inklusions-Leitsatz und DocFX-A11y-Baseline verankert | `README.md`, `AGENTS.md`, `CLAUDE.md`, `GEMINI.md` und `.github/copilot-instructions.md` wurden um den Leitsatz `Programmierung #include<everyone>` ergaenzt. Fuer TinyPl0 bedeutet das: Lernmaterialien, Handbuchtexte und erzeugte DocFX-/API-Dokumentation muessen fuer Braille-Zeile, Screenreader und Textbrowser nutzbar bleiben. Zusaetzlich ist fuer DocFX-basierte HTML-Dokumentation WCAG 2.2 AA als praktische Baseline vermerkt; nach jedem DocFX-Neubau soll ein textorientierter A11y-Review mit Playwright/axe und `lynx` erfolgen. Diese Runde war reine Governance-/Doku-Arbeit mit `0` Produktionscode-Zeilen, `0` Testcode-Zeilen und ca. `+47` Dokumentationszeilen netto. Konservative Manualreferenz: 80 Zeilen/Tag = `0.6` Tage (ca. `4.7` Stunden); Thorsten-Solo-Referenz: 125 Zeilen/Tag = `0.4` Tage (ca. `3.0` Stunden); sichtbares Arbeitsfenster: 1 kurze Agentensitzung am 2026-03-30. |
| 2026-03-30 | Bilinguale Abschlusspruefung und A11Y-Gate in Pflichtenheften verankert | `Pflichtenheft_PL0_CSharp_DotNet10.md`, `Pflichtenheft_PL0_Dokumentation.md` und `Pflichtenheft_IDE.md` nennen jetzt ausdruecklich die Abschlusspruefpunkte fuer Bilingualitaet, CEFR-B2-Niveau und A11Y. Zusaetzlich ist fuer grosse normative Dokumente eine synchron gepflegte `.EN.md`-Parallelfassung als zulaessige, uebersichtlichere Lieferform dokumentiert. Fuer DocFX-basierte HTML-Dokumentation ist die A11Y-Pflicht mit WCAG 2.2 AA, textorientiertem Review nach `docfx` sowie Nutzbarkeit fuer Braille-Zeile, Screenreader und Textbrowser Teil der Abnahme. Diese Runde war reine Dokumentationsarbeit mit `0` Produktionscode-Zeilen, `0` Testcode-Zeilen und ca. `+10` Dokumentationszeilen netto. Konservative Manualreferenz: 80 Zeilen/Tag = `0.1` Tage (ca. `1.0` Stunden); Thorsten-Solo-Referenz: 125 Zeilen/Tag = `0.1` Tage (ca. `0.6` Stunden); sichtbares Arbeitsfenster: 1 kurze Agentensitzung am 2026-03-30. |
| 2026-03-30 | Parent-Guidance bewusst auf repo-uebergreifende Regeln begrenzt | In den lokalen Guidance-Dateien von `TinyPl0` ist jetzt ausdruecklich vermerkt, dass `/Users/thorstenhindermann/RiderProjects/AGENTS.md` nur gemeinsame Basisregeln fuer mehrere Repositories traegt. Repository-spezifische Build-, Test-, Workflow-, Architektur- und Feature-Vorgaben bleiben bewusst in `TinyPl0` selbst und sind dort die spezifischere Autoritaet. Diese Runde war reine Dokumentationsarbeit mit `0` Produktionscode-Zeilen, `0` Testcode-Zeilen und ca. `+10` Dokumentationszeilen netto. Konservative Manualreferenz: 80 Zeilen/Tag = `0.1` Tage (ca. `1.0` Stunden); Thorsten-Solo-Referenz: 125 Zeilen/Tag = `0.1` Tage (ca. `0.6` Stunden); sichtbares Arbeitsfenster: 1 kurze Agentensitzung am 2026-03-30. |
| 2026-03-30 | Gemeinsame Governance- und Statistik-Baseline mit TuiVision abgeglichen | `AGENTS.md`, `CLAUDE.md`, `GEMINI.md`, `.github/copilot-instructions.md`, `README.md`, die drei Pflichtenhefte und `docs/project-statistics.md` wurden gegen die repo-uebergreifende Oberbasis aus `/Users/thorstenhindermann/RiderProjects/AGENTS.md`, die Merknote `project-statistics-tail-block.md` und den gemeinsamen Governance-/Doku-Stand von `TuiVision` abgeglichen. Nachgezogen wurden nur gemeinsame Regeln: `.EN.md` fuer grosse normative Dokumente bei kanonischer deutscher Fassung, formale Abschlusskriterien fuer DE-first/EN-second auf CEFR-B2 und fuer den dokumentierten A11Y-Nachweis nach `Programmierung #include<everyone>`, die DocFX-Folgepruefung mit Playwright/axe und `lynx`, text-first-A11Y fuer Braille-Zeile, Screenreader und Textbrowser sowie der finale `## Gesamtstatistik`-Block mit ASCII-Diagrammen. Zusaetzlich wurden fuer den anstehenden Branch-Commit die IDE-Versionsfelder in `src/Pl0.Ide/Pl0.Ide.csproj` auf `1.2.209.14` synchronisiert und der IDE-Worklog in `Pflichtenheft_IDE.md` fortgeschrieben. Diese Runde war reine Governance-/Doku-Arbeit mit `0` Produktionscode-Zeilen, `0` Testcode-Zeilen und ca. `+135` Dokumentationszeilen netto zuzueglich Projektmetadatenpflege ausserhalb der Markdown-Taxonomie. Konservative Manualreferenz: 80 Zeilen/Tag = `1.7` Tage (ca. `13.2` Stunden); Thorsten-Solo-Referenz: 125 Zeilen/Tag = `1.1` Tage (ca. `8.4` Stunden); sichtbares Arbeitsfenster: 1 Agentensitzung am 2026-03-30. |
| 2026-05-05 | Constitution- und Preset-Sync nach Sechs-Preset-Integration | Die vorhandene `.specify/memory/constitution.md` wurde gegen die sechs neu installierten Spec-Kit-Presets geprueft. Ergebnis: A11Y-, Agent-Parity-, Cross-Platform-, Security- und Secure-Architecture-Governance waren bereits weitgehend gespiegelt; nachgezogen werden musste der allgemeine iSAQB-/arc42-Architektur-Grundsatz samt Evidenzpfad `docs/architecture/`. Dafuer wurden Constitution, Spec-Kit-Templates, Command-Templates sowie `AGENTS.md`, `CLAUDE.md`, `GEMINI.md` und `.github/copilot-instructions.md` synchron aktualisiert. Vor dem angeforderten Commit/Pull wurden ausserdem die IDE-Versionsfelder auf den neuen Zielstand `1.2.252.14` angehoben. Aenderungsumfang dieser Runde vor dieser Ledger-Fortschreibung: `0` Produktionscode-Zeilen, `0` Testcode-Zeilen und `+162` Dokumentationszeilen netto zuzueglich Projektmetadatenpflege ausserhalb der Markdown-Taxonomie. Konservative Manualreferenz: `2.0` Tage bzw. `15.8` Stunden; Thorsten-Solo-Referenz: `1.3` Tage bzw. `10.1` Stunden; sichtbares Arbeitsfenster: 1 Agentensitzung am 2026-05-05. |
| 2026-06-05 | Didaktische Inline-Code-Kommentar-Haertung vorbereitet | `Lastenheft_Quellcode_Doku.md` wurde zum Specify-ready Intake fuer eine moderate Inline-Kommentar-Haertung ausgebaut. Der Lauf soll Compiler-, VM-, CLI-, IDE- und Test-Helfer-Flows pruefen, ohne Runtime-Verhalten zu aendern oder jede Methode zu kommentieren. `AGENTS.md`, `CLAUDE.md`, `GEMINI.md` und `.github/copilot-instructions.md` halten nun fest, dass neue oder geaenderte nicht-triviale Logik auf didaktischen Kommentarbedarf geprueft wird und Kommentare Warum, Trade-off, Randbedingung, historische Abweichung oder Proof-Grenze erklaeren muessen. Die IDE-Versionsfelder wurden fuer diesen Bot-Commit auf `1.2.262.14` fortgeschrieben. Validierung: Doku-/Guidance-Suchcheck und `git diff --check`; keine Build-/Test-/DocFX-Ausfuehrung, weil nur Lastenheft, Guidance, Statistik und Versionsmetadaten geaendert wurden. |
| 2026-06-18 | Claude-Code-Review fuer Release-Please-Bot freigegeben | Die `action_required` GitHub-Actions-Runs fuer Release-Please-PR `#29` wurden per `gh run rerun` neu gestartet. CI, Gitleaks, Agent-Secret-Scan, Homogeneity Check und Docs Pages liefen danach erfolgreich; der einzige echte Fehler lag im Workflow `Claude Code Review`, weil `anthropics/claude-code-action@v1` den ausloesenden `github-actions[bot]` ohne Allowlist ablehnt. `.github/workflows/claude-code-review.yml` erlaubt jetzt explizit `github-actions[bot]`, ohne `'*'` fuer alle Bots zu setzen. Aenderungsumfang vor dieser Ledger-Fortschreibung: `0` Produktionscode-Zeilen, `0` Testcode-Zeilen und `+1` Workflow-Konfigurationszeile, zusaetzlich Projektmetadatenpflege in `src/Pl0.Ide/Pl0.Ide.csproj` auf `1.2.269.14` und IDE-Worklog-Fortschreibung. Validierung: GitHub-Run-Logs/PR-Checks, Review-Thread-Pruefung ohne offene Kommentare und `git diff --check`; kein lokaler `dotnet build`/`dotnet test`, damit der Buildzaehler nicht ohne fachlichen Build-Lauf erhoeht wird. |
| 2026-06-19 | Lastenheft-Abarbeitungsreihenfolge fuer spaetere Spec-Kit-Laeufe | `Lastenheft_Abarbeitungsreihenfolge.md` wurde als sichtbarer Root-Arbeitsvorrat angelegt. Es ordnet alle vorhandenen Lastenhefte in aktive Spec-Kit-Reihenfolge, erledigte Referenzdokumente und bewusst blockierte Hochrisiko-Themen ein. Die aktive Reihenfolge startet mit Governance-/Security-/Kommentar- und Dokumentationslaeufen, fuehrt danach IDE-L10N/A11Y, Options-, VM-CLI- und IDE-PAsm/PCod-Arbeit und stellt Optimierung sowie CLR-Backend hinter ein explizites Architektur-/Governance-Gate. Aenderungsumfang vor dieser Ledger-Fortschreibung: `0` Produktionscode-Zeilen, `0` Testcode-Zeilen und `+74` Dokumentationszeilen netto, zusaetzlich Projektmetadatenpflege in `src/Pl0.Ide/Pl0.Ide.csproj` auf `1.2.270.14` und IDE-Worklog-Fortschreibung. Validierung: vollstaendige Lastenheft-Sichtung, Spec-Kit-Artefaktabgleich, YAML-/Build-unabhaengiger Dokumentationscheck via `git diff --check`; kein lokaler `dotnet build`/`dotnet test`, weil nur Dokumentation und Versionsmetadaten geaendert wurden. |
| 2026-06-19 | Lastenheft-Dateiname `CSharp` fuer PR-Review korrigiert | Die Copilot-Review-Anmerkung in PR `#32` wurde aufgegriffen: Die falsch geschriebene PL0-CSharp-Datei wurde per Git-Rename nach `Lastenheft_PL0_CSharp_DotNet10.md` umbenannt und die sichtbare Referenz in `Lastenheft_Abarbeitungsreihenfolge.md` aktualisiert. Aenderungsumfang vor dieser Ledger-Fortschreibung: `0` Produktionscode-Zeilen, `0` Testcode-Zeilen und `+2` Dokumentationszeilen netto zuzueglich einer Dateiumbenennung, ausserdem Projektmetadatenpflege in `src/Pl0.Ide/Pl0.Ide.csproj` auf `1.2.271.14` und IDE-Worklog-Fortschreibung. Validierung: repo-weite Altname-Suche, Git-Dateiliste, `git diff --check` und erneute PR-Check-Pruefung; kein lokaler `dotnet build`/`dotnet test`, weil nur Dokumentation und Versionsmetadaten geaendert wurden. |
| 2026-07-23 | Intake Authoring und Review | 13 aktive Alt-Intakes hashgebunden adoptiert und einen neuen IDE-L10N-Intake aus dem archivierten Feature-001-Restscope abgeleitet; 14/14 einzeln und als Serie `Ready`, ohne Produktcodeänderung. |
| 2026-07-26 | Requirements- und Intake-Bestand abgeglichen | Ein reproduzierbarer read-only Audit klassifiziert 14 aktive Intakes, zwei abgeschlossene Intakes, drei historische Referenz-Lastenhefte und drei Pflichtenheft-Baselines. Elf Intakes bleiben offen, Constitution ist teilweise erfuellt, Optimierung und CLR bleiben durch geltende Architekturregeln blockiert. Der getrennte Folge-PR soll die Baselines einfrieren und den IDE-Arbeitsverlauf aus `Pflichtenheft_IDE.md` herausloesen; kein Spec-Kit-Feature und keine Produkt-, API-, Abhaengigkeits- oder Laufzeitaenderung wurden gestartet. |
| 2026-07-26 | Requirements- und Intake-Struktur konsolidiert | Drei Pflichtenhefte wurden hashgebunden als read-only Baselines eingefroren. Vierzehn aktive, zwei abgeschlossene und drei historische Referenz-Intakes liegen nun getrennt; eine kanonische Serie, supersedierende Receipts und config-gesteuerte Bash-/PowerShell-/CI-Validatoren ersetzen den Root-Dateibestand. Künftige IDE-Einträge stehen in `docs/ide-worklog.md`. Constitution ist genau der eine `Eligible` Intake; Optimierung und CLR bleiben blockiert. |
| 2026-08-29 | Embeddable VM und NuGet-Pakete als Intake und Serienziel aufgenommen | Auf Branch `codex/embeddable-vm-nuget-intake` wurde der genehmigte TinyPl0-Intake fuer die Bibliothekspakete `TinyPl0.Core` und `TinyPl0.Vm` angelegt und an Position 10 hinter VM/CLI sowie vor der IDE-Erweiterung in die kanonische Serie aufgenommen. Gefordert sind eine begrenzte normale und schrittweise VM-Ausfuehrung, Cancellation, strukturierte Ergebnisse, isoliertes I/O und die direkte, versionsgleiche Veroeffentlichung beider stabiler Pakete auf NuGet.org samt Supply-Chain-Evidenz; lokaler Package-Bau und eine spaetere externe Veroeffentlichung bleiben getrennte Autoritaeten. Vorgaengermanifest und -receipt wurden byteidentisch archiviert, der Nachfolger supersediert sie mit erhaltener Lineage; Governance-Renderer, Alignment-Kardinalitaet und Coverage-Nachweis wurden auf 15 Ziele und zehn Gates nachgezogen. Aenderungsumfang vor dieser Ledger-Fortschreibung: `0` Produktionscode-Zeilen, `0` Testcode-Zeilen und `+705 / -53` Dokumentations-, Governance- und Automationszeilen einschliesslich unveraenderbarer Archivevidenz. Konservative Manualreferenz: 80 Zeilen/Tag = `8.8` Tage (ca. `68.7` Stunden); Thorsten-Solo-Referenz: 125 Zeilen/Tag = `5.6` Tage (ca. `44.0` Stunden); bei einem sichtbaren Aktivtag entspricht dies einem blended repository speedup von `8.8x` bzw. `5.6x`. Sichtbares Arbeitsfenster: 1 Agentensitzung am 2026-08-29. Validierung: Intake- und Serienvalidatoren in Bash und PowerShell, Gesamt-Alignment, JSON-Parsing, Hash-/Archivpruefung und `git diff --check`; kein `dotnet build`/`dotnet test`, weil keine Produkt-, Test-, API- oder Laufzeitaenderung erfolgte. |
| 2026-08-29 | Aktualisierte TinyPl0-Serie mit 15 Zielen formal reviewed | Der schema-1.1-Serienreview `a6c1acb6-b75e-4875-a968-e5afb90bb289` prueft alle 15 aktuellen Zielhashes, fuenf Wurzeln, zehn verbindliche Kanten, die interne VM/CLI-zu-Paket-zu-IDE-Uebergabe, den externen TinyCalc-Handoff und die Delivery-Authority-Grenzen. Ergebnis ist `NeedsRemediation`: Finding `IR001` bewertet mit `Medium`, dass der lernendenorientierte Embeddable-VM-/NuGet-Intake fortgeschrittene Begriffe wie SemVer, CancellationToken, SBOM, VEX, SLSA, STRIDE, CAPEC und Provenance nicht bei erster Verwendung auf CEFR-B2-Niveau erklaert. Es wurden keine Risiken akzeptiert und keine offenen Fragen erzeugt. Der fruehere 14-Ziele-Review wird durch ID und Artefakthashes explizit supersediert. Aenderungsumfang dieses Review-Artefaktsatzes vor der Ledger-Fortschreibung: `0` Produktionscode-Zeilen, `0` Testcode-Zeilen und `+173 / -29` Dokumentations-, Governance- und Automationszeilen. Konservative Manualreferenz: 80 Zeilen/Tag = `2.2` Tage (ca. `16.9` Stunden); Thorsten-Solo-Referenz: 125 Zeilen/Tag = `1.4` Tage (ca. `10.8` Stunden); bei einem sichtbaren Aktivtag entspricht dies einem blended repository speedup von `2.2x` bzw. `1.4x`. Sichtbares Arbeitsfenster: dieselbe Agentensitzung am 2026-08-29. Validierung: Review-Validatoren in Bash und PowerShell, vollstaendiges Requirements-Alignment in beiden Varianten, Generator-Reproduktion, JSON-Pruefung und `git diff --check`; kein Produkt-Build, Testlauf, DocFX-Lauf oder Intake-Ausfuehrungsstart. |
| 2026-08-29 | Review-Finding IR001 repariert und Serie vollstaendig neu geprueft | Der ausdruecklich autorisierte `speckit-intake-repair`-Lauf ergaenzte im Embeddable-VM-/NuGet-Intake einen deutsch-/englischsprachigen CEFR-B2-Begriffsblock fuer Hostvertrag, Run/Step-Paritaet, SemVer, CancellationToken, SBOM, VEX, Provenance/SLSA, STRIDE/CAPEC und OpenSSF Scorecard. Scope, Nicht-Ziele, Anforderungen, Abnahmeschwellen, Reihenfolge, Gates und Delivery Authority blieben unveraendert. Receipt, Manifest, Coverage und Review-Hashes wurden nachgezogen; der vollstaendige Nachfolgereview `78435231-e579-486f-8d80-8192781c127d` umfasst erneut 15 Ziele und schliesst mit `Ready`, null Findings, null akzeptierten Risiken und null offenen Fragen. Das `NeedsRemediation`-Ergebnis bleibt mit ID, Hashes, Finding und Reparaturautoritaet als Supersession-Evidenz erhalten. Aenderungsumfang dieses Reparatur- und Re-Review-Satzes gegen den unmittelbar vorherigen Arbeitsstand: `0` Produktionscode-Zeilen, `0` Testcode-Zeilen und `+65` Dokumentations-, Governance- und Automationszeilen netto. Konservative Manualreferenz: 80 Zeilen/Tag = `0.8` Tage (ca. `6.3` Stunden); Thorsten-Solo-Referenz: 125 Zeilen/Tag = `0.5` Tage (ca. `4.1` Stunden); bei einem sichtbaren Aktivtag entspricht dies einem blended repository speedup von `0.8x` bzw. `0.5x`. Sichtbares Arbeitsfenster: dieselbe Agentensitzung am 2026-08-29. Validierung: Authoring- und Review-Validatoren in Bash und PowerShell, vollstaendiges Requirements-Alignment, Generator-Reproduktion, JSON-, Hash-, Statistik- und `git diff --check`-Pruefung; keine Implementierung, kein Build/Test/DocFX und keine Remote- oder NuGet-Veroeffentlichung. |
| 2026-08-29 | MergeAndSync-Lieferung fuer Embeddable-VM-/NuGet-Intake vorbereitet | Fuer den fokussierten PR wurde eine bilinguale Beschreibung mit Problem, Loesung, Risiken und Testplan angelegt. Sie dokumentiert ausdruecklich, dass dieser Liefergegenstand nur Intake- und Governance-Artefakte umfasst, weder Host-API noch Pakete implementiert oder veroeffentlicht und keine NuGet-Publikationsautoritaet erteilt. Zusaetzlicher Aenderungsumfang vor dieser Ledger-Fortschreibung: `0` Produktionscode-Zeilen, `0` Testcode-Zeilen und `+61` Dokumentationszeilen. Konservative Manualreferenz: 80 Zeilen/Tag = `0.8` Tage (ca. `5.9` Stunden); Thorsten-Solo-Referenz: 125 Zeilen/Tag = `0.5` Tage (ca. `3.8` Stunden); sichtbares Arbeitsfenster: dieselbe Agentensitzung am 2026-08-29. Der Nutzer hat Commit, Push und `MergeAndSync` mit Admin-Bypass fuer diesen PR ausdruecklich autorisiert. |
| 2026-08-29 | Autonomer Constitution-Lauf `codex/003-constitution-change` | Der bindende Constitution-Intake wurde in einem vollständigen Spec-Kit-Lauf spezifiziert, geplant, analysiert und umgesetzt. Die Arbeitspakete umfassen das TinyPl0-Addendum für didaktische und sprachliche Klarheit, atomare Agenten-/Template-Governance, die aktive CS1591-Schranke mit Rot-Grün-Guard, ergänzte öffentliche XML-Verträge, DocFX-Regeneration, dauerhafte WCAG-2.2-AA-Remediation, Node-24-/Playwright-/axe- und Lynx-Evidence, Coverage-Remediation, NIST-SSDF-/CWE- und Dependency-Review sowie diese Statistikfortschreibung. Umfang vor diesem Ledger-Eintrag: `+24 / -15` Produktionscode-Zeilen, `+78 / -0` Testcode-Zeilen und `+4883 / -124` manuell zugeordnete Dokumentations-, Governance-, Konfigurations- und Evidence-Zeilen; zusätzlich regenerierte DocFX `+715 / -645` getrackte API-YAML-Zeilen, die nicht in die Handarbeitsbasis eingehen. Die `4985` hinzugefügten manuell zugeordneten Zeilen entsprechen bei 80 Zeilen/Arbeitstag `62.3` Tagen bzw. `486.0` Stunden und bei der Thorsten-Solo-Basis von 125 Zeilen/Arbeitstag `39.9` Tagen bzw. `311.1` Stunden, jeweils mit `7.8` Stunden pro Tag. Bei einem sichtbaren Aktivtag ist dies ein blended repository speedup von `62.3x` bzw. `39.9x`, keine Stoppuhrmessung. Sichtbares Arbeitsfenster: eine autonome Agentensitzung am 2026-08-29. Validierung: Release-Build ohne Warnung/Fehler, 266/266 Tests, Coverage `70.23 %`, DocFX ohne Fehler, drei axe-Seiten ohne Verstoß, drei nicht leere Lynx-Dumps, keine bekannte anfällige NuGet-Abhängigkeit sowie Governance-, Scope- und Secure-Diff-Prüfung. |
| 2026-08-29 | Kausaler Post-Merge-Abschluss fuer `003-constitution-change` | Nach PR `#68` wurde der gemergte Head kausal abgeschlossen: lokales und Remote-`main` wurden auf Merge `4873a358` synchronisiert, schema-2.0-PreMerge-/PostMerge-Evidenz validiert, das unveraenderte Constitution-Lastenheft nach `requirements/intakes/archive/Lastenheft_Constitution_Change.003-constitution-change.md` verschoben, die kanonische Intake-Serie mit byteidentischem Vorgaengerarchiv fortgeschrieben und eine evidenzgebundene Retrospektive samt portablem Handoff erstellt. Der Folge-Intake ist nur `Eligible` und wurde nicht gestartet. Der erste PR-#69-Lauf deckte zudem eine plattformuebergreifende Aktivziel-Annahme im Generator auf; Renderer, Alignment-Validator und die paarigen PowerShell-/Bash-Einstiege unterscheiden nun aktive Ziele von abgeschlossenen Archivzielen, ohne einen neuen Intake-Review zu behaupten. Die zugehoerigen Negativ-Fixtures wurden an die neue Lifecycle-Semantik angepasst. Umfang vor diesem Ledger-Eintrag: `+3 / -3` Projektmetadatenzeilen, `+3 / -3` Testcode-Zeilen und `+532 / -144` Dokumentations-, Governance-, Automations-, Archiv- und Evidence-Zeilen; die `538` hinzugefuegten manuell zugeordneten Zeilen entsprechen bei 80 Zeilen/Arbeitstag `6.7` Tagen beziehungsweise `52.5` Stunden und bei 125 Zeilen/Arbeitstag `4.3` Tagen beziehungsweise `33.6` Stunden. Bei einem sichtbaren Aktivtag entspricht dies einem blended repository speedup von `6.7x` beziehungsweise `4.3x`, keiner Stoppuhrmessung. Validierung: Serienmanifest und Receipt in PowerShell und Bash, Renderer/Alignment in beiden Einstiegspfaden, acht positive/negative Alignment-Fixtures, terminaler Run-State 73/73, PostMerge-Gate-Validator, Release-Build mit 0 Warnungen/0 Fehlern und 266/266 Tests; IDE-Version fuer den sechsstufigen Closeout-Kandidaten `1.3.440.32`. |
| 2026-08-29 | Next-Intake-Aussage nach Constitution-Abschluss repariert | Der schlanke Requirements-Index nennt nun synchron auf Deutsch und Englisch `Lastenheft_Secure-Development-Hardening.md` statt des bereits archivierten Constitution-Intakes als bevorzugtes naechstes Ziel. Manifest, Receipt-Lineage, Reihenfolge, Zielhashes, Lifecycle, Archive und Intake-Inhalte blieben unveraendert; kein Intake wurde gestartet. Umfang vor diesem Ledger-Eintrag: `0` Produktionscode-Zeilen, `0` Testcode-Zeilen, `+5 / -5` Requirements-Dokumentationszeilen, `+3 / -3` IDE-Versionsmetadatenzeilen und `+7 / -0` Statistik-Konfigurationszeilen. Die `15` hinzugefuegten manuell zugeordneten Zeilen entsprechen bei 80 Zeilen/Arbeitstag `0.2` Tagen beziehungsweise `1.5` Stunden und bei 125 Zeilen/Arbeitstag `0.1` Tagen beziehungsweise `0.9` Stunden; dies ist bei einem sichtbaren Aktivtag ein blended repository speedup von `0.2x` beziehungsweise `0.1x`, keine Stoppuhrmessung. Sichtbares Arbeitsfenster: eine kurze Agentensitzung am 2026-08-29. Validierung: Schema-2.0-Alignment, Serienmanifest, Receipt, Pfad- und Hashbindung jeweils ueber PowerShell und Bash sowie `git diff --check`; kein `dotnet build` oder `dotnet test`, weil weder Produktcode noch Tests, APIs oder Laufzeitverhalten geaendert wurden. Finale PR-#70-Branch-Version: `1.70.443.32`. |
| 2026-08-29 | Aktuelle 15-Ziele-Serie nach Constitution-Archivierung neu reviewed | Der Series-Review `357ed01f-f120-4634-8596-45e7baffa17d` bindet alle 15 aktuellen Manifestziele einschliesslich des archivierten, abgeschlossenen Constitution-Ziels neu an ihre normalisierten Hashes. Fuenf Wurzeln, zehn Abhaengigkeiten, Reihenfolge, Governance, Lernenden- und A11Y-Policy, NIST-SSDF-/CWE-Sicherheitsrahmen, Evidenz und Delivery-Authority-Grenzen wurden vollstaendig geprueft. Ergebnis: `Ready`, null Findings, null akzeptierte Risiken und null offene Fragen. Das stale Ergebnis `78435231-e579-486f-8d80-8192781c127d` bleibt mit unveraenderten Hashes als Supersession-Evidenz archiviert; Manifest, Receipt, Lifecycle, Reihenfolge, Archive und Intake-Inhalte wurden nicht geaendert und kein Intake gestartet. Umfang vor diesem Ledger-Eintrag: `0` Produktionscode-Zeilen, `0` Testcode-Zeilen, `+192 / -82` Review-, Governance-, Automations- und Evidence-Zeilen, `+3 / -3` IDE-Versionsmetadatenzeilen und `+7 / -0` Statistik-Konfigurationszeilen. Die `202` hinzugefuegten manuell zugeordneten Zeilen entsprechen bei 80 Zeilen/Arbeitstag `2.5` Tagen beziehungsweise `19.7` Stunden und bei 125 Zeilen/Arbeitstag `1.6` Tagen beziehungsweise `12.6` Stunden; dies ist bei einem sichtbaren Aktivtag ein blended repository speedup von `2.5x` beziehungsweise `1.6x`, keine Stoppuhrmessung. Sichtbares Arbeitsfenster: eine kurze Agentensitzung am 2026-08-29. Validierung: Review und vollstaendiges Requirements-Alignment jeweils in PowerShell und Bash, acht positive/negative Alignment-Fixtures, Generator-Reproduktion, JSON-, Hashschutz- und `git diff --check`-Pruefung; kein `dotnet build` oder `dotnet test`, weil kein Produktcode, Testcode, API- oder Laufzeitverhalten geaendert wurde. Finale PR-#71-Branch-Version: `1.71.446.32`. |
| 2026-08-30 | Secure-Development-Hardening 004 bis zur T084-Grenze umgesetzt | Der autonome Feature-Lauf hat die 157-Punkte-Sicherheitsbewertung, Architektur-, Bedrohungs-, ASVS-, Abhaengigkeits-, SBOM-, CVD-, Baseline-, Gitignore- und WCAG-2.2-AA-Evidenz sowie die begrenzte VM-Instruktionsbudget-Option umgesetzt. Die sechs bedingten Pakete und die VM-Rot-Gruen-Nachweise sind abgeschlossen; der finale Lieferzyklus ab T085 bleibt absichtlich offen. Umfang vor diesem Ledger-Eintrag: `+235 / -20` Produktionscode-Zeilen, `+489 / -0` Testcode-Zeilen und `+25097 / -170` Dokumentations-, Governance-, Automations-, Konfigurations-, Ressourcen- und Evidence-Zeilen. Regenerierte API-YAML umfasst zusaetzlich `+466 / -134` Zeilen und ist aus der Handarbeitsbasis ausgeschlossen. Die `25821` manuell zugeordneten hinzugefuegten Zeilen entsprechen bei 80 Zeilen/Arbeitstag `322.8` Tagen beziehungsweise `2517.5` Stunden und bei der Thorsten-Solo-Basis von 125 Zeilen/Arbeitstag `206.6` Tagen beziehungsweise `1611.2` Stunden, jeweils mit `7.8` Stunden pro Tag. Bei einem sichtbaren Aktivtag am 2026-08-30 entspricht dies einem blended repository speedup von `322.8x` beziehungsweise `206.6x`, keiner Stoppuhrmessung. Validierung: VM-Rotnachweis, anschliessend `2/2` Options- und `2/2` VM-Budgettests sowie `88/88` Lokalisierungstests; DocFX zuvor ohne Fehler mit sieben vorbestehenden Linkwarnungen; akzeptierter Hostlauf mit `3/3` Chromium-Seiten, null axe-Verstoessen und zwei tokengeprueften Lynx-Dumps; keine gemeldete npm-Schwachstelle; Assessment-, Dokumentationsauswirkungs- und Statistikvalidatoren. Der vollstaendige finale Build-/Test-/Coverage-Zyklus ist erst ab T090 vorgesehen. English: The same evidence set reaches the intentional T084 boundary without claiming the later delivery, full-suite, remote, or merge gates. |
| 2026-08-30 | Sandbox-gestützte Secure-Development-Bewertung 005 umgesetzt | Der strikt serielle autonome Lauf bewertet `absdd-image-sandbox` am unveränderlichen Referenzcommit für TinyPl0, ohne Produktcode, Tests, Sandbox-Image/-Konfiguration oder bestehende `docs/security/`-Evidence zu ändern. Zwölf CL-12-Punkte, symbolische Mount-/Schreibgrenzen, die Sandbox/Lokal/CI-/HumanOnly-Arbeitsortmatrix, getrennte Produkt-/Image-Lieferkettenevidenz und acht vollständige FUP-SBX-Folgeaufgaben sind dokumentiert. Ergebnis: reguläre/autonome Sandbox-Schreibarbeit `Not Ready`; ein späterer Read/Build/Test-Pilot bleibt `Conditional/Open` und braucht menschliche Freigabe, exakten Image-Digest, minimalen TinyPl0-Mount, Secret-Trennung, aktuelle Egress-Entscheidung und reale Baseline-Evidence. Umfang dieses Implementierungsschnitts: `0` Produktionscode-Zeilen, `0` Testcode-Zeilen und `+2446 / -0` Dokumentations-, Governance-, Konfigurations- und Evidence-Zeilen netto einschließlich Statistikphase; Versionsmetadaten folgen ohne Nettozeilenwirkung. Die `2446` Zeilen entsprechen bei 80 Zeilen/Arbeitstag `30.6` Tagen beziehungsweise `238.5` Stunden und bei der Thorsten-Solo-Basis von 125 Zeilen/Arbeitstag `19.6` Tagen beziehungsweise `152.6` Stunden, jeweils mit `7.8` Stunden pro Tag. Das sind bei 21.5 Arbeitstagen pro Monat etwa `1.4` beziehungsweise `0.9` Arbeitsmonate; unter der für 2026 geltenden TVoeD-Annahme bleiben 30 Urlaubstage pro Jahr berücksichtigt. Bei einem sichtbaren Aktivtag am 2026-08-30 entspricht dies einem blended repository speedup von `30.6x` beziehungsweise `19.6x`, keiner Stoppuhrmessung. Validierung: 4/4 akzeptierte Input-Hashes, 7/7 vorhandene Phasenresultate, Manifest/Receipt/Ready-Review, erwartetes Dokumentvertrag-Rot und unverändertes Grün, 12/12 CL-Abschnitte, 13/13 Maschinen-Gates, 8/8 Follow-ups, Scope-, Secret-/Privatpfad-, DE/EN-B2- und text-first-Prüfung. Kein `dotnet build`, `dotnet test`, Coverage-, DocFX-, axe- oder `lynx`-Lauf wurde gestartet, weil keine ausführbare Produkt-/API-/HTML-Fläche geändert wurde. English: The documentation-only slice records the same conservative Not Ready/Conditional Pilot boundary and does not claim runtime or approval evidence. |
| 2026-08-30 | Autonomen Sandbox-Lauf 005 kausal abgeschlossen | Nach dem Produktmerge von PR 75 wurde der bindende Sandbox-Intake byte-identisch archiviert, die 15-Ziel-Serie mit 5 Wurzeln und 10 Abhängigkeiten fortgeschrieben und Run 005 mit 69/69 Aufgaben, Retrospektive und portablem Handoff terminalisiert. Der nächste Intake `Lastenheft_Quellcode_Doku.md` ist nur als `Eligible` ausgewiesen und wurde nicht gestartet. Umfang des Closeouts: `0` Produktionscode-Zeilen, `0` Testcode-Zeilen und `+449 / -107` Dokumentations-, Governance-, Konfigurations- und Evidence-Zeilen, netto `342` Zeilen einschließlich Statistikphase; reine IDE-Versionsmetadaten haben keine Nettozeilenwirkung. Die `342` Nettozeilen entsprechen bei 80 Zeilen/Arbeitstag `4.3` Tagen beziehungsweise `33.3` Stunden und bei der Thorsten-Solo-Basis von 125 Zeilen/Arbeitstag `2.7` Tagen beziehungsweise `21.3` Stunden, jeweils mit `7.8` Stunden pro Tag. Das sind bei 21.5 Arbeitstagen pro Monat etwa `0.2` beziehungsweise `0.1` Arbeitsmonate; für 2026 gelten 30 Urlaubstage pro Jahr. Bei einem sichtbaren Aktivtag am 2026-08-30 entspricht dies einem blended repository speedup von `4.3x` beziehungsweise `2.7x`, keiner Stoppuhrmessung. Validierung: identischer Intake-Hash, PowerShell-/Bash-Manifest- und Receipt-Prüfung, Schema-2.0-Governance, Renderer, Alignment, terminaler Run-State sowie Head-, Check-, Thread-, Merge- und Sync-Evidence. Kein Produkt-Build/Test oder Folgefeature wurde gestartet. English: The causal closeout archives the unchanged intake, advances only the series lifecycle, completes run 005, and deliberately starts no next run. |
| 2026-08-30 | Embeddable-VM-/NuGet-Intake auf Rang 4 vorgezogen | Auf ausdrücklichen Nutzerwunsch ist `Lastenheft_Embeddable-VM-und-NuGet.md` nun direkt nach dem abgeschlossenen Sandbox-Intake das einzige `Eligible`-Ziel. Quellcode-Dokumentation und die bisherigen Ränge 4 bis 9 rücken um je einen Platz nach hinten; VM-CLI bleibt eine bindende Voraussetzung der späteren IDE-Erweiterung, blockiert den vorgezogenen Intake aber nicht mehr. Der frühere Intake, sein Receipt, Manifest und Serien-Receipt sowie der bisherige Review-Artefaktsatz wurden byte-identisch archiviert; das alte Review ist wegen Zielhash-, Reihenfolge- und Graphänderung ausdrücklich `NeedsRemediation`. Umfang: `0` Produktionscode-Zeilen, `0` Testcode-Zeilen und `+1282 / -135` Dokumentations-, Governance-, Konfigurations-, Automations- und Evidence-Zeilen, netto `1147` Zeilen einschließlich Statistikphase; reine IDE-Versionsmetadaten haben keine Nettozeilenwirkung. Die `1147` Nettozeilen entsprechen bei 80 Zeilen/Arbeitstag `14.3` Tagen beziehungsweise `111.8` Stunden und bei der Thorsten-Solo-Basis von 125 Zeilen/Arbeitstag `9.2` Tagen beziehungsweise `71.6` Stunden, jeweils mit `7.8` Stunden pro Tag. Das sind bei 21.5 Arbeitstagen pro Monat etwa `0.7` beziehungsweise `0.4` Arbeitsmonate; für 2026 gelten 30 Urlaubstage pro Jahr. Bei einem sichtbaren Aktivtag am 2026-08-30 entspricht dies einem blended repository speedup von `14.3x` beziehungsweise `9.2x`, keiner Stoppuhrmessung. Validierung: Intake-Authoring-, Serienmanifest-, Serien-Receipt-, Schema-2.0-, Renderer- und Gesamt-Alignment-Prüfungen jeweils portabel in PowerShell und Bash, JSON-, Hash- und byteidentische Archivprüfung. Kein Intake, Produkt-Build, Testlauf, DocFX-Lauf oder Folgefeature wurde gestartet. English: The authorized order update makes Embeddable VM/NuGet the sole eligible target, preserves the later VM-CLI-to-IDE gate, invalidates the stale review, and deliberately executes no intake. |
| 2026-08-30 | NuGet-Veröffentlichungsregeln im Rang-4-Intake verbindlich ergänzt | Der Nutzer hat die zuvor gegen offizielle NuGet- und PowerShell-Hinweise geprüften Veröffentlichungsinformationen ausdrücklich zur Einarbeitung freigegeben. Das Intake bindet nun `dotnet pack`/`dotnet nuget push` gegen die HTTPS-V3-Quelle, OIDC Trusted Publishing als CI-Vorzugsweg, eine eng begrenzte und kurzlebige API-Schlüssel-Ausnahme, maskierte manuelle Eingabe mit sicherer Prozessbereinigung, unveränderliche Paket-ID-/Versionskombinationen sowie einen fail-closed Abgleich statt pauschalem Erfolg durch `--skip-duplicate`. Rang 4, 15 Ziele, fünf Wurzeln, elf Kanten, Lifecycle und `LocalImplementation` bleiben unverändert; es wurde weder ein Secret verarbeitet noch ein Paket veröffentlicht oder Intake gestartet. Der unmittelbare Intake-, Receipt-, Manifest-, Serien-Receipt- und Review-Vorgänger bleibt byte-identisch archiviert, der Review weiterhin ausdrücklich `NeedsRemediation`. Umfang: `0` Produktionscode-Zeilen, `0` Testcode-Zeilen und `+1288 / -86` Dokumentations-, Governance-, Konfigurations-, Automations- und Evidence-Zeilen, netto `1202` Zeilen einschließlich Statistikphase; reine IDE-Versionsmetadaten haben keine Nettozeilenwirkung. Die `1202` Nettozeilen entsprechen bei 80 Zeilen/Arbeitstag `15.0` Tagen beziehungsweise `117.2` Stunden und bei der Thorsten-Solo-Basis von 125 Zeilen/Arbeitstag `9.6` Tagen beziehungsweise `75.0` Stunden, jeweils mit `7.8` Stunden pro Tag. Das sind bei 21.5 Arbeitstagen pro Monat etwa `0.7` beziehungsweise `0.4` Arbeitsmonate; für 2026 gelten 30 Urlaubstage pro Jahr. Bei einem sichtbaren Aktivtag am 2026-08-30 entspricht dies einem blended repository speedup von `15.0x` beziehungsweise `9.6x`, keiner Stoppuhrmessung. Validierung: Intake-Authoring-, Manifest-, Receipt-, Renderer- und Alignment-Prüfungen in PowerShell, Bash und Node, acht Negativ-Fixtures, JSON-, Hash-, Archiv- und Secret-Prüfung. Kein Produkt-Build, Testlauf, DocFX-Lauf, Intake-Review oder Veröffentlichungsschritt wurde gestartet. English: The intake now binds OIDC-first NuGet publishing, a constrained fallback, immutable versions, and fail-closed duplicate handling without granting publication authority. |
| 2026-09-01 | Aktuelle 15-Ziele-Serie nach NuGet-Policy-Update neu reviewed | Der vollständige schema-1.1-Serienreview `a182589d-3149-4de7-a1d8-c24cefc28cbf` bindet alle 15 aktuellen Zielhashes und Git-Blobs, fünf Wurzeln sowie elf eindeutige azyklische Abhängigkeiten. Der auf Rang 4 vorgezogene Embeddable-VM-/NuGet-Intake erfüllt nach der ergänzten OIDC-, API-Schlüssel-, Versions- und Duplicate-Policy auch die Lernenden-, CEFR-B2-, A11Y-, NIST-SSDF-, CWE- und Supply-Chain-Grenzen. Ergebnis: `Ready`, null Findings, null akzeptierte Risiken, null offene Fragen und null Worker; `Eligible` und `LocalImplementation` erteilen weiterhin keine Remote-, Merge-, Bypass-, Secret-, Provider- oder NuGet-Publikationsrechte. Der invalidierte Vorgängerreview bleibt mit seinen normalisierten Artefakthashes und Finding `IR900` als Supersession-Evidenz erhalten. Umfang vor diesem Ledger-Eintrag: `0` Produktionscode-Zeilen, `0` Testcode-Zeilen und `+190 / -147` Review-, Governance- und Evidence-Zeilen, netto `43` Zeilen. Die `43` Nettozeilen entsprechen bei 80 Zeilen/Arbeitstag `0.5` Tagen beziehungsweise `4.2` Stunden und bei der Thorsten-Solo-Basis von 125 Zeilen/Arbeitstag `0.3` Tagen beziehungsweise `2.7` Stunden, jeweils mit `7.8` Stunden pro Tag; sichtbares Arbeitsfenster: eine Agentensitzung am 2026-09-01. Validierung: Schema-2.0-Konfiguration, Manifest, Serien-Receipt, 12 aktuelle Authoring-Receipts, drei archivierte Lifecycle-Ziele, Review-Resultat und Requirements-Alignment portabel in PowerShell und Bash sowie JSON-, Hash-, Supersession- und `git diff --check`-Prüfung. Kein Intake, Produkt-Build, Testlauf, DocFX-Lauf oder Remote-Schritt wurde gestartet. English: The current series review is ready, preserves the invalidated predecessor's audit meaning, and grants no execution or publication authority. |
| 2026-09-02 | Autonomer Lauf 006 für Embeddable VM und NuGet lokal umgesetzt | Branch `codex/006-embeddable-vm-nuget`, sichtbares Arbeitsfenster ein Git-Aktivtag am 2026-09-02. Ein gemeinsamer VM-Ausführungskern stellt Run/Step-Parität, Abbruch-, Budget-, Fehler- und Snapshot-Verträge bereit; Core und VM werden als exakt gekoppelte `0.4.0`-Pakete mit Symbolen, XML-Dokumentation, OIDC-Release-Pipeline, Lockfiles, SBOM/VEX/Provenance, TinyCalc-Handoff sowie DE-first/EN-second-B2- und WCAG-2.2-AA-Nachweisen vorbereitet. Umfang vor diesem Ledger-Eintrag: Produktionscode `+723 / -1175 = -452`, Tests `+468 / -0 = +468`, Dokumentation und Spec-Kit-Evidenz `+3621 / -1 = +3620`; generierte `api/*.yml`, Skripte und Konfiguration bleiben außerhalb der Handarbeitsbasis. Die Netto-Gesamtbasis von `3636` Zeilen entspricht bei 80 Zeilen/Arbeitstag `45.5` Tagen beziehungsweise `354.5` Stunden und bei der Thorsten-Solo-Basis von 125 Zeilen/Arbeitstag `29.1` Tagen beziehungsweise `226.9` Stunden, jeweils mit `7.8` Stunden pro Tag. Das sind bei 21.5 Arbeitstagen pro Monat etwa `2.1` beziehungsweise `1.4` Arbeitsmonate; für 2026 gelten 30 Urlaubstage. Gegen einen sichtbaren Aktivtag ergibt sich ein blended repository speedup von `45.5x` beziehungsweise `29.1x`, keine Stoppuhrmessung. Lokale Evidenz: warnungsfreier Release-Build, `307/307` Tests, `71.73%` Gesamtlinien-, `96.50%` Kernel-Linien- und `85.05%` Kernel-Branch-Abdeckung, vier Paketdateien, exakte VM-Core-Version, frischer Consumer, DocFX ohne Fehler, vier axe-Seiten ohne Verstöße, Lynx-Tokenpfad, PowerShell-Parser und keine bekannten anfälligen NuGet-Abhängigkeiten. Die Remote-, Review-, Merge- und Veröffentlichungsgates folgen erst am exakten PR-Head. English: Run 006 implements the shared VM engine, paired packages, release supply chain, learner documentation, and local evidence while leaving exact-head remote delivery gates for the PR stage. |
| 2026-09-02 | Öffentliche NuGet-Verifikation für Lauf 006 korrigiert | Nach dem erfolgreichen OIDC-Push von `TinyPl0.Core` und `TinyPl0.Vm` in Version `0.4.0` zeigte der öffentliche Prüfjob zwei echte Nachweisprobleme: `Invoke-WebRequest -OutFile` liefert unter PowerShell 7 ohne `-PassThru` keinen `StatusCode`, und NuGet.org ergänzt eine Repository-Signatur, wodurch der vollständige nupkg-Hash erwartungsgemäß vom hochgeladenen Ursprungsartefakt abweicht. Der Workflow prüft nun per HEAD vor dem Download, erfasst Ursprungs- und öffentliche SHA-256-Hashes, validiert die NuGet.org-Repository-Signatur und verlangt Bytegleichheit aller ZIP-Einträge außer `.signature.p7s`. Ein enger `workflow_dispatch`-Recovery-Pfad übernimmt nur SemVer und Ursprungs-Run-ID, lädt dessen unveränderliches Artefakt und überspringt Release Please, Build und Veröffentlichung. Der öffentliche Consumer kompiliert PL/0 und vergleicht Run/Step-Abschlussgrund, Instruktionszähler und Ausgabe. Die unabhängige Copilot-Review führte zusätzlich zu atomarem `.partial`-Download, Aufräumen und echtem Retry bei transienten Fehlern sowie zur Trennung zwischen unverändertem lokalen Artefakt-Versionsnamen und kleingeschriebener öffentlicher URL-Version. Umfang vor dieser Ledger-Fortschreibung: `0` Produktionscode-Zeilen, `0` Testcode-Zeilen und `+148 / -14 = +134` Workflow- und Vertragszeilen; Versions- und Worklog-Metadaten kommen ohne Produktverhalten hinzu. Die `134` Nettozeilen entsprechen bei 80 Zeilen/Arbeitstag `1.7` Tagen beziehungsweise `13.1` Stunden und bei 125 Zeilen/Arbeitstag `1.1` Tagen beziehungsweise `8.4` Stunden; bei einem sichtbaren Aktivtag ist dies ein blended repository speedup von `1.7x` beziehungsweise `1.1x`, keine Stoppuhrmessung. Validierung: beide öffentlichen Pakete abrufbar, unsignierter Inhalt bytegleich, beide Repository-Signaturen gültig, frischer NuGet.org-only-.NET-10-Consumer erfolgreich, YAML-Parsing und `git diff --check`; kein Produkt-Build oder Produkttestlauf und kein erneuter Paket-Push. English: The recovery fix verifies repository-signed public packages against the immutable source artifact and can rerun only public evidence, never publication. |
| 2026-09-03 | Autonomen Embeddable-VM-/NuGet-Lauf 006 kausal abgeschlossen | Nach Feature-PR 79, Release-PR 33 und Recovery-PR 80 bestätigte der veröffentlichungsfreie Run `33687547664` auf Merge-Commit `baeca77a` beide öffentlichen Pakete `0.4.0`: gültige NuGet.org-Repository-Signaturen, bytegleicher unsignierter Inhalt und ein sauberer NuGet.org-only-.NET-10-Consumer mit PL/0-Compile- sowie Run/Step-Parität. Release Please, Build und Publish blieben im Recovery-Run übersprungen; es gab keinen erneuten Push und kein Secret-Rollover. Der bindende Intake wurde bei unverändertem SHA-256 byte-identisch archiviert, Manifest und Receipt mit erhaltenen 15 Zielen, 5 Wurzeln und 11 Kanten fortgeschrieben, `Lastenheft_Quellcode_Doku.md` nur als nächster `Eligible`-Intake markiert und nicht gestartet. Umfang vor diesem Ledger-Eintrag: `0` Produktionscode-Zeilen, `0` Testcode-Zeilen und `+826 / -145 = +681` Dokumentations-, Governance-, Konfigurations- und Evidence-Zeilen einschließlich archivierter Vorgänger; Versions- und Statistikmetadaten kommen ohne Produktverhalten hinzu. Die `681` Nettozeilen entsprechen bei 80 Zeilen/Arbeitstag `8.5` Tagen beziehungsweise `66.4` Stunden und bei der Thorsten-Solo-Basis von 125 Zeilen/Arbeitstag `5.4` Tagen beziehungsweise `42.5` Stunden, jeweils mit `7.8` Stunden pro Tag. Das sind bei 21.5 Arbeitstagen pro Monat etwa `0.4` beziehungsweise `0.3` Arbeitsmonate; für 2026 gelten 30 Urlaubstage. Gegen einen sichtbaren Aktivtag ergibt sich ein blended repository speedup von `8.5x` beziehungsweise `5.4x`, keine Stoppuhrmessung. Validierung: PreMerge/PostMerge-Schema 2.0, Run-State 50/50, öffentlicher Verify-only-Run, byte-identische Intake-/Manifest-/Receipt-Archive, PowerShell-/Bash-Serienvalidatoren, Renderer, Alignment und Secret-Prüfung; kein Produkt-Build/Test und kein Folgefeature. English: The causal closeout records successful public verification without republishing, preserves series lineage, completes run 006, and starts no follow-up feature. |
| 2026-09-03 | NuGet-Beschreibungsseiten für Core und VM ausführlich erneuert | Branches `codex/nuget-package-descriptions` und `codex/nuget-release-pr-gates`, sichtbares Arbeitsfenster eine Agentensitzung am 2026-09-03. Die gepackten NuGet-READMEs erklären Lernenden, Lehrenden und Host-Entwicklern den historischen PL/0-Bezug, Umfang, Installation, Dialekte, Compilerdiagnosen, vollständige und schrittweise VM-Ausführung, `IPl0Io`, Laufzeitgrenzen, Abbruch und Erfolgskriterien. Das VM-Schnellstartbeispiel verwendet denselben mehrzeiligen PL/0-Quelltext wie die Core-README und verbindet dadurch Kompilierung und Ausführung didaktisch. Beide Sprachhälften sind inhaltlich gleichwertig, stehen in der Reihenfolge Deutsch vor Englisch und verwenden eine text-first Überschriften- und Listenstruktur für WCAG 2.2 AA. Die Galerie-Kurzbeschreibungen beginnen ebenfalls auf Deutsch; Tags für `compiler-construction`, `p-code`, `vm` und `teaching` verbessern die fachliche Auffindbarkeit. Der Paketvertrag akzeptiert jede stabile dreiteilige Release-Version und prüft weiterhin die exakte VM-Core-Kopplung; die Statistik schließt nur die drei von Release Please generierten Dateien aus, damit ein Versions-PR keine inhaltliche Statistikdrift erzeugt. Umfang vor diesem Ledger-Eintrag: `0` Produktionscode-Zeilen, Tests `+72 / -0 = +72`, Dokumentation `+593 / -22 = +571` und Konfiguration `+3 / -0 = +3`; ersetzte Projektmetadatenzeilen haben keinen Nettoeffekt. Die Netto-Gesamtbasis von `646` Zeilen entspricht bei 80 Zeilen/Arbeitstag `8.1` Tagen beziehungsweise `63.0` Stunden und bei der Thorsten-Solo-Basis von 125 Zeilen/Arbeitstag `5.2` Tagen beziehungsweise `40.3` Stunden, jeweils mit `7.8` Stunden pro Tag. Das sind bei 21.5 Arbeitstagen pro Monat etwa `0.4` beziehungsweise `0.2` Arbeitsmonate; gegen einen sichtbaren Aktivtag ergibt sich ein blended repository speedup von `8.1x` beziehungsweise `5.2x`, keine Stoppuhrmessung. Validierung: `6/6` gezielte Paketvertragstests und `310/310` Gesamttests, warnungsfreie Builds, vier Release-Paketdateien, jeweils genau eine bytegleiche `README.md`, deutsch beginnende Description, vollständige Tags, exakte VM-Core-Abhängigkeit, ausdrücklich vorhandene Überschriften und geprüfte Sprachreihenfolge, geprüfte HTTP-200-Dokumentationsziele, releasefähiger Paketversionstest, Statistikstatus `CURRENT` sowie `git diff --check`. Vor dem vorgesehenen Release wurde kein Paket manuell veröffentlicht und keine öffentliche NuGet-Seite verändert. English: The package landing pages now provide equivalent German-first and English guidance, a shared source example across Core and VM, verified APIs, safer host integration advice, improved discovery metadata, and release-ready package and statistics contracts without manual publication. |
| 2026-09-06 | Assurance-Profil v0.1.2 integriert / Assurance profile v0.1.2 integrated | Arbeitsfenster: eine sichtbare Agentensitzung am 2026-09-06; Branch `codex/assurance-preset-integration`. Nur freigegebene Repository-Integration, keine Produktcode- oder Produkttest-Aenderung. Wiederverwendetes Paket und Dokumentations-/Konfigurationsdelta vor Statistik-Selbstnachweis: +4255 / -18 Zeilen; importiertes Paket ist keine neu entwickelte Produktlogik. Zwoelf bestehende Presets, alte Profile, projektgefuehrte Baseline und menschliche Entscheidungen bleiben unveraendert. Paketbindung, exakte 13er-Matrix, Byte-Erhalt, isolierte Vertrags-/Oberflaechentests und lesender Status sind im Integrationsnachweis dokumentiert; Lieferung folgt per fokussiertem PR mit CI und MergeAndSync. Keine Home-Verteilung oder fachlichen Reviews. Referenzen bleiben im unveraenderten Statistikprofil konfiguriert. / One visible session integrates only the approved repository profile. Imported package content is reuse, not new product logic. Product code/tests and the original twelve presets remain unchanged; see the integration record for tests and boundaries. |
| 2026-09-06 | Assurance v0.1.3 – genehmigte Korrekturadoption / approved patch adoption | Eine sichtbare Agentensitzung; Branch `codex/assurance-v013-adoption`. Oeffentliches unveraendertes Paket ersetzt ausschliesslich Assurance, zwoelf weitere Presets und bestehende Profile bleiben erhalten. Gestagter Paket-/Konfigurations-/Dokumentationsdelta: +533 / -34 Zeilen vor Statistik-Selbstnachweis; importierte Zeilen sind wiederverwendetes Paket, keine neu entwickelte Produktlogik. Keine Runtime-/API-Aenderung und keine neue fachliche Freigabe. Technische Bindungen und vorgeschriebene Build-Metadaten werden nur soweit erforderlich mitgefuehrt. Nachweise: `docs/maintenance/assurance-v013-adoption.md`. Lieferung ueber CI, Review und MergeAndSync; kein Home-Sync. / One visible session adopts the immutable public patch, preserving twelve presets and profiles. Reused package volume is not new product logic. No runtime/API or human-approval change; only required technical bindings and build metadata follow. See adoption evidence; CI/review gate MergeAndSync. |
| 2026-09-07 | Assurance-Integration und Evidence-Navigation / Assurance integration and evidence navigation | Branch `codex/assurance-evidence-matrix`; sichtbare Sitzung 2026-09-07. Ausschliesslich Dokumentations- und vorgeschriebene Metadatenaenderungen: +252 / -3 Textzeilen vor Statistik-Selbstnachweis. Keine Paket- oder Profilaenderung und keine neue Produktlogik; die Matrix referenziert unveraenderte vorhandene Nachweise. Zwoelf Presets unveraendert, keine fachliche Freigabe, kein Home-Sync. Referenzen: 80 Zeilen/Arbeitstag konservativ, repo-spezifische Thorsten-Solo-Basis laut Profilkonfiguration; Speedup ist Lieferdichte. / One visible session; documentation/evidence-index and mandatory metadata volume only. No changes to packages, profiles, product logic, or human approvals. Twelve presets preserved; CI/review and MergeAndSync; no Home sync. Manual effort follows the repository statistics configuration. |
| 2026-09-07 | Assurance-Evidence-Vertrag / Assurance evidence contract | Branch `codex/assurance-evidence-migration`, sichtbare Sitzung 2026-09-07. 157 historische Kontrollen quellengebunden abgebildet, vier Gates Blocked, vier menschliche Entscheidungen Open; 2795 neue Evidence-/Dokumentationszeilen vor Ledger und Delivery-Metadaten, 0 neue Produkt-/Testlogikzeilen. Quellen- und Shell-Paritätsprüfung: docs/security/secure-development/2026-08-30-tinypl0-hardening/assurance-validation.json. Presets und Altbewertungen unverändert. / Source-bound migration and read-only parity verification; no approval inferred, no Home sync. Manual reference: 80 lines/workday and the repository-specific configuration; speedup is delivery density, not stopwatch time. |

| 2026-09-08 | Assurance-Baseline und Gate-Revalidierung / Assurance baseline and gate revalidation | Branch `codex/assurance-evidence-ready`; sichtbare Sitzung 2026-09-08. Die verwaltete Baseline ist auf 3.2.0 synchronisiert, der fruehere blockierte Gate-Satz auditierbar archiviert und der aktive Evidence-Vertrag fuer Baseline, Delta, Closure und Image Impact in Bash und PowerShell mit Gesamtstatus `Ready` geprueft. Die 157 fachlichen Bewertungen bleiben unveraendert; technische Validierung ist `Fulfilled`, Pilotfreigabe, Projektabnahme und allgemeine Freigabe bleiben `Open`. Umfang vor Statistik- und Versionsmetadaten: `+2871 / -2260` Dokumentations-, Governance- und Evidence-Zeilen, `0` Produkt- und `0` Testcode-Zeilen. Dreizehn Presets bleiben unveraendert; keine Produkt-, API-, Paket-, Image- oder Home-Sync-Aenderung. / Synchronize baseline 3.2.0, archive the superseded blocked gate set, and validate all active gates plus overall status as `Ready` in Bash and PowerShell. Preserve 157 domain assessments and all human approval boundaries. No product, package, image, or Home-sync change; manual references remain defined by the repository statistics configuration. |
| 2026-09-08 | Assurance-v0.1.3-Projektfeldtest abgeschlossen / Assurance v0.1.3 project field test closed | Branch `codex/assurance-v013-field-test-closeout`; eine sichtbare Sitzung. Das unveränderte Preset erhält für TinyPl0 die begrenzte Empfehlung `ReleaseAccepted`. C5 sowie CRA und formale Produktkonformität sind für den aktuellen nichtkommerziellen Ausbildungs-/Beispielscope `N/A`; technische Wiedervorlage ist 2027-09-08, regulatorische Scopeprüfung 2026-12-31. Alle vier Gates sind in Bash und PowerShell `Ready`, 7/7 Roh-Hashes blieben unverändert, die 157-ID-Matrix enthält 11 erfüllte, 94 teilweise erfüllte und 52 N/A-Kontrollen. Paket-, Oberflächen-, Negativ-, Zeilenendungs- und Kompositionstests sind grün. Umfang des Evidence-Commits: `+698 / -476` Textzeilen; davon `0` Produktlogik- und `0` Testcode-Zeilen, ausschließlich die vorgeschriebenen IDE-Versionsmetadaten folgen dem Commit. Menschliche Freigaben bleiben `Open`; keine Produkt-, API-, Runtime-, Paket-, Image- oder Home-Sync-Änderung. / The unchanged preset earns the bounded TinyPl0 recommendation `ReleaseAccepted`; all human approvals remain Open. C5/CRA/conformity are N/A in the current non-commercial scope, while cross-shell gates, raw-byte preservation, package regression, generated surfaces, line endings, and composition pass. No product behavior, API, runtime, package, image, or Home-sync change. |

| 2026-09-13 | Intake-Lifecycle-Preset-Rollout / Intake lifecycle preset rollout | Vorhandene Authoring-/Review-/Sequencing-Presets auf 0.3.2/0.2.2/0.2.4 aktualisiert; optionale Profile und Dokumentation nachgefuehrt. Pruefnachweise in docs/maintenance/intake-lifecycle-fleet-rollout.json. / Update existing presets and profile references; preserve other presets and project extensions. |
| 2026-09-13 | Mermaid und Abschlussberichte | Neue textbasierte Diagrammregel, Berichtsvorlage, Agent-Paritaet und versionierte Governance; kein Produktcode. / Text-first diagram and completion-report governance; no product code. |
| 2026-09-19 | Statistik-Preset-Rollout / Statistics preset rollout | Branch `codex/project-statistics-rollout-v010`; Installation von v0.1.0 bei Prioritaet 90, 13 bestehende Presets erhalten. Separater UTC-Kontext ohne Referenzmodelle, native Pruefautomation, fuenf Agentenflaechen und Navigation. Keine Produktlogik, nur vorgeschriebene IDE-Versionsmetadaten. Installation: +2611/-3 Zeilen einschliesslich uebernommenem Paket, nicht eigene Produktentwicklung; Pruef-/Dokumentationsumfang im PR-Diff. Sichtbares Arbeitsfenster: 2026-09-19, keine gemessene Personenzeit. Bestehende Referenzen 80/125 bleiben Modellannahmen. Quellen, Messung und gesonderte Abnahme: docs/maintenance/project-statistics-rollout-v010.md; Tracking home-baseline#302. / Add the verified preset, isolated measurements and native proof without replacing Profile 2. Imported package volume is not newly developed product logic. Human acceptance and delivery remain separate. |
| 2026-10-29 | VM-Rücksprungrahmen gegen manipuliertes P-Code gehärtet / VM return frame hardened against tampered P-Code | Branch `codex/vm-return-frame-validation`; der gemeinsame Batch-/Step-Kernel prüft Rahmenzellen und dynamische Links vor Registermutation und liefert Diagnose 99 statt einer CLR-Indexausnahme. Root-Halt, gültige Divisionen, verschachtelte Prozeduren und die bestehende kontrollierte Rücksprungadress-Semantik bleiben kompatibel. Umfang vor diesem Ledger-Eintrag: Produktionscode und Ressourcen `+44 / -1`, Tests `+175 / -0`, Dokumentation und Evidence `+108 / -7`, insgesamt `319` Nettozeilen; IDE-Versionsmetadaten ohne Nettoeffekt. Die Nettozeilen entsprechen bei 80 Zeilen/Arbeitstag `4.0` Tagen beziehungsweise `31.1` Stunden und bei 125 Zeilen/Arbeitstag `2.6` Tagen beziehungsweise `19.9` Stunden, jeweils bei `7.8` Stunden pro Tag. Sichtbares Arbeitsfenster: eine Agentensitzung am 2026-10-29; keine Stoppuhrmessung. Lokale Evidence: reproduzierter Rotnachweis, anschließend 338/338 Tests, 72.05 % Gesamtlinien- und 96.87 % Kernel-Linienabdeckung, echter CLI-Exit 99, DocFX mit 0 Fehlern, vier axe- und vier Lynx-Seiten, Dokumentationsauswirkungsvalidator und unabhängiger Security-Review. / The shared kernel now rejects invalid non-root return frames before register mutation while preserving the compatible root halt and valid programs. Local evidence covers red/green regression, full tests and coverage, CLI, documentation, accessibility, and independent review. |
| 2026-10-29 | Parser-Verschachtelung gegen Host-Stacküberlauf begrenzt / Parser nesting bounded against host-stack exhaustion | Branch `codex/parser-nesting-limit`; strukturierte Anweisungen und Klammerausdrücke teilen ein festes aktives Budget von 10, während Prozedurblöcke den historischen Standard 3 und eine harte Obergrenze 10 behalten. Tiefe 11 stoppt fail-closed mit E36 beziehungsweise E32. Umfang vor diesem Ledger-Eintrag: Produktcode und Ressourcen, Tests, Dokumentation, A11Y-Vertrag und Evidence insgesamt `526` Nettozeilen; IDE-Versionsmetadaten ohne Nettoeffekt. Die Nettozeilen entsprechen bei 80 Zeilen/Arbeitstag `6.6` Tagen beziehungsweise `51.3` Stunden und bei 125 Zeilen/Arbeitstag `4.2` Tagen beziehungsweise `32.8` Stunden, jeweils bei `7.8` Stunden pro Tag. Sichtbares Arbeitsfenster: eine Agentensitzung am 2026-10-29; keine Stoppuhrmessung. Lokale Evidence: reproduzierter Rotnachweis, 358/358 Tests, 89,33 Prozent Parser-Zeilenabdeckung, echter CLI-Missbrauchstest mit 10.000 Klammern, DocFX mit 0 Fehlern, sechs axe-/Lynx-Seiten, Secret-Scan, Dokumentationsauswirkungsvalidator und unabhängiger Security-Review. / The parser now rejects recursive syntax and block depth 11 in a controlled way while preserving depth 10, historical defaults, valid programs, direct parser use, and the public constructor contract. Evidence covers red/green regression, full tests and coverage, CLI abuse, documentation, accessibility, and independent review. |
| 2026-11-06 | 23 Deep-Scan-Befunde behoben / 23 deep-scan findings remediated | Branch `codex/security-scan-remediation-23`; sichtbares Arbeitsfenster eine Agentensitzung am 2026-11-06. Die Remediation begrenzt Compiler-, Parser-, P-Code-, VM- und IDE-Ressourcen, schützt Datei- und Git-Grenzen, bindet Registry-Inhalte, vermeidet Workflow-Injektion und ersetzt ausführbare Cleanup-Auswertung durch verifizierte Löschung. Ein unabhängiger Patch-Review ergänzte sieben Grenzfallkorrekturen. Umfang des fachlichen Commits: Produktcode und Projektmetadaten `+369 / -56`, Tests `+685 / -19`, Dokumentation `+25 / -0` sowie Automation und Governance `+333 / -123`; generierte API-YAML `+3016 / -1046` bleibt aus der Handarbeitsbasis ausgeschlossen. Die manuell zugeordnete Nettobasis von `1214` Zeilen entspricht bei 80 Zeilen/Arbeitstag `15.2` Tagen, `118.4` Stunden oder `0.71` Monaten und bei 125 Zeilen/Arbeitstag `9.7` Tagen, `75.8` Stunden oder `0.45` Monaten; Monatsannahme `21.5` Arbeitstage, Stundenbasis `7.8` Stunden, für 2026 gelten 30 Urlaubstage. Gegen einen sichtbaren Aktivtag ergibt sich ein blended repository speedup von `15.2x` beziehungsweise `9.7x`, keine Stoppuhrmessung. Validierung: 374/374 .NET-Tests, 98 Python-Tests mit 11 Plattform-Skips, beide PowerShell-Governance-Suiten, Bash-/PowerShell-Syntax, DocFX mit 0 Fehlern und 51 vorbestehenden Linkwarnungen, sechs axe-Seiten, fünf Lynx-Dumps, Secret-Scan sowie NuGet-Audit ohne bekannte verwundbare Pakete. Der erste PR-Lauf deckte zusätzlich die fehlende `rg`-Installation des Ubuntu-Maintenance-Runners auf; der nicht scannende Patch-Pfad prüft diese Scan-Voraussetzung nun erst danach, ohne Sicherheitsgrenzen zu lockern. / The remediation closes the 23 scan findings plus seven review boundary cases. Exact product, test, documentation, automation, generated-API, manual-reference, and validation evidence is recorded above; the Ubuntu follow-up keeps the patch boundary independent of an unused scan prerequisite, and delivery density is not a stopwatch measurement. |
| 2026-11-07 | PR-#124-Reviewkorrekturen / PR #124 review repairs | Branch `codex/security-scan-remediation-23`; sieben umsetzbare Reviewhinweise wurden mit physischen PowerShell-Pfadgrenzen, fail-closed Bash-Wurzelauflösung, explizitem `origin`-Fetch, wiederhergestelltem Neun-Parameter-ABI fuer `CompilerOptions`, portablem PowerShell-Test-Skip, direktem Testprojekt-Pin auf `Microsoft.Build.Tasks.Git` 10.0.303 und binaerer Highlight-Suche korrigiert. Umfang vor Statistik-Neugenerierung: Produktcode und Metadaten `+48 / -13`, Tests und Testkonfiguration `+223 / -6`, Automation `+48 / -6`, Dokumentation `+22 / -0`; regenerierte API-YAML `+38 / -47` bleibt aus der Handarbeitsbasis ausgeschlossen. Die manuell zugeordnete Nettobasis von `316` Zeilen entspricht bei 80 Zeilen/Arbeitstag `4.0` Tagen beziehungsweise `31.2` Stunden und bei der Thorsten-Solo-Basis von 125 Zeilen/Arbeitstag `2.5` Tagen beziehungsweise `19.7` Stunden, jeweils mit 7.8 Stunden pro Tag. Monatsannahme: 21.5 Arbeitstage, fuer 2026 gelten 30 Urlaubstage; gegen einen sichtbaren Aktivtag ist dies ein blended repository speedup von `4.0x` beziehungsweise `2.5x`, keine Stoppuhrmessung. Validierung: 376/376 .NET-Tests, 104 Python-Tests mit 12 Plattform-Skips, gezielte Pfad-/Fetch-/ABI-/Editor-Regressionen, NuGet-Audit ohne bekannte verwundbare Pakete, DocFX mit 0 Fehlern und 51 vorbestehenden Linkwarnungen sowie sechs Playwright/axe-Seiten und fuenf Lynx-Dumps. / All seven actionable PR comments are covered by focused regressions, the full test suites, dependency audit, regenerated API documentation, and accessibility evidence; generated API files remain outside the manual-effort basis. |

## Statistikprofil-1-Archiv / Statistics Profile 1 Archive
- Stand 2026-05-05: `88` Produktionsdateien mit `6950` Zeilen, `22` Testdateien mit `3536` Zeilen und `562` Dokumentationsdateien mit `36625` Zeilen.
- Die beobachtbare Gesamtbasis fuer die manuelle Referenz liegt bei `47111` Zeilen. Das entspricht konservativ `588.9` Arbeitstagen fuer einen erfahrenen Entwickler oder `376.9` Arbeitstagen fuer die Thorsten-Solo-Referenz; sichtbar dokumentiert sind `43` Git-Aktivtage.
- Repo-weite Beschleunigungsfaktoren aus dem aktuellen Ledger: `13.7x` gegen die konservative 80-Zeilen-Referenz und `8.8x` gegen die Thorsten-Solo-Referenz.
- Phasenkuerzel in den Diagrammen: `0` = Compiler-Basis, `1` = Doku/API, `2` = IDE, `3` = Governance/L10N, `4` = Pages/CI/DocFX, `5` = Branch `002-vm-inc-compat`, `6` = Constitution-/Preset-Sync.

Diese Schlusssektion fasst den aktuellen Repository-Stand bewusst textfreundlich zusammen. Die ASCII-Diagramme bleiben grob und ohne Farbcode, damit sie auf Braille-Zeile, mit Screenreadern und in Textbrowsern gut lesbar bleiben.

This closing section summarizes the current repository state in a deliberately text-first form. The ASCII charts stay approximate and color-free so they remain readable on Braille displays, with screen readers, and in text browsers.

```text
Aktueller Artefaktmix im Repository (Zeilen)
Produktion | #####                    |  6950
Tests      | ###                      |  3536
Doku       | ######################## | 36625
```

Dieser Block zeigt, wie stark TinyPl0 inzwischen von Dokumentation, Lehrmaterial und Governance-Artefakten gepraegt ist. Das ist fuer ein Lern- und Referenzprojekt erwartbar: Code, Tests und Dokumentation wachsen hier bewusst zusammen.

This block shows how strongly TinyPl0 is now shaped by documentation, teaching material, and governance artifacts. That is expected for a learning and reference project: code, tests, and documentation intentionally grow together here.

```text
Dokumentiertes Volumen je Phase/Branch (Zeilen)
0 Comp  | ##########               |  5308
1 Doku  | ######################## | 12476
2 IDE   | ##########               |  5125
3 Gov   | #################        |  8679
4 CI    | #                        |    14
5 002   | ###                      |  1557
6 Sync  | #                        |   162
```

Dieses Diagramm zeigt die grossen Lieferpakete ueber die bisher dokumentierten Phasen. Man sieht sofort, dass die Doku/API-Welle und die spaetere Governance-/L10N-Phase fuer TinyPl0 besonders viel sichtbaren Umfang gebracht haben.

This chart shows the major delivery packages across the phases documented so far. It immediately reveals that the documentation/API wave and the later governance/L10N phase contributed especially large visible scope for TinyPl0.

```text
Dokumentierte Beschleunigungsfaktoren
Repo80  | ###########              | 13.7x
Repo125 | #######                  |  8.8x
0 Comp  | ###############          | 22.1x
1 Doku  | ###############          | 22.3x
2 IDE   | ##############           | 21.4x
3 Gov   | ######################## | 36.2x
4 CI    | #                        |  0.1x
5 002   | #############            | 19.5x
6 Sync  | #                        |  2.0x
```

Hier werden keine Stoppuhrzeiten gemessen. Verglichen wird die dokumentierte Lieferdichte gegen zwei manuelle Referenzen. Hohe Werte bedeuten also: viel sichtbarer Output in wenigen belegten Aktivtagen.

This chart does not measure stopwatch time. It compares documented delivery density against two manual references. High values therefore mean a lot of visible output within only a few evidenced active days.

```text
Vergleich dokumentierter Gesamtaufwand / sichtbares KI-Lieferfenster
Erfahren    | ######################## | 588.9 d
Thorsten    | ###############          | 376.9 d
KI sichtbar | ##                       |  43.0 d
```

Dieser Vergleich macht die grobe Groessenordnung sichtbar: Zwischen klassischer Handarbeit und dem im Repository sichtbaren Lieferfenster liegt eine deutliche Verdichtung. Genau diese Verdichtung beschreibt das Ledger als blended repository speedup.

This comparison makes the scale visible at a glance: there is clear compression between classical manual effort and the delivery window visible in the repository. That documented compression is what the ledger labels as blended repository speedup.

Wenn man einen Verlauf ueber die X-Achse sehen will, helfen X/Y-Diagramme
zusaetzlich. Hier steht die X-Achse fuer die dokumentierten Phasen oder
Branches. Die X-Positionen nutzen feste Slots: jede Phase behaelt ihren Platz,
auch wenn einzelne Datenpunkte fehlen. Wenn weitere Spec-Kit-Laeufe die Achse
zu breit machen, wird sie in Bloecke wie `0..15`, `16..31` und `32..47`
geteilt; jeder Block bekommt eine eigene Achsenlinie und eigene X-Labels. Die
Y-Achse zeigt je nach Diagramm Zeilen oder Beschleunigungsfaktoren. Die
Sternpunkte bleiben grob gebinnt: Sie sollen Trends sichtbar machen, nicht
mathematische Genauigkeit auf Plotter-Niveau liefern.

If readers want to see progression across the X-axis, X/Y charts help as a
second view. Here the X-axis stands for the documented phases or branches. The
X positions use fixed slots: each phase keeps its place, even when individual
data points are missing. When future Spec-Kit runs make the axis too wide, split
it into blocks such as `0..15`, `16..31`, and `32..47`; each block gets its own
axis line and X labels. Depending on the chart, the Y-axis shows lines or
acceleration factors. The star markers stay roughly binned: they reveal trends,
not plotter-level mathematical precision.

```text
X/Y-Diagramm: dokumentiertes Phasenvolumen (X = Phase/Branch, Y = Zeilen)
12500 |     *                      |
10000 |                            |
 7500 |             *              |
 5000 | *       *                  |
 2500 |                     *      |
    0 |                 *       *  |
      +----------------------------+
       0   1   2   3   4   5   6
```

Als zweite Ansicht zeigt diese X/Y-Kurve denselben Verlauf ueber die Phasenachse. So werden Spruenge zwischen benachbarten Paketen leichter lesbar als in einer reinen Liste.

As a second view, this X/Y curve shows the same progression across the phase axis. That makes jumps between neighboring packages easier to read than in a plain list.

```text
X/Y-Diagramm: dokumentierte Beschleunigungsfaktoren (X = Phase/Branch, Y = Faktor)
 40 |             *              |
 30 |                            |
 20 | *   *   *           *      |
 10 |                            |
  0 |                 *       *  |
    +----------------------------+
     0   1   2   3   4   5   6
```

Diese zweite X/Y-Ansicht zeigt die dokumentierten Beschleunigungsfaktoren je Phase. Fehlende oder sehr kleine Punkte sind nicht automatisch schlecht; sie bedeuten hier nur, dass ein Paket klein war oder dass die sichtbare Aktivtag-Basis kaum Verdichtung zeigt.

This second X/Y view shows the documented acceleration factors per phase. Missing or very small points are not automatically bad; here they only mean that a package was small or that the visible active-day base shows little compression.

### 2026-10-29 - Storage-Check-only-Make-Härtung / Storage check-only Make hardening

DE: Der gemeinsame cc65-Storage-Adapter startet in Check-only, Dry-run sowie
Dirty-/Busy-Updates kein projektgesteuertes Make mehr. Sechzehn gezielte
Vertragstests bestanden. Documentation Impact: UpdateRequired; die Manpage
beschreibt die sichere Modusgrenze. Statistik ist Git-basierte Transparenz,
keine gemessene KI-Produktivität.

EN: The shared cc65 storage adapter no longer starts project-controlled Make
in check-only, dry-run, or dirty/busy updates. Sixteen focused contract tests
passed. Documentation Impact: UpdateRequired; the man page documents the safe
mode boundary. Statistics provide Git-based transparency, not measured AI
productivity.

### 2026-10-29 - VM-Ganzzahldivisions-Härtung / VM integer division hardening

DE: Die gemeinsame VM-Ausführung fängt den nicht darstellbaren Quotienten
`Int32.MinValue / -1` jetzt vor jeder Stack-Mutation als kontrollierten
`ArithmeticFault` mit Diagnose 212 ab. Direkter, kompilierter, ASM-/COD-,
Batch-/Step- sowie DE-/EN-/Fallback-Nachweis bestanden; ebenso 324 Release-
Tests, 97,04 Prozent Zeilenabdeckung der VM-Session, DocFX, vier axe-/Lynx-
Seiten, Secret-Scan und unabhängiges Sicherheitsreview. Documentation Impact:
UpdateRequired. Die 262 Nettozeilen sind Git-basierte Transparenz, keine
gemessene KI-Produktivität.

EN: The shared VM execution now intercepts the unrepresentable
`Int32.MinValue / -1` quotient before any stack mutation and returns controlled
`ArithmeticFault` diagnostic 212. Direct, compiled, ASM/COD, batch/step, and
German/English/fallback evidence passed, together with 324 Release tests,
97.04 percent line coverage for the VM session, DocFX, four axe/Lynx pages, the
secret scan, and an independent security review. Documentation Impact:
UpdateRequired. The 262 net lines provide Git-based transparency, not measured
AI productivity.

### 2026-10-29 - Parser-Verschachtelungsbudget / Parser nesting budget

DE: Der öffentliche Parser begrenzt gleichzeitig aktive `begin`-, `if`-,
`while`- und Klammerrekursion auf Tiefe 10. Prozedurblöcke behalten
`MaxLevel = 3` und können auch durch extreme Hostoptionen nicht über Tiefe 10
hinaus rekursieren. Tiefe 11 liefert genau einmal E36 beziehungsweise E32.
358 Tests, ein CLI-Missbrauchstest mit 10.000 Klammern, Parser-Coverage,
DocFX, sechs axe-/Lynx-Seiten, Secret-Scan, Dokumentationsvalidator und
unabhängiges Sicherheitsreview bestanden. Documentation Impact:
UpdateRequired. Die 526 Nettozeilen sind Git-basierte Transparenz, keine
gemessene KI-Produktivität.

EN: The public parser limits simultaneously active `begin`, `if`, `while`, and
parenthesis recursion to depth 10. Procedure blocks retain `MaxLevel = 3`, and
even extreme host options cannot recurse beyond depth 10. Depth 11 returns E36
or E32 exactly once. Evidence includes 358 tests, a real CLI abuse case with
10,000 parentheses, parser coverage, DocFX, six axe/Lynx pages, the secret
scan, documentation validation, and independent security review.
Documentation Impact: UpdateRequired. The 526 net lines provide Git-based
transparency, not measured AI productivity.

### 2026-11-03 - Dependabot-Wartung / Dependabot maintenance

DE: Branch `codex/dependabot-maintenance-20261103`, Arbeitsfenster 2026-11-03.
Repository-spezifische Versions-/Sicherheitsgruppen und zweisprachige
Wartungshinweise ergaenzt. Kein Produktions- oder Testcode geaendert;
Konfigurations-/Dokumentationsumfang ist im PR-Diff belegt. Profil 2 wird
aus der committed Inhaltsrevision gerendert; bestehende Referenzen bleiben.
YAML/Schema, Manifestabdeckung, Policy, Dokumentation, Liefermenge und
Secret-Scan bestanden. Hosted-Checks werden am PR verfolgt. Keine Pakete
aktualisiert; Git-basierte Statistik misst keine KI-Zeitersparnis.

EN: Branch `codex/dependabot-maintenance-20261103`, work window 2026-11-03.
Adds repository-specific version/security groups and bilingual maintenance
guidance. No production or test code changed; the PR diff records the exact
configuration/documentation scope. Profile 2 is rendered from the committed
content revision with existing references. YAML/schema, manifest coverage,
policy, documentation, delivery scope and secret scan passed. Hosted checks
are tracked on the PR. No packages updated; Git statistics do not measure
AI time savings.

### 2026-11-03 - Claude-GitHub-Integration entfernt / Claude GitHub integration retired

DE: Zwei Claude-PR-/Issue-Workflows auf Ownerwunsch entfernt; GitHub-App widerrufen.
Technische Checks und manuelle Review-Grenzen bleiben verbindlich. Source-only.

EN: Removes two Claude PR/issue workflows at the owner's request and revokes the app.
Technical checks and manual review boundaries remain binding. Source-only.

### 2026-11-09 - Dependabot PR #128 / Dependabot maintenance

DE: Branch codex/dependabot-repair-20261109-tinypl0--128; sichtbares Wartungsfenster 09.11.2026, keine
Stoppuhrmessung. chore(deps): bump actions/setup-dotnet from 6.0.0 to 6.1.0 in the github-actions-minor-patch group. Dokumentationsentscheidung: UpdateRequired
fuer die technische Aenderung; GeneratedUpdate fuer beide vorhandenen
Statistikprofile. Bestehende Referenzwerte bleiben erhalten. Die beobachtete
Liefermenge ist keine Messung von Lernleistung oder KI-Zeitersparnis.
Aktuelle Head-/Plattform-Pruefungen sind vor dem Merge erforderlich.
Owner: Repository-Maintainer; Source-only, kein Home-Sync.

EN: Branch codex/dependabot-repair-20261109-tinypl0--128; observable maintenance window 9 November 2026,
not stopwatch time. chore(deps): bump actions/setup-dotnet from 6.0.0 to 6.1.0 in the github-actions-minor-patch group. Documentation impact: UpdateRequired for
the technical change; GeneratedUpdate for the existing statistics profiles.
Existing references remain unchanged. Delivery volume is not a measurement
of learning outcomes or AI time savings. Current head/platform checks are
required before merge. Owner: repository maintainer; source-only, no Home sync.
### 2026-11-09 - Dependabot PR #125 / Dependabot maintenance

DE: Branch codex/dependabot-repair-20261109-tinypl0--125; sichtbares Wartungsfenster 09.11.2026, keine
Stoppuhrmessung. chore(deps-dev): bump @playwright/test from 1.64.1 to 1.65.0 in /tests/a11y in the npm-minor-patch group. Dokumentationsentscheidung: NoUpdateRequired
fuer die technische Aenderung; GeneratedUpdate fuer beide vorhandenen
Statistikprofile. Bestehende Referenzwerte bleiben erhalten. Die beobachtete
Liefermenge ist keine Messung von Lernleistung oder KI-Zeitersparnis.
Aktuelle Head-/Plattform-Pruefungen sind vor dem Merge erforderlich.
Owner: Repository-Maintainer; Source-only, kein Home-Sync.

EN: Branch codex/dependabot-repair-20261109-tinypl0--125; observable maintenance window 9 November 2026,
not stopwatch time. chore(deps-dev): bump @playwright/test from 1.64.1 to 1.65.0 in /tests/a11y in the npm-minor-patch group. Documentation impact: NoUpdateRequired for
the technical change; GeneratedUpdate for the existing statistics profiles.
Existing references remain unchanged. Delivery volume is not a measurement
of learning outcomes or AI time savings. Current head/platform checks are
required before merge. Owner: repository maintainer; source-only, no Home sync.
### 2026-11-09 - Dependabot PR #126 / Dependabot maintenance

DE: Branch codex/dependabot-repair-20261109-tinypl0--126; sichtbares Wartungsfenster 09.11.2026, keine
Stoppuhrmessung. chore(deps): bump astral-sh/setup-uv from 6.8.0 to 10.3.3. Dokumentationsentscheidung: NoUpdateRequired
fuer die technische Aenderung; GeneratedUpdate fuer beide vorhandenen
Statistikprofile. Bestehende Referenzwerte bleiben erhalten. Die beobachtete
Liefermenge ist keine Messung von Lernleistung oder KI-Zeitersparnis.
Aktuelle Head-/Plattform-Pruefungen sind vor dem Merge erforderlich.
Owner: Repository-Maintainer; Source-only, kein Home-Sync.

EN: Branch codex/dependabot-repair-20261109-tinypl0--126; observable maintenance window 9 November 2026,
not stopwatch time. chore(deps): bump astral-sh/setup-uv from 6.8.0 to 10.3.3. Documentation impact: NoUpdateRequired for
the technical change; GeneratedUpdate for the existing statistics profiles.
Existing references remain unchanged. Delivery volume is not a measurement
of learning outcomes or AI time savings. Current head/platform checks are
required before merge. Owner: repository maintainer; source-only, no Home sync.
### 2026-11-09 - Dependabot PR #127 / Dependabot maintenance

DE: Branch codex/dependabot-repair-20261109-tinypl0--127; sichtbares Wartungsfenster 09.11.2026, keine
Stoppuhrmessung. Bump the nuget-minor-patch group with 1 update. Dokumentationsentscheidung: NoUpdateRequired
fuer die technische Aenderung; GeneratedUpdate fuer beide vorhandenen
Statistikprofile. Bestehende Referenzwerte bleiben erhalten. Die beobachtete
Liefermenge ist keine Messung von Lernleistung oder KI-Zeitersparnis.
Aktuelle Head-/Plattform-Pruefungen sind vor dem Merge erforderlich.
Owner: Repository-Maintainer; Source-only, kein Home-Sync.

EN: Branch codex/dependabot-repair-20261109-tinypl0--127; observable maintenance window 9 November 2026,
not stopwatch time. Bump the nuget-minor-patch group with 1 update. Documentation impact: NoUpdateRequired for
the technical change; GeneratedUpdate for the existing statistics profiles.
Existing references remain unchanged. Delivery volume is not a measurement
of learning outcomes or AI time savings. Current head/platform checks are
required before merge. Owner: repository maintainer; source-only, no Home sync.
### 2026-11-12 — Sicherheitsrichtlinie / Security policy

DE: Genehmigte Sicherheitsrichtlinie DE zuerst/EN danach auf CEFR-B2-Niveau
harmonisiert, projektspezifische Grenzen und bestehende Reaktionsziele erhalten.
Private Advisory-Links und Sprach-/Überschriftenstruktur geprüft.
Documentation Impact: UpdateRequired; Nachweis unter
`docs/documentation-impact/security-policy-2026-11-12.json`.
Keine Produktlogik geändert; CodeQL unter Tools wird nach Lieferung separat
eingerichtet. Keine AI-Scan-Aktivierung oder neue praktische A11Y-Abnahme.

EN: Harmonised the approved German-first/English-second security policy at
CEFR B2, preserving project boundaries and existing response targets. Checked
private advisory links, language boundaries and heading structure.
Documentation Impact: UpdateRequired; see the evidence path above.
No product logic changed; CodeQL under Tools is configured separately after
delivery. No AI Scan activation or new practical accessibility acceptance.

### 2026-11-13 — Gemeinsame Preset-Sicherheitswartung / Shared preset security maintenance

Vierzehn veroeffentlichte Patch-Releases sind ueber echte Quellen- und Installationsbindungen uebernommen. Gemeinsame Workflow-Rechte sind explizit begrenzt; Produktlogik und Lifecycle bleiben unveraendert. Offene CodeQL-Belegluecken bleiben offen, ohne automatische Alert-Verwerfung.

Fourteen published patches are recorded through real source and installed bindings. Shared workflow permissions are explicitly restricted; product logic and lifecycle remain unchanged. Open CodeQL evidence gaps remain open without automatic alert dismissal.

Documentation Impact: UpdateRequired; [Wartungsnachweis / maintenance evidence](maintenance/shared-security-rollout-2026-11-13.md).

### 2026-11-13 — Intake Authoring 0.3.14 / Intake-Authoring-Folgekorrektur

DE: Die geprüfte Patch-Version 0.3.14 ergänzt den Sicherheitsrollout; Quellen- und Installationsbindungen sowie kompatible Nachweise bleiben getrennt nachvollziehbar. Keine neue Produktfunktion oder menschliche Sicherheitsabnahme.

EN: Verified patch 0.3.14 supplements the security rollout; source, installation and compatible evidence remain separately traceable. No new product feature or human security acceptance.

Documentation Impact: UpdateRequired; [Nachweis / evidence](maintenance/shared-security-rollout-2026-11-13.md).

### 2026-11-13 — npm-Agent-Proben begrenzt / Bound npm agent probes

DE: Die verteilten Wartungsskripte begrenzen npm-Agent-Proben vor der Ausfuehrung. TinyPl0 behaelt seine ausdrueckliche Freigabe fuer alternative Registries. Es wird kein Spec-Kit-Lauf hinzugezaehlt.

EN: Distributed maintenance scripts bound npm agent probes before execution. TinyPl0 retains its explicit opt-in for alternate registries. No Spec Kit run is added.

Documentation Impact: UpdateRequired; [Nachweis / evidence](maintenance/shared-security-rollout-2026-11-13.md).

### 2026-11-13 — Projektgebundene Wartung erhalten / Preserved project maintenance

DE: Die kopierten Wartungstests wurden an den vorhandenen Opt-in-Vertrag für alternative Registries und an die tatsächlich unterstützten CLI-Oberflächen angepasst. Sicherheitsprüfungen der Projektgrenze bleiben aktiv; kein Spec-Kit-Lauf wird ergänzt.

EN: Copied maintenance tests were aligned with the existing opt-in contract for alternate registries and with the supported CLI surfaces. Checks of the project boundary remain active; no Spec Kit run is added.

Documentation Impact: UpdateRequired; [Nachweis / evidence](maintenance/shared-security-rollout-2026-11-13.md).

+### 2026-11-13 — npm-Cachepfad gebunden / Bound npm cache path

DE: Die verteilte Speicherwartung liest den tatsächlich konfigurierten
npm-Cachepfad, prüft ihn innerhalb des Home-Verzeichnisses und bindet genau
diesen Pfad an verify und clean. Eine abweichende Projekt-.npmrc kann die
spätere Bereinigung nicht mehr umleiten. Kein Spec-Kit-Lauf wird ergänzt.

EN: Distributed storage maintenance reads npm's effective cache path, checks
it inside home, and binds that exact path to verify and clean. A different
project .npmrc path can no longer redirect the later cleanup. No Spec Kit run
is added.

Documentation Impact: UpdateRequired; [Nachweis / evidence](documentation-impact/npm-cache-boundary-2026-11-13.json).
## Gesamtstatistik / Overall Statistics

<!-- project-statistics-v2:begin -->

Profil 2 verwendet Git-getrackte Textdateien und sichtbare Git-Aktivitaet. Die Werte beschreiben Lieferdichte, keine persoenliche Arbeitszeit.

*Profile 2 uses Git-tracked text files and visible Git activity. The values describe delivery density, not personal working time.*

| Kennzahl / Metric | Wert / Value |
|---|---:|
| Textbasis / Text base | 312824 lines |
| Textdateien / Text files | 2860 |
| Beobachtbarer Zeitraum / Observable period | 2025-12-28..2026-12-21 |
| Aktivtage / Active days | 121 |
| Relevante Commits / Relevant commits | 550 |
| Zeilen je Aktivtag / Lines per active day | 2585.3 |
| Peak-Tag im Fenster / Peak day in window | 2026-02-14 / 177480 |
| Peak-Woche im Fenster / Peak week in window | 2026-02-08 / 186065 |
| Laengste Serie / Longest streak | 9 days |
| Speedup vs. 80 lines/day | 32.3x |
| Speedup vs. 125 lines/day | 20.7x |
| Methodik / Methodology | v2; source `e1513c459a2f` |

### Artefaktmix / Artifact Mix

```text
Produktiv / Production          [#...................]   2.8% | 8650
Tests                           [#...................]   6.3% | 19691
Dokumentation / Documentation   [##############......]  70.4% | 220311
Skripte / Scripts               [##..................]  10.5% | 32722
Konfiguration / Configuration   [##..................]   8.7% | 27362
Daten und Medien / Data and media [....................]   0.0% | 0
Sonstiger Text / Other text     [#...................]   1.3% | 4088
```

Die Balken teilen die aktuelle getrackte Textbasis in stabile Kategorien. Prozent und Zeilenwert sind die genaue, textorientierte Aussage.

*The bars split the current tracked text base into stable categories. Percentages and line counts provide the exact text-first result.*

### Tagesaktivitaet / Daily Activity

```text
Wochen / Weeks 01..26 | 2025-12-28..2026-06-27
So/Su  0 0 0 0 0 0 4 4 4 4 2 1 4 0 0 1 0 0 0 0 0 0 1 0 4 0
Mo/Mo  0 0 0 0 0 0 1 2 0 0 4 1 0 2 0 1 4 0 4 0 0 0 0 0 0 0
Di/Tu  0 0 0 0 0 0 1 1 0 0 0 0 0 2 0 0 0 0 2 0 0 3 0 0 0 0
Mi/We  0 0 0 0 0 0 1 2 0 0 0 1 1 0 0 0 3 0 2 0 0 0 2 0 4 0
Do/Th  0 0 0 0 0 0 0 3 0 4 0 0 0 0 0 0 0 4 0 0 0 1 1 4 1 0
Fr/Fr  0 0 0 0 0 0 0 3 0 4 0 0 4 4 0 2 4 0 0 0 4 2 2 0 3 2
Sa/Sa  0 0 0 0 0 0 4 4 0 0 2 0 2 0 0 0 0 0 0 0 0 0 0 0 4 0
```

```text
Wochen / Weeks 27..52 | 2026-06-28..2026-12-26
So/Su  0 0 1 4 4 1 4 4 0 4 4 4 4 0 0 0 0 0 0 0 0 3 0 0 4 0
Mo/Mo  3 1 4 4 0 0 0 2 0 0 4 0 0 0 0 0 0 0 0 3 0 1 1 1 2 1
Di/Tu  2 0 3 4 4 0 0 0 0 2 4 0 0 0 0 0 0 0 4 0 0 3 0 0 0 -
Mi/We  2 0 0 2 4 0 0 0 0 4 0 0 0 0 0 0 0 0 0 0 0 1 0 0 1 -
Do/Th  0 0 1 4 0 0 4 0 0 4 0 0 0 0 0 0 0 3 0 2 0 0 0 0 0 -
Fr/Fr  3 4 4 4 1 0 0 0 0 0 3 0 0 0 0 0 0 0 4 4 4 0 0 0 4 -
Sa/Sa  4 4 0 4 2 0 2 0 4 0 3 4 2 0 0 0 0 0 3 0 4 0 1 0 3 -
```

DE: 0 = keine Aenderung; 1 = 1..79; 2 = 80..399; 3 = 400..1599; 4 = 1600+ geaenderte Textzeilen; - = noch nicht abgelaufen.

*EN: 0 = no change; 1 = 1..79; 2 = 80..399; 3 = 400..1599; 4 = 1600+ changed text lines; - = not elapsed.*

### Wochenvolumen / Weekly Volume

```text
Wochen / Weeks 01..26 | 2025-12-28..2026-06-27
  cap 200000 | . . . . . . . . . . . . . . . . . . . . . . . . . .
      166667 | . . . . . . # . . . . . . . . . . . . . . . . . . .
      133333 | . . . . . . # . . . . . . . . . . . . . . . . . . .
      100000 | . . . . . . # . . . . . . . . . . . . . . . . . . .
       66667 | . . . . . . # . . . . . . . . . . . . . . . . . . .
       33333 | . . . . . . # # . # . . . . . . . . . . . . . . . .
           0 +-----------------------------------------------------
```

```text
Wochen / Weeks 27..52 | 2026-06-28..2026-12-26
  cap 200000 | . . . . . . . . . . . . . . . . . . . . . . . . . .
      166667 | . . . . . . . . . . . . . . . . . . . . . . . . . .
      133333 | . . . . . . . . . . . . . . . . . . . . . . . . . .
      100000 | . . . . . . . . . . . . . . . . . . . . . . . . # .
       66667 | . . . . . . . . . . . . . . . . . . . . . . . . # .
       33333 | . . . # . . . . . # . . . . . . . . . # . . . . # .
           0 +-----------------------------------------------------
```

Das Wochenvolumen zeigt Additionen plus Loeschungen. Es ist Aenderungsaktivitaet, nicht die aktuelle Groesse des Repositories.

*Weekly volume shows additions plus deletions. It represents change activity, not the current repository size.*

### Kumulative Entwicklung / Cumulative Development

```text
Wochen / Weeks 01..26 | 2025-12-28..2026-06-27
  cap 500000 | . . . . . . . . . . . . . . . . . . . . . . . . . .
      416667 | . . . . . . . . . . . . . . . . . . . . . . . . . .
      333333 | . . . . . . . . . . . . . . . . . . . . # # # # # #
      250000 | . . . . . . . . . # # # # # # # # # # # # # # # # #
      166667 | . . . . . . # # # # # # # # # # # # # # # # # # # #
       83333 | . . . . . . # # # # # # # # # # # # # # # # # # # #
           0 +-----------------------------------------------------
```

```text
Wochen / Weeks 27..52 | 2026-06-28..2026-12-26
 cap 1000000 | . . . . . . . . . . . . . . . . . . . . . . . . . .
      833333 | . . . . . . . . . . . . . . . . . . . . . . . . . .
      666667 | . . . . . . . . . . . . . . . . . . . . . . . . # #
      500000 | . . . . . . . . . # # # # # # # # # # # # # # # # #
      333333 | # # # # # # # # # # # # # # # # # # # # # # # # # #
      166667 | # # # # # # # # # # # # # # # # # # # # # # # # # #
           0 +-----------------------------------------------------
```

Die kumulative Kurve summiert nur das Brutto-Aenderungsvolumen im Fenster. Sie darf nicht als aktuelle Codebasis gelesen werden.

*The cumulative curve sums gross change volume within the window only. It must not be read as the current code base.*

### Phasenvolumen / Phase Volume

```text
Slots 0..15
   cap 50000 | . . . . . . . . . . . . . . . .
       41667 | . . . . . . . . . . . . . . . .
       33333 | . . . . . . . . . . . . . . . .
       25000 | . . . . . . . . . . . # . . . .
       16667 | . . . . . . . . . . . # . . . .
        8333 | . # . # . . . . . . . # . . . .
           0 +---------------------------------
             00 01 02 03 04 05 06 07 08 09 10 11 12 13 14 15
```

```text
Slots 16..25
    cap 5000 | . . . . . . . . . .
        4167 | . . . . . . . . . .
        3333 | . . # . . . . . . .
        2500 | . . # . . . . . . .
        1667 | . . # . . . . . . .
         833 | # # # . . # . . . .
           0 +---------------------
             16 17 18 19 20 21 22 23 24 25
```

| Slot | Phase | Nettozeilen / Net lines |
|---:|---|---:|
| 0 | Compiler / Compiler | 5308 |
| 1 | Dokumentation / Documentation | 12476 |
| 2 | IDE / IDE | 5125 |
| 3 | Governance / Governance | 8679 |
| 4 | CI / CI | 14 |
| 5 | 002 / 002 | 1557 |
| 6 | Synchronisierung / Synchronization | 162 |
| 7 | Constitution 003 / Constitution 003 | 4846 |
| 8 | 003 Abschluss / 003 closeout | 388 |
| 9 | Next-Intake-Indexreparatur / Next-intake index repair | 7 |
| 10 | Aktueller Serienreview / Current series review | 110 |
| 11 | Secure Development 004 / Secure Development 004 | 25631 |
| 12 | 004 Abschluss / 004 closeout | 836 |
| 13 | Serienreview nach 004 / Series review after 004 | 141 |
| 14 | Sandbox-Bewertung 005 / Sandbox assessment 005 | 2446 |
| 15 | 005 Abschluss / 005 closeout | 342 |
| 16 | Embeddable VM/NuGet vorgezogen / Embeddable VM/NuGet prioritized | 1147 |
| 17 | NuGet-Veröffentlichungsregeln / NuGet publishing policy | 1202 |
| 18 | Embeddable VM/NuGet 006 / Embeddable VM/NuGet 006 | 3770 |
| 19 | 006 Abschluss / 006 closeout | 681 |
| 20 | NuGet-Beschreibungsseiten / NuGet package descriptions | 646 |
| 21 | Feature 032 verlinkte Intake-Evidence / Feature 032 linked intake evidence | 1323 |
| 22 | Storage-Check-only-Make-Härtung / Storage check-only Make hardening | 187 |
| 23 | VM-Ganzzahldivisions-Härtung / VM integer division hardening | 262 |
| 24 | VM-Rücksprungrahmen-Härtung / VM return-frame hardening | 319 |
| 25 | Parser-Verschachtelungsbudget / Parser nesting budget | 526 |

Die festen Slots halten den Phasenvergleich auch bei fehlenden oder spaeter ergaenzten Werten stabil.

*Stable slots keep the phase comparison consistent when values are missing or added later.*

### Beschleunigungsfaktoren / Acceleration Factors

```text
Scale: 0..50x
80 lines/day       [#############.......] 32.3x
125 lines/day      [########............] 20.7x
```

Die Faktoren vergleichen sichtbare Lieferdichte mit den dokumentierten manuellen Referenzen. Sie messen keine Arbeitszeit.

*The factors compare visible delivery density with documented manual references. They do not measure working time.*

### Durchsatzvergleich / Throughput Comparison

```text
Scale: 0..5000 lines/day
Experienced manual [#...................] 80
Thorsten solo      [#...................] 125
Visible repository [##########..........] 2585.3
```

Die gemeinsame Skala vergleicht Referenzen und sichtbare Lieferdichte. Sie schreibt die Git-Aktivitaet keiner Person oder KI pauschal zu.

*The common scale compares references with visible delivery density. It does not attribute Git activity to a person or AI by default.*

### Textalternative / Text Alternative

DE: Das Fenster beginnt am 2025-12-28 und endet am 2026-12-21. Es enthaelt 121 aktive und 238 inaktive vergangene Tage. Peak-Tag: 2026-02-14 / 177480. Peak-Woche: 2026-02-08 / 186065. Laengste Serie: 9 Tage (2026-02-14..2026-02-22).

*EN: The window starts on 2025-12-28 and ends on 2026-12-21. It contains 121 active and 238 inactive elapsed days. Peak day: 2026-02-14 / 177480. Peak week: 2026-02-08 / 186065. Longest streak: 9 days (2026-02-14..2026-02-22).*

| Monat / Month | Geaenderte Textzeilen / Changed text lines |
|---|---:|
| 2026-01 | 0 |
| 2026-02 | 241788 |
| 2026-03 | 63449 |
| 2026-04 | 16807 |
| 2026-05 | 12323 |
| 2026-06 | 37650 |
| 2026-07 | 78913 |
| 2026-08 | 55167 |
| 2026-09 | 52288 |
| 2026-10 | 1546 |
| 2026-11 | 73867 |
| 2026-12 | 112902 |

<!-- project-statistics-v2:end -->
