# TP1-02 · Prüfanleitung / Verification guide

## IDE-Lehrbeispiel / IDE walkthrough

### Eingeben und starten / Enter and run

Wähle unter **Kompilieren → Einstellungen** den Dialekt **Extended**. Er erlaubt
`? x` (eine Ganzzahl einlesen) und `! x` (den Wert ausgeben). Übernimm nur den
folgenden Quelltext in den Editor. Speichere ihn zum Beispiel als
`vm_numeric_test.pl0`.

Choose **Extended** under **Kompilieren → Einstellungen**. It supports
`? x` (read an integer) and `! x` (print its value). Copy just the following
source into the editor. Save it as `vm_numeric_test.pl0`.

```text
procedure outer;
  procedure inner;
    var x;
    begin
      ? x;
      ! x
    end;
  begin
    call inner
  end;
begin
  call outer
end.
```

1. Wähle **Kompilieren → Build**, dann **Ausfuehren → Run**. Gib `7` ein.
   Im Fenster **Ausgabe** erscheint genau einmal `7`.
2. Wähle erneut **Build** und dann wiederholt **Debug → Step**. Ein Schritt
   führt einen Maschinenbefehl aus. Gib beim siebten Schritt wieder `7` ein.
3. Halte nach dem achten Schritt an. Wo steht die lokale Variable `x`?
   Vergleiche den Stapel unten. Gehe bis zum Status `Halted` weiter.
4. Wiederhole den Lauf und die Schritte mit `42`. Vergleiche beide Stapel
   direkt nach Schritt 8. Welche Zeile hat sich geändert?

**English**

1. Select **Kompilieren → Build**, then **Ausfuehren → Run**. Enter `7`.
   The **Ausgabe** window shows a single `7`.
2. Select **Build** again, then **Debug → Step** repeatedly. Each step runs
   one machine instruction. Enter `7` again at step seven.
3. Pause after step eight. Where is the local variable `x`? Compare the
   stack below. Continue until the status reads `Halted`.
4. Repeat the run and the steps with `42`. Compare both stacks immediately
   after step 8. Which row has changed?

### Register lesen / Reading registers

Ein Register hält eine Zahl, die der virtuellen Maschine (VM) bei der
Ausführung hilft. Der Stapel ist ein Speicher, der beim Aufruf einer
Prozedur wächst. Jeder Aufruf erhält einen eigenen Bereich, den Rahmen.

A register holds a number that helps the virtual machine (VM) run the
program. The stack is memory that grows as procedures are called. Each
call gets its own area, called a frame.

| IDE | VM | Bedeutung / Meaning | Anzeige / Display |
|---|---|---|---|
| IP | P | Befehlszeiger, Adresse des nächsten Befehls / Instruction pointer, address of the next instruction | `IP = P` |
| BP | B | Basiszeiger, Anfang des aktuellen Rahmens / Base pointer, start of the current frame | `BP = max(0, B − 1)` |
| SP | T | Stapelzeiger, oberster belegter Platz / Stack pointer, top occupied slot | `SP = max(0, T − 1)` |

Die VM zählt die Plätze ab 1, die IDE ab `[000]`. Nur die Platznummern und
Zeiger werden umgerechnet. Die gespeicherten Werte bleiben gleich.
`max` wählt die größere Zahl. Daher zeigt die IDE auch bei leerem Stapel
`SP=0`. Achte zusätzlich auf `<leer>`.

The VM counts slots from 1. The IDE starts at `[000]`. Only slot labels and
pointers are converted. Stored values stay unchanged. The function `max`
picks the larger number, so an empty stack also shows `SP=0`. Check for
`<leer>` as well.

### 13 Einzelschritte / 13 steps

Lies jede Zeile **nach** einem Klick auf **Step**. Links steht der gerade
ausgeführte Befehl. Die Zeile **Instruktion** und die Markierung im
Codefenster folgen dem neuen IP. Bei `Halted` kann wieder der Befehl an
Adresse 0 erscheinen. Das Programm ist beendet.

Read each row **after** selecting **Step**. The second column shows the
instruction just executed. **Instruktion** and the code marker follow the
new IP. At `Halted` the instruction at address 0 can appear again. Execution
has ended.

| Schritt / Step | Ausgeführt / Executed | IDE IP | BP | SP | VM P, B, T | Wirkung / Effect |
|---:|---|---:|---:|---:|---|---|
| 1 | `0 jmp 0 12` | 12 | 0 | 0 | 12, 1, 0 | Zum Hauptprogramm springen / Jump to main |
| 2 | `12 int 0 3` | 13 | 0 | 2 | 13, 1, 3 | Drei Plätze reservieren / Reserve three slots |
| 3 | `13 cal 0 9` | 9 | 3 | 2 | 9, 4, 3 | outer aufrufen / Call outer |
| 4 | `9 int 0 3` | 10 | 3 | 5 | 10, 4, 6 | Rahmen für outer / Frame for outer |
| 5 | `10 cal 0 3` | 3 | 6 | 5 | 3, 7, 6 | inner aufrufen / Call inner |
| 6 | `3 int 0 4` | 4 | 6 | 9 | 4, 7, 10 | Rahmen mit x / Frame including x |
| 7 | `4 opr 0 14` | 5 | 6 | 10 | 5, 7, 11 | 7 einlesen / Read 7 |
| 8 | `5 sto 0 3` | 6 | 6 | 9 | 6, 7, 10 | In x speichern / Store in x |
| 9 | `6 lod 0 3` | 7 | 6 | 10 | 7, 7, 11 | Kopie von x laden / Load a copy of x |
| 10 | `7 opr 0 15` | 8 | 6 | 9 | 8, 7, 10 | 7 ausgeben / Print 7 |
| 11 | `8 opr 0 0` | 11 | 3 | 5 | 11, 4, 6 | Zurück zu outer / Return to outer |
| 12 | `11 opr 0 0` | 14 | 0 | 2 | 14, 1, 3 | Zurück zum Hauptprogramm / Return to main |
| 13 | `14 opr 0 0` | 0 | 0 | 0 | 0, 0, 0 | Ende / Halted |

**Warum liegt BP kurz über SP?** In Schritt 3 und 5 setzt `cal` die neue
Basis und sichert die Aufrufdaten. Erst `int` hebt die Stapelspitze an.
Bis dahin zeigt die IDE die neuen Plätze noch nicht an.

**Why is BP briefly above SP?** In steps 3 and 5, `cal` sets the new base
and saves the call information. The next `int` raises the stack top.
Until then the IDE does not display the new slots.

### Stapel nach Schritt 8 / Stack after step 8

`IP=6, BP=6, SP=9` · `Instruktion: lod 0 3`

| IDE | VM | Wert / Value | Rahmen / Frame | Inhalt / Contents |
|---|---:|---:|---|---|
| `[000]` | 1 | 0 | Hauptprogramm / Main | Statischer Link / Static link |
| `[001]` | 2 | 0 | Hauptprogramm / Main | Dynamischer Link / Dynamic link |
| `[002]` | 3 | 0 | Hauptprogramm / Main | Rücksprung / Return |
| `[003]` | 4 | 1 | outer | Statischer Link / Static link |
| `[004]` | 5 | 1 | outer | Dynamischer Link / Dynamic link |
| `[005]` | 6 | 14 | outer | Rücksprung / Return |
| `[006]` BP | 7 | 4 | inner | Statischer Link / Static link |
| `[007]` | 8 | 4 | inner | Dynamischer Link / Dynamic link |
| `[008]` | 9 | 11 | inner | Rücksprung / Return |
| `[009]` SP | 10 | 7 | inner | Lokale Variable / Local variable x |

- Der **statische Link** führt zum Rahmen der umgebenden Prozedur im
  Quelltext. Der **dynamische Link** führt zum tatsächlichen Aufrufer.
  Hier sind beide für `inner` gleich. Die gespeicherte VM-Basis 4 zeigt
  auf die IDE-Zeile `[003]` von `outer`.
- Die **Rücksprungadresse** ist die Adresse direkt hinter `cal`.
  Aus `inner` geht es zu 10 + 1 = 11, aus `outer` zu 13 + 1 = 14.
- Bei `sto 0 3` bedeutet 0 „aktueller Rahmen“ und 3 „drei Plätze ab der
  Basis weiter“. Die ersten drei Plätze sind geschützt. Also liegt `x`
  bei BP + 3 = 9. Der Eingabewert von `[010]` wird dort gespeichert.
  `lod` legt eine Kopie auf `[010]`. Die Ausgabe entfernt nur diese Kopie.

**English**

- The **static link** points to the frame of the enclosing source block.
  The **dynamic link** points to the actual caller. Both links in `inner`
  point to `outer` here. Stored VM base 4 refers to IDE row `[003]`.
- The **return address** follows the call. From `inner` execution returns
  to 10 + 1 = 11. From `outer` it returns to 13 + 1 = 14.
- In `sto 0 3`, 0 selects the current frame and 3 is the offset from its
  base. The first three slots are protected. So `x` is at BP + 3 = 9.
  The input from `[010]` moves there. Then `lod` puts a copy in `[010]`.
  Output removes only that copy.

**Kontrolle mit 42:** Nach Schritt 8 steht nur in `[009]` ein anderer Wert.
Alle 13 Registerzeilen bleiben gleich. Run und Step geben jeweils einmal
`42` aus. So kannst Du Daten und Aufrufverwaltung auseinanderhalten.

**Check with 42:** After step 8 only the value in `[009]` differs. All 13
register rows stay the same. Run and Step each print `42` once. This helps
you distinguish data from call management.

## Direkter VM-Test / Direct VM test

Der folgende handgeschriebene P-Code hat eigene Befehlsadressen. Der
Compiler legt die Prozeduren vor dem Hauptprogramm ab und erzeugt zusätzliche
Sprünge. Daher hat die IDE andere Rücksprungadressen. Der Testwert `3.75`
gehört nur zum internen Testadapter. In der IDE bleiben wir bei Ganzzahlen.

The hand-written P-code below has its own instruction addresses. The compiler
places procedures before main and adds jumps. This changes the return addresses
in the IDE. Only the internal test adapter accepts `3.75`. Use integers in the IDE.

Für die folgenden Abnahmekriterien (AC) führen die automatisierten Tests
den P-Code direkt aus. Die Zahlen links sind Adressen ab 0. Die Befehle
zum Starten der Tests stehen unten. Für die IDE genügt die Übung oben.

For the following acceptance criteria (AC), automated tests run P-code
directly. The numbers on the left are addresses starting at 0. Find the
test commands below. For IDE practice, use the exercise above.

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

## Regression prüfen / Check for regressions

Prüfe mit .NET 11 und PowerShell 7 auf macOS arm64 ab der Projektwurzel,
ob das Verhalten erhalten bleibt. Führe die Befehle einzeln aus.
**Vor jedem Build und Test** den [Versionszähler](plan.md) erhöhen.
Jeder Filter muss Tests finden und bestehen. Auch `FirstProtectedStore`
muss heute grün sein. Er prüft, dass die VM den Schreibzugriff mit
Diagnose 99 abweist. Der frühere rote Test gehört zur Entwicklung.

Use .NET 11 and PowerShell 7 on macOS arm64 from the repository root.
Run each command separately. **Advance the [version counter](plan.md)
before every build and test.** Every filter must find tests and pass.
Today `FirstProtectedStore` must also pass. It checks that the VM rejects
the write with diagnostic 99. The red test was part of development.

| Ziel / Goal | Testgruppe / Test class | Erwartung / Expected result |
|---|---|---|
| AC1 | `VmNumericTransportTests` | Je Lauf einmal 3.75, danach Ganzzahlen 13 und 17 / One 3.75 per run, then integers 13 and 17 |
| AC2 | `VmFrameAccessTests` | Geschützte Zugriffe scheitern ohne Datenänderung / Protected accesses fail without changing data |
| AC3 | `VmNumericTransportTests` | Gesicherter Zustand bleibt unverändert / Saved state stays unchanged |
| AC4 | `CatalogCasesTests`, `VmCompatibilityTests` | Ausgabe 9 ohne Rahmen und 41 passende Referenzfälle / Output 9 without a frame and 41 matching reference cases |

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
```

### Dokumentation prüfen / Check the documentation

Öffne PowerShell im Projektverzeichnis von TinyPl0. Der erste Befehl stellt
die lokalen Werkzeuge aus `.config/dotnet-tools.json` wieder her. Auch wenn
DocFX global installiert ist, benötigt `dotnet tool run` die lokale Version.
Warte auf die erfolgreiche Wiederherstellung, bevor Du fortfährst.

Für den Dokumentationslauf brauchst Du außerdem Node 24, die
installierten Testpakete, Chromium und lynx. Die Tests enthalten bereits
die API-Seite von `VmState`. Prüfe auch die beiden Tabellen dieser Anleitung
mit der Tastatur und in der Textansicht. Die Spaltenüberschriften müssen
IDE und VM eindeutig unterscheiden. Installiere in einem frischen Checkout
die Testpakete mit `npm --prefix tests/a11y ci` und bei Bedarf Chromium mit
`npm --prefix tests/a11y exec -- playwright install chromium`.

Open PowerShell in the TinyPl0 repository root. The first command restores
the local tools listed in `.config/dotnet-tools.json`. Even if DocFX is installed
globally, `dotnet tool run` needs the local version. Wait for the restore to
succeed before continuing.

For the documentation check, also use Node 24, the installed test
packages, Chromium and lynx. Tests already include the `VmState` API page.
Check both walkthrough tables with the keyboard and in text view too.
Column headings must distinguish the IDE from the VM. In a fresh checkout,
install the test packages with `npm --prefix tests/a11y ci` and, if needed,
Chromium with `npm --prefix tests/a11y exec -- playwright install chromium`.

```powershell
dotnet tool restore
dotnet tool run docfx docfx.json
$env:MANAGE_DOCS_SERVER = '1'
npm --prefix tests/a11y test
lynx -assume_charset=UTF-8 -display_charset=UTF-8 -dump -nolist _site/specs/008-vm-numeric-architecture/quickstart.html
```

Bei leerem Bericht, fehlender Seite oder axe-Befund stoppen. Tastatur, Fokus, Sprache, Überschriften, Sprunglinks und Lesereihenfolge manuell prüfen.

Stop on empty reports, missing pages or axe findings. Manually check keyboard access, focus, language, headings, skip links and reading order.
