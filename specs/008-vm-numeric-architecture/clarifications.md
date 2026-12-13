# TP1-02 · Klärung der VM-Zugriffe / Clarifying VM access

2026-12-13 · `speckit.clarify` · [Lastenheft / Requirements](../../requirements/intakes/archive/Lastenheft_VM_Numeric_Architecture.008-vm-numeric-architecture.md) · [Spezifikation / Specification](spec.md)

## Entscheidungen / Decisions

1. **Wann beginnt der Schutz? / When does protection start?** (FR-001, FR-005 · AC2, AC4)

   Ein Rahmen ist der Stapelbereich eines Aufrufs. Ab seiner Basis B liegen zwei Verweise und die Rücksprungadresse. Im Hauptprogramm schützt erst die Reservierung dieser drei Plätze durch `Int` die Plätze 1 bis 3. B = 1 oder drei abgelegte Werte allein genügen nicht. Ohne Rahmen bleibt der Test mit 7 + 2 gültig, gibt einmal 9 aus und endet mit `Halted`. Jeder erfolgreiche Aufruf (`Cal`) schützt seine drei Plätze sofort, auch vor `Int`. Die Rückkehr gibt nur die Plätze dieses Aufrufs frei.

   A frame is a call’s stack area. Two links and the return address start at its base B. In main, protection starts when `Int` reserves slots 1 to 3 for this purpose. B = 1 or pushing three values alone is insufficient. Without a frame, the 7 + 2 test still prints 9 once and ends with `Halted`. Each successful call (`Cal`) protects its three slots immediately, even before `Int`. Returning releases only that call’s slots.

2. **Welche Zugriffe zählen? / Which accesses count?** (FR-001 · AC2)

   Nur die Aufrufverwaltung darf Steuerplätze ändern. In Hauptprogramm → A → C jeden der neun Plätze einzeln mit `Run` und `Step` prüfen. Entscheidend ist der berechnete Stapelplatz in jedem aktiven Rahmen, auch bei anderer Basis. Beispiel bei drei Plätzen im Hauptprogramm und A ab Platz 4: Hauptbasis + 3 und A + 0 treffen beide Platz 4. Steuerplätze sind weder Datenquellen noch Datenziele. Das gilt für `Sto`, `Lit`, beide Seiten von `Lod`, Eingabe, Rechenergebnisse und jeden Verbrauch eines Operanden, auch bei zu wenigen Werten.

   Only call management may change control slots. In main → A → C, check each of the nine slots separately with `Run` and `Step`. Check the resolved stack slot against every active frame, even through a different base. With three slots in main and A starting at 4, main base + 3 and A + 0 both reach slot 4. Control slots cannot supply or receive data. This covers `Sto`, `Lit`, both sides of `Lod`, input, arithmetic results and all operand use, even with missing values.

3. **Wann stoppt die VM? / When does the VM stop?** (FR-002 · AC2)

   Der erste verbotene Zugriff beendet den Lauf mit `StackFault` und genau einer Diagnose 99. Das Holen zählt einmal. P zeigt auf den fehlerhaften Befehl. B, Stapelspitze T, Steuerplätze, Daten samt Typ und Ausgabe bleiben gleich. Kein Entfernen, Eingabeabruf oder Speicherprotokoll. Weitere Schritte wiederholen nur das Ergebnis. Bei `Cal 0 2` mit anschließendem `Lit` an Position 2 scheitert bereits `Lit` (P = 2, Zähler = 2). Bei `Int 0 3`, `Lit 0 7`, `Sto 0 2` scheitert `Sto` vor der Protokollausgabe. Einen Ausgabefehler separat an einem gültigen Datenplatz prüfen.

   The first forbidden access ends the run with `StackFault` and one diagnostic 99. Count the fetch once. P points to the faulting instruction. B, stack top T, control slots, typed data and output stay unchanged. No pop, input request or store trace occurs. Later steps only repeat the result. After `Cal 0 2` targeting a `Lit` at index 2, that `Lit` fails (P = 2, count = 2). In `Int 0 3`, `Lit 0 7`, `Sto 0 2`, the store fails before tracing. Test output failure separately with a valid data slot.

4. **Was zeigt der Typversuch? / What does the type test show?** (FR-003, FR-005 · AC1, AC4)

   Nur die gewählte Testschnittstelle liest in C `3.75` als `double` (Gleitkommazahl). In einem Datenplatz speichern, laden und genau einmal mit gleichem Typ und Wert ausgeben. Keine Rechnung damit, Rundung, Adressumwandlung, neue Schreibweise oder Dateiänderung. Bei C → A und A → Hauptprogramm stimmen ganzzahlige Fortsetzung P, B und T mit den vor dem jeweiligen Aufruf notierten Sollwerten überein. Der nächste normale Lauf nutzt wieder `Int32` und das bisherige `IPl0Io`.

   Only explicit test input in C supplies `3.75` as a `double` (floating-point value). Store it in a data slot, reload it and output it once with identical type and value. No arithmetic on it, rounding, address conversion, new syntax or file change. On C → A and A → main, integer continuation P, B and T match the expected values recorded before each call. The next ordinary run uses `Int32` and the existing `IPl0Io` again.

5. **Was bleibt vergleichbar? / What remains comparable?** (FR-004, FR-005 · AC3, AC4)

   Nach Änderung einer ausgelesenen Stapelkopie und einem weiteren Schritt bleiben Register, nächster Befehl, Zähler und typisierter Stapel der alten Aufnahme gleich. Der Folgezustand entspricht dem unberührten Vergleichslauf. Den unveränderten Ganzzahlaufrufer und den rahmenlosen Fall zusätzlich zu allen 41 Katalogfällen prüfen. Übersetzung und Diagnosen für alle vergleichen, Ausgabe und Endzustand für ausführbare Fälle.

   After editing a returned stack copy and stepping again, the saved registers, next instruction, count and typed stack remain unchanged. The next state matches an untouched run. Check the unchanged integer caller and unframed case in addition to all 41 catalog cases. Compare compilation and diagnostics for all, output and final state for runnable cases.

## Phasennachweis / Phase evidence

**Clarify · 1/1 · `564894b5ad994fdbca900b5d5236d51a051f89cd`**\
Vier von vier SHA-256-Prüfsummen stimmen mit dem Laufstatus überein. TP1-01 abgeschlossen, TP1-02 wählbar, Intake-Prüfung ohne Befund. Quellenabgleich und zweite Prüfung gegen FR-001 bis FR-005 und AC1 bis AC4 ergeben keine offenen Fragen. Keine Rückfragen nötig. NIST SSDF und CWE Top 25 gelten für Eingaben, Adressgrenzen und unveränderte Zustände. Weitere Anwendbarkeit gemäß Projektregeln in `spec.md`. Nur Textprüfung. Produkttests hier N/A bis zur nächsten Logikänderung.

All four SHA-256 hashes match the run state. TP1-01 is complete, TP1-02 eligible and intake review has no findings. Source review and a second pass against FR-001 through FR-005 and AC1 through AC4 leave no open questions. No user questions needed. NIST SSDF and CWE Top 25 cover inputs, address bounds and state integrity. Other standards follow the constitution requirements in `spec.md`. Text review only. Product tests are N/A until logic changes.

**Quellen / Sources** · [Rahmen / Frames](../../src/Pl0.Core/Pl0Parser.cs#L281) · [Befehle / Instructions](../../src/Pl0.Vm/VmExecutionSession.cs#L197) · [Zustand / State](../../src/Pl0.Vm/VmState.cs#L43) · [Grenzfälle / Boundary cases](../../tests/Pl0.Tests/VmExecutionBoundaryTests.cs#L105) · [Protokoll / Trace](../../tests/Pl0.Tests/VirtualMachineResourceBoundaryTests.cs#L29)
