# TinyPl0 · Arbeitsplatz / Workstation

**Mac-first · 2026-12-13** — Verbindlich ist macOS auf Apple Silicon mit .NET 11 und C# 15. Rider ist primär, VS Code optional. Windows, WSL2/Ubuntu und Linux sind optionale Kompatibilitätsprüfungen. Fehlende oder fehlgeschlagene Läufe dokumentieren. Sicherheits-, Integritäts- und Lieferkettenprüfungen bleiben unabhängig vom Runner Pflicht.

*Require macOS on Apple Silicon with .NET 11 and C# 15. Prefer Rider. VS Code is optional. Windows, WSL2/Ubuntu and Linux compatibility checks are optional. Report missing or failed runs. Security, integrity and supply-chain checks remain mandatory on any runner.*

1. Öffne in Rider die Datei `TinyPl0.sln` und wähle `Pl0.Ide` als Startprojekt. Verwende ein echtes Terminal für Tastaturtests.
2. Optional den Projektordner in VS Code öffnen. Wähle dieselbe Solution im C# Dev Kit. Prüfe vor dem Installieren die Empfehlungen für C#, PowerShell und Mermaid. Markdown lässt sich mit der Vorschau lesen.
3. Starte „TinyPl0 build“ oder „TinyPl0 test“ über die Aufgabenliste. F5 öffnet „Pl0.Ide · Terminal“ mit Debugger. Prüfe einen Haltepunkt vor dem ersten Dialog.
4. Öffne Pflichtenheft.md. Die vorhandenen Empfehlungen in .vscode/settings.json verweisen auf Spec-Kit-Befehle. Prüfe lokale Vertrauenseinstellungen einschließlich Skriptfreigaben vorab. Die Statusprüfung unten liest die Reihenfolge. Eine Empfehlung startet kein Feature.


*Open TinyPl0.sln in Rider and select Pl0.Ide. Use a terminal for keyboard tests. Optionally open the folder in VS Code, select the same solution in C# Dev Kit and review C#, PowerShell and Mermaid recommendations. Use Markdown preview. Run the build or test task. F5 launches the integrated terminal. Check a breakpoint before the first dialog. Read Pflichtenheft.md and inspect workspace trust and existing script approvals before using recommended Spec Kit commands. The status check below only reads the order. Update tasks and launch paths with any rename.*

## Im Terminal / In a terminal

```sh
dotnet --version
dotnet restore TinyPl0.sln
dotnet build TinyPl0.sln
dotnet test TinyPl0.sln
dotnet run --project src/Pl0.Ide
pwsh -NoProfile -File .specify/presets/intake-sequencing-governance/scripts/validate-intake-series-manifest.ps1 -File requirements/intakes/series/tinypl0-delivery/manifest.json
```

PowerShell 7 bevorzugen, vorhandene Bash-Skripte ergänzend verwenden. Git und gh verwalten Änderungen. Für APIs DocFX mit Playwright, axe und lynx prüfen. Agenten beachten vor Build und Test die Versionsregeln in AGENTS.md.

*Prefer PowerShell 7 and use existing Bash scripts as needed. Use Git and gh for changes. Verify DocFX APIs with Playwright, axe and lynx. Agents follow AGENTS.md version rules before build and test.*
