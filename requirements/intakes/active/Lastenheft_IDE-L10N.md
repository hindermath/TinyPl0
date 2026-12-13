<!-- intake-authoring:begin -->
# TP3-18 · Die IDE lokalisieren / Localise the IDE

[Begriffe und Lieferbedingungen / Terms and delivery conditions](../../roadmap.md) · Compiler, VM und IDE / Compiler, VM and IDE

Für Auszubildende ab Jahr 1 genügt eine einfache Rechnung. Der erste Schritt ist die Prüfung der Vorgänger. Die neue Paketgrenze erweitert den bisherigen Prüfumfang.
Voraussetzung für die Umsetzung / Required before implementation: [Dokumentation_EN](../active/Lastenheft_Dokumentation_EN.md).

*First-year learners need only basic arithmetic. Check predecessors first. The new package boundary expands previous checks.*

## Auftrag und Grenzen / Scope and limits

**TP3-18-FR** · Nutze .NET-11-Ressourcen für Menüs, Dialoge und Diagnosen einschließlich Moduswahl. Deutsch bleibt Vorgabe.

*Use .NET 11 resources for menus, dialogs and diagnostics including mode selection. Default to German.*

Ausgenommen sind weitere Arbeiten am Thema „Neue Syntax“. / *Excluded here: New syntax.*

## Übung und Abnahme / Exercise and acceptance

**TP3-18-AC** · Wechsle auf Englisch, öffne einen fehlerhaften Float64-Ausdruck und prüfe stabile Fehlernummer und Fundstelle nach dem Neustart.

*Switch to English, open an invalid Float64 expression and check the same code and position after restart.*

```mermaid
flowchart LR
  P["TP3-17"] --> S["Die IDE lokalisieren / Localise the IDE"]
  S --> T["TP3-18-AC · Vergleich / Check"]
```

Nach den oben genannten Voraussetzungen folgt „Die IDE lokalisieren“. Vergleiche anschließend Soll und Ist in TP3-18-AC und halte Abweichungen offen.

*Once the listed prerequisites hold, complete “Localise the IDE”. Compare expected and actual results in TP3-18-AC and keep differences open.*

## Nachweis / Evidence

**Mac-first · 2026-12-13** — Verbindlich ist macOS auf Apple Silicon mit .NET 11 und C# 15. Rider ist primär, VS Code optional. Windows, WSL2/Ubuntu und Linux sind optionale Kompatibilitätsprüfungen. Fehlende oder fehlgeschlagene Läufe dokumentieren. Sicherheits-, Integritäts- und Lieferkettenprüfungen bleiben unabhängig vom Runner Pflicht.

*Require macOS on Apple Silicon with .NET 11 and C# 15. Prefer Rider. VS Code is optional. Windows, WSL2/Ubuntu and Linux compatibility checks are optional. Report missing or failed runs. Security, integrity and supply-chain checks remain mandatory on any runner.*

Liefere den betroffenen Entwurf, Testfälle und eine zweisprachige Erklärung mit Revision, Eingabe, Soll, Ist und Grenze des Nachweises. Prüfe fehlerhafte Eingaben und Abbruch ohne Datenverlust. Keine privaten Daten in Beispielen oder Protokollen. Nutze den [Prüfrahmen](../../consolidation.md) einschließlich Sicherheits- und Barrierefreiheitsregeln. Das Manifest entscheidet über den Status.

*Deliver the affected design, tests and a bilingual explanation with revision, input, expected and actual results and evidence limits. Check invalid input and cancellation without data loss. Keep private data out of examples and logs. Apply the linked security and accessibility checks. The manifest determines status.*

## Fortgeltende Details / Retained details

**Dokumenttyp:** Spec-Kit Intake / Lastenheft
**Status:** aktiv, noch nicht gestartet
**Historische Grundlage:** `Lastenheft_L10N.001-l10n-backend.md`, Abschnitte 1 bis 3.2
**Scope:** ausschließlich `src/Pl0.Ide`

## 1. Zweck / Purpose

Dieses Lastenheft beschreibt den noch offenen IDE-Anteil der TinyPl0-
Lokalisierung. Die bereits abgeschlossene Lokalisierung von `Pl0.Core`,
`Pl0.Vm` und `Pl0.Cli` bleibt historische Grundlage und wird nicht erneut
implementiert.

*This intake defines the remaining TinyPl0 IDE localization work. The completed
localization of `Pl0.Core`, `Pl0.Vm`, and `Pl0.Cli` remains historical evidence
and is not implemented again.*

## 2. Ausgangslage und Zielbild / Current And Target State

Deutsch und Englisch sind für Backend, VM und CLI bereits über Standard-.NET-
Ressourcen nachgewiesen. Die IDE soll dieselbe Sprachgrenze verwenden:
Deutsch bleibt Standard, Englisch ist die erste zusätzliche Sprache und die
gewählte Sprache ist in den IDE-Einstellungen kontrolliert änderbar.

*German and English are already proven for backend, VM, and CLI through
standard .NET resources. The IDE shall use the same language boundary and
provide a controlled language setting.*

## 3. Scope

- Benutzerseitige Texte, Menüs, Dialoge, Status- und Fehlermeldungen in
  `src/Pl0.Ide`.
- Deutsche Standardressourcen und englische Ressourcen in UTF-8.
- Standardmechanismen von .NET 11 und C# 15 ohne zusätzliche
  Lokalisierungsabhängigkeit.
- Persistenz und Anwendung der IDE-Spracheinstellung.
- Tastatur-, Fokus-, Status- und text-first A11Y-Nachweise für beide Sprachen.
- Tests für Ressourcenabdeckung, Fallback, Umschaltung und fehlende Schlüssel.

## 4. Nicht-Ziele / Non-Goals

- Keine erneute Änderung der abgeschlossenen Core-, VM- oder CLI-Lokalisierung.
- Keine neue dritte Sprache.
- Kein Wechsel des UI-Frameworks und keine allgemeine IDE-Neugestaltung.
- Keine implizite Änderung öffentlicher Compiler- oder VM-Verträge.

## 5. Anforderungen / Requirements

- `IDE-L10N-001`: Alle benutzerseitigen IDE-Texte besitzen stabile
  Ressourcen-IDs.
- `IDE-L10N-002`: Deutsch ist der sichere Standard und Englisch vollständig
  verfügbar.
- `IDE-L10N-003`: Die Spracheinstellung wird validiert; ungültige oder fehlende
  Werte fallen nachvollziehbar auf Deutsch zurück.
- `IDE-L10N-004`: Sprachwechsel beschädigen weder Fokus, Shortcuts,
  Statusmeldungen noch Dialogzustände.
- `IDE-L10N-005`: Fehlende Ressourcen werden durch deterministische Tests
  erkannt.
- `IDE-L10N-006`: Texte bleiben auf CEFR-B2-Niveau verständlich und erfüllen
  anwendbare text-first WCAG-2.2-AA-Grenzen.

## 6. Abhängigkeiten, Risiken und Evidence / Dependencies, Risks And Evidence

Verbindliche Grundlagen sind die Abschnitte 1 bis 3.2 des historischen
L10N-Lastenhefts, die umgesetzten Ressourcenmuster und die aktuelle
Repository-Governance. Risiken sind unvollständige Ressourcenabdeckung,
abgeschnittene Texte, verlorene Fokus-/Shortcut-Signale und unbeabsichtigte
Backend-Regressionen. Evidence umfasst Ressourceninventar, Tests,
Tastatur-/Fokusnachweise und eine klare Abgrenzung zum historischen Feature.

## 7. Akzeptanzkriterien / Acceptance Criteria

- Alle IDE-Texte sind Deutsch und Englisch zugeordnet.
- Ressourcen-, Fallback- und Umschalttests sind grün.
- Fokus, Shortcuts, Statusmeldungen und Dialoge sind in beiden Sprachen
  nachvollziehbar bedienbar.
- Core, VM und CLI bleiben funktional unverändert.
- Dokumentierte Evidence enthält keine offene Scope- oder
  Delivery-Mehrdeutigkeit.

## 8. Annahmen und Ausführungsgrenze / Assumptions And Execution Boundary

Das bestehende .NET-Ressourcenmodell bleibt geeignet. Dieses Lastenheft startet
keinen Spec-Kit-Lauf. Jeder spätere Lauf benötigt eine aktuelle ausdrückliche
Freigabe und darf das archivierte Feature `001-l10n-backend` nicht
reaktivieren.

<!-- intake-authoring:prompts -->
## Getrennte Folgeaufträge / Separate follow-up requests

Spec Kit führt von der Anforderung zur Spezifikation. Wähle erst nach Prüfung der Reihenfolge und eigenem Auftrag eine Alternative. Specify beschreibt das Feature. Autonomous bearbeitet genau dieses Feature lokal.

*Spec Kit turns a requirement into a specification. Check order and obtain a separate request before choosing. Specify describes the feature. Autonomous handles that single feature locally.*

### Specify
<!-- spec-kit-command-id: speckit.specify -->
```text
$speckit-specify Verwende requirements/intakes/active/Lastenheft_IDE-L10N.md und alle zugehörigen Voraussetzungen. Nur Spezifikation. Keine Implementierung, Commits oder Remote-Aktionen.
```

### Autonomous
<!-- spec-kit-command-id: speckit.autonomous -->
```text
$speckit-autonomous Bearbeite genau requirements/intakes/active/Lastenheft_IDE-L10N.md im Modus LocalImplementation unter Beachtung aller Abhängigkeiten und Abnahmeregeln. Keine Veröffentlichung, Remote-Aktion, Umgehung, Geheimnisse oder Folgefeatures.
```
<!-- intake-authoring:end -->
