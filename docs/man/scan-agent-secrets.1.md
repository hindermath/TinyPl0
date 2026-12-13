# scan-agent-secrets(1)

## Name

`scan-agent-secrets` - prueft Repositories und Agenten-Dateien auf moegliche Secrets

*checks repositories and agent files for possible secrets*

## Synopsis

```bash
bash scripts/scan-agent-secrets.sh [--fail-on-high] [WORKSPACE_ROOT]
```

```powershell
pwsh -NoProfile -File scripts/scan-agent-secrets.ps1 [-FailOnHigh] [-WorkspaceRoot PATH]
```

## Beschreibung / Description

Ein Agent ist hier ein Werkzeug, das bei der Entwicklung hilft. Beide Scanner
prüfen bekannte Agentenverzeichnisse einschließlich ignorierter Dateien.
`scripts/config/agent-template-paths.txt` enthält pro Zeile einen exakten Pfad
ab der Projektwurzel. Auch für freigegebene Pfade gilt die Inhaltsprüfung.
Der höchste Befund bestimmt das Ergebnis je Verzeichnis oder Anweisungsdatei.

An agent is a development tool. Both scanners check known agent folders,
including ignored files. Each line in `scripts/config/agent-template-paths.txt`
names one exact project-relative path. Content checks apply to listed files too.
The highest finding determines each folder or instruction file result.

| Stufe / Level | Bedeutung / Meaning |
|---|---|
| OK | Nur geprüfte Vorlagen an freigegebenen Pfaden / Only checked templates at approved paths |
| low | Unbekannter Pfad oder leeres Verzeichnis / Unlisted path or empty folder |
| medium | Persönliche Einstellungen, Sitzungen oder Protokolle / Personal settings, sessions or logs |
| high | Verdächtiger Dateiname, Inhaltsfund oder symbolischer Link / Suspicious filename, content finding or symbolic link |

Beispiel für das erste Ausbildungsjahr. Liegt neben den neun zugelassenen
Prompts eine persönliche Konfiguration, meldet der Ordner `medium`.
Die Prompts bleiben freigegeben. Speichere persönliche Daten außerhalb
des Projekts. Nimm sie nie in die Pfadliste auf.

First-year example. A personal configuration beside the nine approved
prompts makes the folder `medium`. The prompts remain approved.
Store personal data outside the project and keep it off the path list.

Wenn `gitleaks` installiert ist, prüfen beide Varianten zusätzlich vorgemerkte
Änderungen. PowerShell prüft auch die von Git verwalteten Dateien im Arbeitsbaum.
Nur bei dieser zusätzlichen Prüfung sind bekannte Beispielzeilen aus Tests,
Quelltext und Dokumentation über Pfad und SHA-256 der UTF-8-Zeile ohne Zeilenende
in `scripts/config/reviewed-example-lines.txt` vermerkt. Jede geänderte Zeile
ist neu zu prüfen. Niemals Treffer ungeprüft übernehmen.

When installed, `gitleaks` also checks staged changes in both variants.
PowerShell additionally checks tracked working files. Only this extra pass
recognizes reviewed examples from tests, code and documentation by exact path
and SHA-256 of the UTF-8 line without its line ending. Changed lines require
fresh review. Never add findings automatically.

Der Git-Index enthält die für den nächsten Commit vorgemerkten Dateien.
Der folgende Test prüft dort die Codex-Pfade und testet beide Scanner in
einem temporären Repository mit künstlichen Daten. Git darf unter
`.codex/` nur die neun benannten Prompts erfassen. Das gilt auch bei
erzwungenem Hinzufügen.

The Git index holds the next commit's staged files. This test checks Codex
paths there and exercises both scanners in a temporary repository with
synthetic data. Only the nine named prompts may enter Git under `.codex/`,
even when files are added by force.

```powershell
pwsh -NoProfile -File scripts/tests/test-agent-templates.ps1
```

NIST SSDF und CWE Top 25 gelten für beide Projekte. Die Prüfung deckt
versehentlich eingecheckte Zugangsdaten ab. ASVS und Zero Trust sind für
diese lokalen Skripte ohne Webdienst oder verteilten Betrieb nicht anwendbar.
SBOM, VEX und AI-SBOM entfallen hier ohne Auslieferung, neuen Komponentenbefund
oder KI-Laufzeit. SLSA und OpenSSF bleiben Prüfhilfen für CI und Lieferkette.
CAPEC, OWASP SAMM, Cheat Sheets und Proactive Controls ergänzen die Sicherheitsplanung.

NIST SSDF and CWE Top 25 apply to both projects. This check covers accidental
credential commits. ASVS and Zero Trust do not apply to these local scripts
without web or distributed services. SBOM, VEX and AI-SBOM are not applicable
without a release, a new component finding or an AI runtime. SLSA and OpenSSF
support CI and supply chain reviews. CAPEC, OWASP SAMM, Cheat Sheets and
Proactive Controls inform security planning.

Der gemeinsame `pre-push`-Hook nutzt `gitleaks` separat fuer die zu pushenden
Commit-Ranges. Fehlt `gitleaks`, blockiert das allein nicht; der Regex-Fallback
bleibt fuer die geaenderten getrackten Dateien aus diesen Push-Ranges aktiv.

*The shared `pre-push` hook uses `gitleaks` separately for the commit ranges
being pushed. Missing `gitleaks` does not block by itself; the regex fallback
remains active for the changed tracked files from those push ranges.*

## Optionen / Options

| Bash | PowerShell | Bedeutung / Meaning |
|---|---|---|
| `--fail-on-high` | `-FailOnHigh` | Exit-Code 2 bei HIGH-Befund / exit 2 on HIGH finding |
| `WORKSPACE_ROOT` | `-WorkspaceRoot PATH` | Zu pruefendes Repository / repository to scan |
| `--help` | `Get-Help` | Hilfe anzeigen / show help |

## Beispiele / Examples

```bash
bash scripts/scan-agent-secrets.sh --fail-on-high .
```

```powershell
pwsh -NoProfile -File scripts/scan-agent-secrets.ps1 -FailOnHigh
```

## Sicherheit / Security

`gitleaks` wird mit `--redact` ausgefuehrt, damit Befunde keine Roh-Secrets in
Terminalausgaben schreiben. Bei einem echten Treffer muss das Secret sofort
rotiert und die Ursache bereinigt werden.

*`gitleaks` runs with `--redact` so findings do not print raw secrets to the
terminal. On a real finding, rotate the secret immediately and fix the cause.*
