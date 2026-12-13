# TP1-02 · Zustandsmodell / State model

## Sitzung und Rahmen / Session and frames

Eine Sitzung besitzt Programm, Stapel, aktive Rahmen und ganzzahlige Register. P bezeichnet den nächsten Befehl, B die Basis, T die Spitze. Index 0 bleibt frei. Die Plätze 1 bis StackSize tragen eine Rolle. Nur die Aufrufverwaltung setzt oder entfernt die Rolle Steuerplatz.

A session owns the program, stack, active frames and integer registers. P points to the next instruction, B to the base and T to the top. Index 0 stays unused. Slots 1 through StackSize have roles. Only call management may set or clear a control role.

| Übergang / Transition | Regel / Rule |
|---|---|
| Start | P = 0, B = 1, T = 0. Kein Rahmen durch Nullwerte oder drei Daten. / Zeroes or three data values do not establish a frame. |
| Hauptprogramm / Main | Erst wenn die Reservierung durch `Int` die drei Kopfplätze ab 1 umfasst, diese als Rahmen mit Nullverweisen führen. / Mark a zero-linked root only when allocation by `Int` reserves all three header slots from 1. |
| `Cal` | Ziel, statische Kette und drei freie Steuerpositionen prüfen. Ab T+1 sofort äußere Basis, Aufruferbasis und Fortsetzung als Int32 sichern. B = T+1, T bleibt. / Validate target, static chain and three non-overlapping slots. Save enclosing base, caller base and continuation as Int32 at T+1 through T+3 immediately. Set B to T+1, keep T. |
| `Int` im Aufruf / in a call | T innerhalb der Grenze erhöhen, Schutz erhalten. / Raise T within bounds and retain protection. |
| `Opr 0` | Verweise und Fortsetzung prüfen. Nur den obersten Rahmen freigeben, T = alte Basis − 1, B und P wiederherstellen. / Validate links and continuation. Release only the top frame, set T to old base − 1 and restore B and P. |

Die Aufrufliste unterscheidet einen Aufruf bei Basis 1 vom Hauptprogramm. Ohne Rahmen bleibt der historische Halt bei Rücksprung 0 erhalten, auch wenn Platz 2 als Ganzzahl genutzt wurde. Den ungenutzten Verweis dabei nicht verfolgen. Freigegebene Plätze dürfen erneut Daten aufnehmen.

The call list distinguishes a call at base 1 from main. Without a frame, keep the historical halt at return address 0 even if slot 2 held integer data. Do not follow the unused link. Released slots can hold data again.

## Daten und Kopien / Data and copies

Ein unveränderlicher Datenwert enthält genau `Int32` oder den Testwert `double`. Eine Markierung je Platz erlaubt direkte Prüfung auch für äußere Rahmen. Beim Rollenwechsel alten Typ ersetzen. Speicherbedarf wächst linear mit der Stapelgrenze. Bestehende Grenzen für Programm, Stapel und Befehlszahl vor Zuteilung prüfen.

An immutable value holds either an Int32 or the test double. A marker per slot allows direct checks even for outer frames. Replace the old type when roles change. Space grows linearly with stack capacity. Check existing program, stack and instruction limits before allocation.

`VmState` friert P/B/T, nächsten Befehl, Zähler und alle Plätze mit Rolle, Typ und Wert ein. Für jeden sichtbaren Schritt und das Endergebnis einmal kopieren, im Gesamtlauf keine laufenden Kopien veröffentlichen. Jeder Abruf eines Arrays liefert eine eigene Kopie. `VmExecutionResult.StackSnapshot` bleibt bis T gekürzt, `State.Stack` bleibt vollständig.

VmState freezes P/B/T, next instruction, count and every slot with role, type and value. Copy once per visible step and terminal result. Publish no intermediate batch arrays. Each array read returns a separate copy. Keep StackSnapshot compact through T and State.Stack full.
