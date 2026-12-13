<!-- intake-authoring:begin -->
# TP3-17 · Zwischen Sprachfassungen wechseln / Switch languages

[Begriffe und Lieferbedingungen / Terms and delivery conditions](../../roadmap.md) · Compiler, VM und IDE / Compiler, VM and IDE

Für Auszubildende ab Jahr 1 genügt eine einfache Rechnung. Der erste Schritt ist die Prüfung der Vorgänger. Die neue Paketgrenze erweitert den bisherigen Prüfumfang.
Voraussetzung für die Umsetzung / Required before implementation: [Quellcode_Doku](../active/Lastenheft_Quellcode_Doku.md).

*First-year learners need only basic arithmetic. Check predecessors first. The new package boundary expands previous checks.*

## Auftrag und Grenzen / Scope and limits

**TP3-17-FR** · Führe die API der drei Pakete, die Zahlenprofile und CLI-Beispiele in beiden Sprachen nach. Verlinke jeweils die entsprechende Seite.

*Cover all three APIs, numeric profiles and CLI examples in both languages. Link equivalent pages.*

Ausgenommen sind weitere Arbeiten am Thema „Übersetzung von Programmtext“. / *Excluded here: Translating code.*

## Übung und Abnahme / Exercise and acceptance

**TP3-17-AC** · Wechsle vom Float64-Beispiel zur englischen Fassung und zurück. Seitensprache, Fokus, Code und Ergebnis stimmen überein.

*Switch from the Float64 example to English and back. Verify language, focus, code and result.*

```mermaid
flowchart LR
  P["TP3-16"] --> S["Zwischen Sprachfassungen wechseln / Switch languages"]
  S --> T["TP3-17-AC · Vergleich / Check"]
```

Nach den oben genannten Voraussetzungen folgt „Zwischen Sprachfassungen wechseln“. Vergleiche anschließend Soll und Ist in TP3-17-AC und halte Abweichungen offen.

*Once the listed prerequisites hold, complete “Switch languages”. Compare expected and actual results in TP3-17-AC and keep differences open.*

## Nachweis / Evidence

**Mac-first · 2026-12-13** — Verbindlich ist macOS auf Apple Silicon mit .NET 11 und C# 15. Rider ist primär, VS Code optional. Windows, WSL2/Ubuntu und Linux sind optionale Kompatibilitätsprüfungen. Fehlende oder fehlgeschlagene Läufe dokumentieren. Sicherheits-, Integritäts- und Lieferkettenprüfungen bleiben unabhängig vom Runner Pflicht.

*Require macOS on Apple Silicon with .NET 11 and C# 15. Prefer Rider. VS Code is optional. Windows, WSL2/Ubuntu and Linux compatibility checks are optional. Report missing or failed runs. Security, integrity and supply-chain checks remain mandatory on any runner.*

Liefere den betroffenen Entwurf, Testfälle und eine zweisprachige Erklärung mit Revision, Eingabe, Soll, Ist und Grenze des Nachweises. Prüfe fehlerhafte Eingaben und Abbruch ohne Datenverlust. Keine privaten Daten in Beispielen oder Protokollen. Nutze den [Prüfrahmen](../../consolidation.md) einschließlich Sicherheits- und Barrierefreiheitsregeln. Das Manifest entscheidet über den Status.

*Deliver the affected design, tests and a bilingual explanation with revision, input, expected and actual results and evidence limits. Check invalid input and cancellation without data loss. Keep private data out of examples and logs. Apply the linked security and accessibility checks. The manifest determines status.*

## Fortgeltende Details / Retained details

## Dokumentationswebseite soll auch in Englischer Sprache verfügbar sein

Die gesamte Projektdokumentation, die mit docfx generiert wird, muss sowohl in deutscher als auch in englischer Sprache bereitgestellt werden.

### Anforderungen
- **Sprachumschaltung**: Die Webseite muss eine Option bieten, um zwischen Deutsch und Englisch zu wechseln.
- **Inhaltsübersetzung**: Alle technischen Beschreibungen, API-Referenzen und Anleitungen müssen übersetzt vorliegen.
- **Konfiguration**: Die docfx-Konfiguration (`docfx.json`) ist so zu erweitern, dass sie lokalisierte Builds unterstützt.

---

*Publish complete technical descriptions, API references and tutorials in German and English using localised DocFX builds and a language switch.*

<!-- intake-authoring:prompts -->
## Getrennte Folgeaufträge / Separate follow-up requests

Spec Kit führt von der Anforderung zur Spezifikation. Wähle erst nach Prüfung der Reihenfolge und eigenem Auftrag eine Alternative. Specify beschreibt das Feature. Autonomous bearbeitet genau dieses Feature lokal.

*Spec Kit turns a requirement into a specification. Check order and obtain a separate request before choosing. Specify describes the feature. Autonomous handles that single feature locally.*

### Specify
<!-- spec-kit-command-id: speckit.specify -->
```text
$speckit-specify Verwende requirements/intakes/active/Lastenheft_Dokumentation_EN.md und alle zugehörigen Voraussetzungen. Nur Spezifikation. Keine Implementierung, Commits oder Remote-Aktionen.
```

### Autonomous
<!-- spec-kit-command-id: speckit.autonomous -->
```text
$speckit-autonomous Bearbeite genau requirements/intakes/active/Lastenheft_Dokumentation_EN.md im Modus LocalImplementation unter Beachtung aller Abhängigkeiten und Abnahmeregeln. Keine Veröffentlichung, Remote-Aktion, Umgehung, Geheimnisse oder Folgefeatures.
```
<!-- intake-authoring:end -->
