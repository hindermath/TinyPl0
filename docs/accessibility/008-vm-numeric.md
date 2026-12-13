# TP1-02 · VM-Zustand lesen / Reading VM state

## Quellprüfung / Source review

Die Anleitung nennt Adressen und Fehlerfolgen im Text. Die XML-Dokumentation
erklärt den Zähler und beide Stapelkopien. Die [Tests](../../tests/a11y/docfx-a11y.spec.mjs)
prüfen zusätzlich `api/Pl0.Vm.VmState.html` mit Playwright und axe. Der Textbrowser
lynx muss dort VmState, Stack, CurrentInstruction und ExecutedInstructions finden.
`node --check tests/a11y/docfx-a11y.spec.mjs` bestand. Keine Änderung der Terminaloberfläche.

The guide explains addresses and faults in text. XML documentation explains the
counter and both copies. Browser and axe tests now include the VmState page.
The lynx text check requires the four terms above. Syntax passed. No terminal UI change.

## Messung durch den Koordinator / Coordinator measurements

Offen am Lieferstand. DocFX ausführen, dann alle sieben Seiten prüfen. Für
WCAG 2.2 AA Sprache, Überschriften, Lesereihenfolge, Sprunglink, Tastatur und
sichtbaren Fokus prüfen. Fehlende Seiten, leere Berichte und axe-Befunde sperren
die Abnahme. Revision, Ergebnisse und Abweichungen hier ergänzen.

Pending for the delivery revision. Run DocFX and check all seven pages. For WCAG
2.2 AA verify language, headings, reading order, skip link, keyboard and visible
focus. Missing pages, empty reports and axe findings block acceptance. Record
revision, results and deviations here.

```powershell
dotnet tool run docfx docfx.json
$env:MANAGE_DOCS_SERVER = '1'
npm run test:docs:a11y
```
