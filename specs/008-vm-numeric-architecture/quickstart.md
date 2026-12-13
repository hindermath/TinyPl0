# TP1-02 · Prüfanleitung / Verification guide

## Übung / Exercise

Erst nach Planprüfung, Aufgaben und Analyse ausführen. Für jeden Versuch frische VM und synthetische Eingabe verwenden. Dieselbe Befehlsfolge einmal vollständig und einmal schrittweise ausführen. Die Zahlen links sind Befehlspositionen.

Run only after plan review, tasks and analysis. Use a fresh VM and synthetic input for each test. Run the same sequence in full and step by step. Numbers on the left are instruction positions.

```text
 0  Int 0 3
 1  Cal 0 3
 2  Opr 0 0
 3  Int 0 3
 4  Cal 0 6
 5  Opr 0 0
 6  Int 0 4
 7  Opr 0 14
 8  Sto 0 3
 9  Lod 0 3
10  Opr 0 15
11  Opr 0 0
```

1. **AC1** Vor jedem Aufruf P+1, B und T notieren. Bei 7 über den Testadapter `double 3.75` liefern. Platz 10 speichert den Wert. Bei 10 genau eine gleiche Ausgabe ohne Protokoll erwarten. Nach 11 gilt (P,B,T) = (5,4,6), nach 5 gilt (2,1,3). Danach einen normalen Ganzzahllauf prüfen.
2. **AC2** Für jeden neuen Lauf bei 7 eine 7 ablegen. Bei 8 mit `Sto` jede Kombination aus Ebene 0, 1, 2 und Versatz 0, 1, 2 testen. Zusätzlich Ebene 2 mit Versatz 3 und 6 auf die Basen 4 und 7 richten. Auch mit Protokoll die [Fehlerregeln](contracts/numeric.md) prüfen. Vor `Int` nach `Cal 0 2` muss `Lit` an Position 2 mit P = 2 und Zähler 2 scheitern.
3. **AC3** Vor 10 eine Kopie sichern. Ausgelesene Arrays ändern, weitergehen und neu initialisieren. Alte Aufnahme vollständig vergleichen und Folgeschritt gegen unberührten Lauf prüfen.
4. **AC4** Ohne `Int` mit `Lit 7`, `Lit 2`, Addition, Ausgabe und Rückkehr genau 9 und `Halted` erwarten. Alle 41 Fälle zusätzlich mit den jeweiligen Katalogoptionen prüfen.

**English**

1. **AC1** Record P+1, B and T before each call. Supply double 3.75 at 7. Slot 10 stores it. Expect one identical output at 10 with tracing off. Check (5,4,6) after 11 and (2,1,3) after 5. Follow with an ordinary integer run.
2. **AC2** Push integer 7 at position 7 in each fresh run. At 8 test all nine level and offset pairs from 0 to 2. Also use level 2 with offsets 3 and 6 to reach bases 4 and 7. Check fault rules with tracing on too. Before allocation after `Cal 0 2`, a literal at index 2 must fail at P = 2, count 2.
3. **AC3** Save a snapshot before 10. Edit returned arrays, step and reinitialise. Compare the entire saved snapshot and check the next step against an untouched run.
4. **AC4** Without allocation, push 7 and 2, add, print and return. Expect 9 once and Halted. Also check all 41 cases with their catalog options.

## Befehlsnachweise / Command evidence

Später einzeln ab Projektwurzel auf macOS arm64 ausführen. **Vor jedem Build und Test** den [Versionszähler](plan.md) erhöhen. Die Filter benennen geplante xUnit-Tests. Der erste Filter muss vor der Korrektur fachlich scheitern und danach bestehen. Ohne Treffer, bei Compilerfehler oder fremdem Fehler stoppen. Kein Prüflauf in dieser Planphase.

Later run each command separately from the repository root on macOS arm64. **Advance the version counter before every build and test.** Filters name planned xUnit tests. The first must fail on the intended assertion before the fix and pass afterwards. Stop for zero matches, compilation errors or unrelated failures. No product runs during planning.

```powershell
uname -sm
dotnet --info
dotnet restore TinyPl0.sln --locked-mode
dotnet build TinyPl0.sln -c Release --no-restore -warnaserror:CS1591
dotnet test TinyPl0.sln -c Release --filter FullyQualifiedName~FirstProtectedStore
dotnet test TinyPl0.sln -c Release --filter FullyQualifiedName~VmFrameAccessTests
dotnet test TinyPl0.sln -c Release --filter FullyQualifiedName~VmNumericTransportTests
dotnet test TinyPl0.sln -c Release --filter 'FullyQualifiedName~CatalogCasesTests|FullyQualifiedName~VmCompatibilityTests'
dotnet test TinyPl0.sln -c Release --collect:"XPlat Code Coverage" --logger trx
dotnet tool run docfx docfx.json
$env:MANAGE_DOCS_SERVER = '1'
npm run test:docs:a11y
```

Den Release-Build nach der Änderung wiederholen. In `tests/a11y/docfx-a11y.spec.mjs` die Seiten und lynx-Auszüge um `VmState` ergänzen. Node 24, Chromium und lynx voraussetzen. Bei leerem Bericht, fehlender Seite oder axe-Befund stoppen. Tastatur, Fokus, Sprache, Überschriften, Sprunglinks und Lesereihenfolge manuell prüfen.

Repeat the Release build after changes. Add VmState to both the page list and lynx dumps in the accessibility suite. Require Node 24, Chromium and lynx. Stop on empty reports, missing pages or axe findings. Manually check keyboard access, focus, language, headings, skip links and reading order.
