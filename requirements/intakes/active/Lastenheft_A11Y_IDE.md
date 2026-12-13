<!-- intake-authoring:begin -->
# TP3-19 · Die IDE ohne Maus bedienen / Use the IDE without a mouse

[Begriffe und Lieferbedingungen / Terms and delivery conditions](../../roadmap.md) · Compiler, VM und IDE / Compiler, VM and IDE

Für Auszubildende ab Jahr 1 genügt eine einfache Rechnung. Der erste Schritt ist die Prüfung der Vorgänger. Die neue Paketgrenze erweitert den bisherigen Prüfumfang.
Voraussetzung für die Umsetzung / Required before implementation: [IDE-L10N](../active/Lastenheft_IDE-L10N.md).

*First-year learners need only basic arithmetic. Check predecessors first. The new package boundary expands previous checks.*

## Auftrag und Grenzen / Scope and limits

**TP3-19-FR** · Prüfe Terminal.Gui 2.6.0 mit Tastatur, VoiceOver und Textausgabe. Modus, Fokus und Fehler müssen ohne Farbe verständlich sein.

*Check Terminal.Gui 2.6.0 with keyboard, VoiceOver and text output. Expose mode, focus and errors without relying on colour.*

Ausgenommen sind weitere Arbeiten am Thema „Neues UI-Framework“. / *Excluded here: Changing UI framework.*

## Übung und Abnahme / Exercise and acceptance

**TP3-19-AC** · Wähle Float64, kompiliere einen Fehler und kehre zur markierten Zeile zurück. Protokolliere Fokusfolge und vorgelesene Meldung.

*Select Float64, compile a failing example and return to the marked line. Record focus order and spoken message.*

```mermaid
flowchart LR
  P["TP3-18"] --> S["Die IDE ohne Maus bedienen / Use the IDE without a mouse"]
  S --> T["TP3-19-AC · Vergleich / Check"]
```

Nach den oben genannten Voraussetzungen folgt „Die IDE ohne Maus bedienen“. Vergleiche anschließend Soll und Ist in TP3-19-AC und halte Abweichungen offen.

*Once the listed prerequisites hold, complete “Use the IDE without a mouse”. Compare expected and actual results in TP3-19-AC and keep differences open.*

## Nachweis / Evidence

**Mac-first · 2026-12-13** — Verbindlich ist macOS auf Apple Silicon mit .NET 11 und C# 15. Rider ist primär, VS Code optional. Windows, WSL2/Ubuntu und Linux sind optionale Kompatibilitätsprüfungen. Fehlende oder fehlgeschlagene Läufe dokumentieren. Sicherheits-, Integritäts- und Lieferkettenprüfungen bleiben unabhängig vom Runner Pflicht.

*Require macOS on Apple Silicon with .NET 11 and C# 15. Prefer Rider. VS Code is optional. Windows, WSL2/Ubuntu and Linux compatibility checks are optional. Report missing or failed runs. Security, integrity and supply-chain checks remain mandatory on any runner.*

Liefere den betroffenen Entwurf, Testfälle und eine zweisprachige Erklärung mit Revision, Eingabe, Soll, Ist und Grenze des Nachweises. Prüfe fehlerhafte Eingaben und Abbruch ohne Datenverlust. Keine privaten Daten in Beispielen oder Protokollen. Nutze den [Prüfrahmen](../../consolidation.md) einschließlich Sicherheits- und Barrierefreiheitsregeln. Das Manifest entscheidet über den Status.

*Deliver the affected design, tests and a bilingual explanation with revision, input, expected and actual results and evidence limits. Check invalid input and cancellation without data loss. Keep private data out of examples and logs. Apply the linked security and accessibility checks. The manifest determines status.*

## Fortgeltende Details / Retained details

**Erstellt:** 2026-03-31
Reihenfolge gemäß Serienmanifest. / Follow manifest order.
**Grundlage:** `docs/tui-a11y-assessment.md` im RiderProjects-Workspace

---

## Ausgangslage

Die TinyPl0 IDE nutzt **Terminal.Gui 2.6.0** (instanzbasiertes Lifecycle-Modell).
Sie ist vollständig per Tastatur navigierbar. Screen-Reader (NVDA, VoiceOver, Orca)
können den sichtbaren Terminal-Text lesen, erkennen aber keine semantischen UI-Rollen
(Button, Dialog, Menü). Keyboard-Shortcuts sind in Menü-Einträgen sichtbar, fehlen
jedoch als persistente Legende im Sichtbereich während der Arbeit.

Weiterhin gibt es Feedback, das ausschließlich visuell (Farbe, Fokus-Highlight) ohne
begleitenden Text vermittelt wird. Das verstößt gegen das Projektprinzip
`Programmierung #include<everyone>`.

---

## Anforderungen

### R-A11Y-IDE-01: StatusBar mit vollständiger Shortcut-Legende

Die IDE muss eine `Terminal.Gui StatusBar`-Leiste mit den wichtigsten
Tastenkombinationen im unteren Bildschirmbereich dauerhaft anzeigen.
Die Leiste muss kontextabhängig aktualisiert werden (Editor-Fokus,
P-Code-Fenster-Fokus, Debug-Modus).

Mindestinhalt in jeder Ansicht:

| Kontext | Mindest-Shortcuts |
|---------|------------------|
| Editor aktiv | F1 Hilfe, Strg+S Speichern, Strg+O Öffnen, F5 Kompilieren, F9 Ausführen |
| Kompilierung aktiv | Esc Abbrechen |
| Debug-Modus | F7 Schritt, F8 Weiter, F4 Haltepunkt, Esc Beenden |
| P-Code-Ansicht | Strg+W Schließen |

### R-A11Y-IDE-02: Text-Bestätigung nach jeder Aktion

Nach jeder benutzerinitierten Aktion (Speichern, Öffnen, Kompilieren, Ausführen,
Konfigurationsänderung) muss eine Statusmeldung in der Statuszeile oder im
Ausgabefenster als **sichtbarer Text** erscheinen — zusätzlich zu jedem Dialog.
Screen-Reader lesen sichtbaren Text; reine Farb- oder Fokusänderungen reichen nicht.

Beispiele:
- Speichern → `„Datei gespeichert: <Dateiname.pl0>"`
- Kompilierung erfolgreich → `„Kompilierung erfolgreich. <N> Byte P-Code."`
- Kompilierung mit Fehlern → `„Fehler: <Meldung> in Zeile <N>"`

### R-A11Y-IDE-03: Fehlermeldungen auch als Text im Ausgabefenster

Compiler-Fehlermeldungen und Laufzeitfehler müssen immer sowohl als
`MessageBox.ErrorQuery` (Dialog) **als auch** als Textzeile im Ausgabefenster
erscheinen. Ein Nutzer, der Dialoge per Screen-Reader nicht vollständig erfasst,
kann so die Fehler nachlesen.

### R-A11Y-IDE-04: Farbkontrast und High-Contrast-Modus

Alle genutzten `ColorScheme`-Definitionen in Terminal.Gui müssen einen
Mindest-Kontrast von **4,5:1** (WCAG 2.2 AA, Normaltext) einhalten.
Ein optionaler High-Contrast-Modus (z. B. schwarzer Hintergrund, weißer Text,
gelbe Akzente) soll als konfigurierbare Option eingeführt werden.
Konfiguration: über den bestehenden Einstellungsdialog (`PF-IDE-013` ff.).

### R-A11Y-IDE-05: Tastaturnavigation ohne Maus vollständig möglich

Die gesamte IDE muss ohne Mausinteraktion nutzbar sein.
Alle Dialoge, Menüs, Fenster und Eingabefelder müssen per Tab/Shift+Tab,
Pfeiltasten und Enter vollständig erreichbar und bedienbar sein.
Dies ist zu verifizieren: kein Steuerelement darf den Fokus via Tab
nicht erreichen (außer bewusst tabstopp-freien Statuselementen).

### R-A11Y-IDE-06: A11Y-Tests für Dokumentations-HTML (Playwright+axe)

Die mit `docfx` generierte Dokumentation der TinyPl0 IDE muss durch
automatisierte Playwright-Tests mit `@axe-core/playwright` auf
WCAG 2.2 AA-Konformität geprüft werden — analog zu TuiVision (`tests/web-a11y/`).
Zusätzlich: Sichtbarkeitscheck mit `lynx` als Text-Browser-Validierung.
Diese Tests sind in die CI/CD-Pipeline (`ci.yml`) zu integrieren.

### R-A11Y-IDE-07: Prozessbasierte Keyboard-Integrationstests (optional, mittelfristig)

Als ergänzender Ansatz (kein Pflichtziel dieses Lastenhefte-Zyklus, aber
vorzusehen) sollen Integrationstests entwickelt werden, die die IDE als
Prozess starten, Tastatureingaben über stdin simulieren und die stdout-Ausgabe
auf erwartete Textmuster prüfen. Diese Tests verifizieren die Keyboard-Navigation
maschinenlesbar ohne einen Screen-Reader zu benötigen.

---

## Nicht im Scope

- Vollständige Screen-Reader-Semantik (erfordert UI-Automation-Integration,
  die Terminal.Gui nicht anbietet)
- Sprachausgabe direkt aus der IDE
- Mausunterstützung als primärer Eingabekanal
- Änderungen am Compiler-Kern oder VM

---

## Akzeptanzkriterien

| ID | Kriterium |
|----|-----------|
| AK-A11Y-IDE-01 | StatusBar zeigt kontextabhängige Shortcut-Legende in allen Hauptansichten |
| AK-A11Y-IDE-02 | Jede Aktion (Speichern, Kompilieren, Ausführen) erzeugt sichtbaren Statustext |
| AK-A11Y-IDE-03 | Fehlermeldungen erscheinen sowohl im Dialog als auch im Ausgabefenster |
| AK-A11Y-IDE-04 | Alle Farbschemata erreichen WCAG 2.2 AA Kontrast (4,5:1) |
| AK-A11Y-IDE-05 | Vollständige Tab-Navigation durch alle Steuerelemente per Keyboard-Test verifiziert |
| AK-A11Y-IDE-06 | Playwright+axe-Tests für DocFX-HTML liefern keine serious/critical Violations |
| AK-A11Y-IDE-07 | lynx kann die generierte Dokumentationsstartseite vollständig als Text darstellen |

---

## Beispiel: Agentic-AI-Dialog (Platzhalter für spätere Durchführung)

Dieser Abschnitt wird während der Umsetzung dieses Lastenhefte mit Agentic-AI
plus Spec-Kit/SDD befüllt — analog zum didaktischen Dialog in `Lastenheft_IDE.md`.
Jeder Umsetzungsschritt wird mit Commit-URL und Zeitstempel dokumentiert.

---

## Hinweis für Lernende

**Deutsch:** Barrierefreiheit in Terminal-Anwendungen bedeutet vor allem:
Alle Informationen als lesbaren Text ausgeben, Tastaturnavigation lückenlos
sicherstellen und Dokumentation maschinenlesbar halten. Das ist nicht schwer —
es muss nur von Anfang an mitgedacht werden.

**English:** Accessibility in terminal applications primarily means: output all
information as readable text, ensure complete keyboard navigation, and keep
documentation machine-readable. It is not hard — it just needs to be part of
the design from the beginning.

---

*Provide a shortcut legend, text confirmation, error output, high contrast and complete keyboard navigation. Test HTML with Playwright and axe. Additional process-level keyboard tests remain optional.*

<!-- intake-authoring:prompts -->
## Getrennte Folgeaufträge / Separate follow-up requests

Spec Kit führt von der Anforderung zur Spezifikation. Wähle erst nach Prüfung der Reihenfolge und eigenem Auftrag eine Alternative. Specify beschreibt das Feature. Autonomous bearbeitet genau dieses Feature lokal.

*Spec Kit turns a requirement into a specification. Check order and obtain a separate request before choosing. Specify describes the feature. Autonomous handles that single feature locally.*

### Specify
<!-- spec-kit-command-id: speckit.specify -->
```text
$speckit-specify Verwende requirements/intakes/active/Lastenheft_A11Y_IDE.md und alle zugehörigen Voraussetzungen. Nur Spezifikation. Keine Implementierung, Commits oder Remote-Aktionen.
```

### Autonomous
<!-- spec-kit-command-id: speckit.autonomous -->
```text
$speckit-autonomous Bearbeite genau requirements/intakes/active/Lastenheft_A11Y_IDE.md im Modus LocalImplementation unter Beachtung aller Abhängigkeiten und Abnahmeregeln. Keine Veröffentlichung, Remote-Aktion, Umgehung, Geheimnisse oder Folgefeatures.
```
<!-- intake-authoring:end -->
