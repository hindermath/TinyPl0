# TinyPl0 VM-Befehlssatz

## TP1-01 · Ausführung und Kompatibilität / Execution and compatibility

Der Standard führt P-Code mit vorzeichenbehafteten 32-Bit-Ganzzahlen auf der Stapel-VM aus. P zeigt auf den nächsten Befehl, B auf die Basis des aktuellen Aufrufs und T auf die Stapelspitze. Bestehende P-Code-Dateien behalten die Opcode-Werte 0 bis 7. Der Leser akzeptiert `Inc` als Alias für `Int`. Die öffentlichen Aufrufe `Run`, `Initialize` und `Step` folgen dem bestehenden Host-Vertrag. [Host-Vertrag](../specs/006-embeddable-vm-nuget/contracts/host-api.md)

Jede später beauftragte Erweiterung muss ausdrücklich gewählt werden und ihre Auswirkungen auf P-Code, VM, Dateien und öffentliche Aufrufe belegen. Optimierung und das Ausführungsziel CLR benötigen jeweils eine eigene Architekturentscheidung. [Entwurfsbeispiele](../specs/007-constitution-extensions/quickstart.md)

The default runs P-code with signed 32-bit integers on the stack VM. P points to the next instruction, B to the base of the current call and T to the top of the stack. Existing P-code files retain opcode values 0 through 7. The reader accepts `Inc` as an alias for `Int`. The public calls `Run`, `Initialize` and `Step` follow the existing host contract. [Host contract](../specs/006-embeddable-vm-nuget/contracts/host-api.md)

Each future extension requires an explicit selection and evidence of how it affects P-code, the VM, files and public calls. Optimization and the CLR execution target each need a separate architecture decision. [Design examples](../specs/007-constitution-extensions/quickstart.md)

## Instruktionsformat
Jede Instruktion besteht aus:
- `op`: Opcode
- `l`: Lexikalische Level-Differenz
- `a`: Argument (Adresse oder Untercode)

Kodiert in C# als:
- [Instruction.cs](https://github.com/hindermath/TinyPl0/blob/main/src/Pl0.Core/Instruction.cs)
- [Opcode.cs](https://github.com/hindermath/TinyPl0/blob/main/src/Pl0.Core/Opcode.cs)

## Opcodes
| Opcode | Wert | Bedeutung |
|---|---:|---|
| `lit` | 0 | Konstante `a` auf Stack laden |
| `opr` | 1 | ALU-/Kontrolloperation nach Untercode `a` |
| `lod` | 2 | Variable aus statischer Tiefe `l`, Offset `a` laden |
| `sto` | 3 | Obersten Stackwert in statische Tiefe `l`, Offset `a` speichern |
| `cal` | 4 | Prozeduraufruf mit statischem Link |
| `int` | 5 | Stack um `a` Zellen erweitern |
| `jmp` | 6 | Unbedingter Sprung zu `a` |
| `jpc` | 7 | Bedingter Sprung zu `a` bei `0` auf Stack |

### Klarstellung zu `Inc`, `Int` und `int`

Deutsch:
Historische P-Code-Artefakte schreiben die Stack-Reservierungsoperation oft als
`Inc`. TinyPl0 liest diese Eingabe ebenfalls ein und bildet sie intern auf
denselben Opcode `Int` ab. In TinyPl0-Listings, `ToAsm()`-Ausgaben und der
gepflegten Dokumentation bleibt die kanonische Textform trotzdem `int`, damit
aktuelles Lernmaterial und bestehende Artefakte konsistent bleiben.

English:
Historical P-Code artifacts often write the stack-reservation operation as
`Inc`. TinyPl0 accepts that input as well and maps it internally to the same
`Int` opcode. In TinyPl0 listings, `ToAsm()` output, and the maintained
documentation, the canonical text form still stays `int` so current teaching
material and existing artifacts remain consistent.

## OPR-Untercodes
| Untercode | Bedeutung |
|---:|---|
| 0 | Return (Frame verlassen) |
| 1 | Vorzeichenwechsel (`-x`) |
| 2 | Addition |
| 3 | Subtraktion |
| 4 | Multiplikation |
| 5 | Vorzeichenbehaftete Integer-Division mit Abschneiden gegen null |
| 6 | `odd`-Test |
| 8 | Gleichheit (`=`) |
| 9 | Ungleichheit (`#`) |
| 10 | Kleiner (`<`) |
| 11 | Groesser-gleich (`>=`) |
| 12 | Groesser (`>`) |
| 13 | Kleiner-gleich (`<=`) |
| 14 | Integer-Eingabe (`?`) |
| 15 | Integer-Ausgabe (`!`) |

Implementierung:
- [VirtualMachine.cs](https://github.com/hindermath/TinyPl0/blob/main/src/Pl0.Vm/VirtualMachine.cs)

## Registermodell
- `P`: Program Counter
- `B`: Basiszeiger (aktueller Aktivierungsrahmen)
- `T`: Stack-Top

Statische Kette (`base(l)`) wird ueber `ResolveBase` aufgeloest.

## Definierte Laufzeitdiagnosen
| Code | Bedeutung |
|---:|---|
| 206 | Division durch 0 |
| 207 | Ungültiges oder ausgeschöpftes Instruktionsbudget |
| 208 | Ungültige Stackgröße außerhalb `3..1_000_000` |
| 212 | Nicht darstellbare Integer-Division `-2147483648 / -1` |
| 98 | EOF bei Integer-Eingabe |
| 97 | Ungueltiges Integer-Format bei Eingabe |
| 99 | Sonstiger VM-Laufzeitfehler (z. B. Stack-/Pointerfehler) |

OPR 5 prüft Division durch null und den einzigen in `Int32` nicht
darstellbaren Quotienten vor einer Stackänderung. Beide Fälle enden als
kontrollierter `ArithmeticFault`; es verlässt keine CLR-Ausnahme die VM-Grenze.
Alle anderen Quotienten behalten die C#-Semantik mit Abschneiden gegen null.

*OPR 5 checks division by zero and the only quotient that `Int32` cannot
represent before mutating the stack. Both cases terminate as controlled
`ArithmeticFault` results; no CLR exception escapes the VM boundary. All other
quotients retain C# truncation-towards-zero semantics.*

## TP1-02 · Steuerplätze und Daten / Control slots and data

Ein Rahmen ist der Stapelbereich eines Aufrufs. Die ersten drei Plätze enthalten
die Basis des umgebenden Blocks, die Basis des Aufrufers und die Position für
die Rückkehr. Im Hauptprogramm schützt `Int` die Plätze 1 bis 3, sobald alle
drei ab Platz 1 reserviert sind. Ohne diese Reservierung kann ein Programm
dort rechnen. `Lit 0 7`, `Lit 0 2`, `Opr 0 2`, `Opr 0 15`, `Opr 0 0` gibt
einmal 9 aus. Bei Rücksprungadresse 0 endet es ohne den Verweis in Platz 2 zu verfolgen.

`Cal` schützt sofort drei Plätze ab T+1. T steigt erst mit der Reservierung.
`Opr 0 0` prüft die Verweise und die Fortsetzung, bevor es den aktuellen
Rahmen freigibt. Eine ungültige Fortsetzung eines Aufrufs ergibt Diagnose 99.
Bei handgeschriebenem Code ohne Rahmen führt eine Adresse außerhalb des Programms
mit gültigem Basisverweis zu `RuntimeFault`.

Datenbefehle prüfen Quelle und Ziel. Bei Basis 1 und Versatz 3 trifft
`Sto` den Platz 4. Beginnt dort ein Aufruf, stoppt die VM mit `StackFault`
und einer Diagnose 99. Dasselbe gilt für Laden, Ablegen, Eingabe, Rechnen,
Bedingung und Ausgabe an geschützten Plätzen. P bleibt am Fehler, der Abruf
zählt einmal. B, T, Stapel und Ein-/Ausgabe bleiben gleich, auch mit Protokoll.

`State.Stack` liefert eine neue Kopie aller Plätze, `StackSnapshot` nur bis T.
Die [Übung](../specs/008-vm-numeric-architecture/quickstart.md) zeigt den
internen Test mit der Gleitkommazahl 3,75 über Platz 10. Das normale Programm
nutzt weiter Ganzzahlen. Der Versuch erlaubt nur Übertragung.

A frame is the stack area of a call. Its first three slots hold the enclosing
block base, caller base and return position. In main, protection starts once
`Int` has reserved all three slots from slot 1. Without this reservation the
example above can use low slots for arithmetic and prints 9 once. A zero return
address halts it without following the link in slot 2.

`Cal` immediately protects three slots starting at T+1. T rises on allocation.
`Opr 0 0` checks links and continuation before releasing the current frame.
An invalid call continuation gives diagnostic 99. In unframed code an address
outside the program with a valid base link gives `RuntimeFault`.

Data instructions check source and destination. Base 1 plus offset 3 reaches
slot 4. If a call starts there, `Sto` stops with `StackFault` and one diagnostic
99. This also covers loads, pushes, input, arithmetic, conditions and output
at protected slots. P stays at the fault and the fetch counts once. B, T,
stack and I/O stay unchanged even with tracing.

`State.Stack` returns a fresh full copy. `StackSnapshot` ends at T.
The [exercise](../specs/008-vm-numeric-architecture/quickstart.md) carries
the floating-point value 3.75 through slot 10 in an internal test. Normal
programs still use integers. The test only transfers the value.

## Ressourcenbudget und Optionsgrenzen / Resource Budget and Option Limits

Deutsch: `VirtualMachineOptions` besitzt als letzten, optionalen Parameter
`InstructionBudget` mit dem Standardwert `1_000_000`. Gültig sind ein Budget
größer als null und eine Stackgröße von `3` bis `1_000_000`. Beide VM-Wege
prüfen diese Werte vor Addition, Speicherallokation und Ausführung. Ungültige
Werte erzeugen kontrollierte Diagnosen statt Konfigurations-Exceptions.

Eine erfolgreich ausgewählte Instruktion verbraucht genau eine Budgeteinheit.
Nach genau `N` Instruktionen stoppt die VM vor der Auswahl und vor möglichen
Nebenwirkungen von Instruktion `N+1`. Batch- und Step-Ausführung verwenden
denselben Zählpunkt und dieselben Diagnosecodes. Ein Step-Fehler ist terminal;
wiederholtes `Step()` fügt keine zweite Budgetdiagnose hinzu. Das Budget zählt
Instruktionen. Es verspricht keine maximale Laufzeit und ersetzt keine
Betriebssystem- oder Agentensandbox.

English: `VirtualMachineOptions` adds the optional final parameter
`InstructionBudget`, defaulting to `1_000_000`. A valid budget is greater than
zero, and a valid stack size is from `3` through `1_000_000`. Both VM paths
validate these values before arithmetic, allocation, and execution. Invalid
values produce controlled diagnostics rather than configuration exceptions.

One successfully selected instruction consumes one budget unit. After exactly
`N` instructions, the VM stops before selecting or causing side effects from
instruction `N+1`. Batch and step execution use the same counting point and
diagnostic codes. A step failure is terminal and repeated `Step()` calls do not
duplicate the budget diagnostic. The budget counts instructions; it is not a
wall-clock or operating-system isolation guarantee.
## Hostgrenzen / Host Boundaries

Deutsch: Vor dem ersten Dispatch prüft die VM Programmlänge, jeden Opcode,
lexikalische Ebenen 0 bis 3, die OPR-Allowlist, nichtnegative Stackargumente
sowie Sprung- und Aufrufziele. Vor jedem weiteren Dispatch gilt die Reihenfolge
terminaler Cache, Cancellation, Instruktionsbudget und erst danach Zählung plus
Ausführung. Ein fehlgeschlagener begonnener Dispatch zählt einmal.

*English: Before the first dispatch, the VM validates program length, every
opcode, lexical levels 0 through 3, the OPR allowlist, non-negative stack
arguments, and jump/call targets. Each later boundary checks cached terminal
state, cancellation, and budget before counting and dispatching. A started
dispatch that fails counts once.*
