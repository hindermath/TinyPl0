<!-- intake-authoring:begin -->
# TP5-31 · Sicherheitsanforderungen zuordnen / Map security requirements

[Begriffe und Lieferbedingungen / Terms and delivery conditions](../../roadmap.md) · Compiler, VM und IDE / Compiler, VM and IDE

Für Auszubildende ab Jahr 1 genügt eine einfache Rechnung. Der erste Schritt ist die Prüfung der Vorgänger. Die neue Paketgrenze erweitert den bisherigen Prüfumfang.
Voraussetzung für die Umsetzung / Required before implementation: [CLR_Assembly](../active/Lastenheft_CLR_Assembly.md).

*First-year learners need only basic arithmetic. Check predecessors first. The new package boundary expands previous checks.*

## Auftrag und Grenzen / Scope and limits

**TP5-31-FR** · Ordne Richtlinie und Checklisten je Paket, Loader und Ausführungsgrenze konkreten Nachweisen zu.

*Map policy and checklists to evidence for each package, loader and execution limit.*

Ausgenommen sind weitere Arbeiten am Thema „Automatische Freigabe“. / *Excluded here: Automatic approval.*

## Übung und Abnahme / Exercise and acceptance

**TP5-31-AC** · Verfolge eine beschädigte Datei bis zur Diagnose. Jede Lücke erhält Eigentümer und Wiedervorlage.

*Trace a malformed file to its diagnostic. Assign an owner and review trigger to each gap.*

```mermaid
flowchart LR
  P["TP5-30"] --> S["Sicherheitsanforderungen zuordnen / Map security requirements"]
  S --> T["TP5-31-AC · Vergleich / Check"]
```

Nach den oben genannten Voraussetzungen folgt „Sicherheitsanforderungen zuordnen“. Vergleiche anschließend Soll und Ist in TP5-31-AC und halte Abweichungen offen.

*Once the listed prerequisites hold, complete “Map security requirements”. Compare expected and actual results in TP5-31-AC and keep differences open.*

## Nachweis / Evidence

**Mac-first · 2026-12-13** — Verbindlich ist macOS auf Apple Silicon mit .NET 11 und C# 15. Rider ist primär, VS Code optional. Windows, WSL2/Ubuntu und Linux sind optionale Kompatibilitätsprüfungen. Fehlende oder fehlgeschlagene Läufe dokumentieren. Sicherheits-, Integritäts- und Lieferkettenprüfungen bleiben unabhängig vom Runner Pflicht.

*Require macOS on Apple Silicon with .NET 11 and C# 15. Prefer Rider. VS Code is optional. Windows, WSL2/Ubuntu and Linux compatibility checks are optional. Report missing or failed runs. Security, integrity and supply-chain checks remain mandatory on any runner.*

Liefere den betroffenen Entwurf, Testfälle und eine zweisprachige Erklärung mit Revision, Eingabe, Soll, Ist und Grenze des Nachweises. Prüfe fehlerhafte Eingaben und Abbruch ohne Datenverlust. Keine privaten Daten in Beispielen oder Protokollen. Nutze den [Prüfrahmen](../../consolidation.md) einschließlich Sicherheits- und Barrierefreiheitsregeln. Das Manifest entscheidet über den Status.

*Deliver the affected design, tests and a bilingual explanation with revision, input, expected and actual results and evidence limits. Check invalid input and cancellation without data loss. Keep private data out of examples and logs. Apply the linked security and accessibility checks. The manifest determines status.*

## Fortgeltende Details / Retained details

**Repository:** TinyPl0
**Dokumenttyp:** Spec-Kit Intake / Lastenheft
**Status:** vorbereitet fuer separaten RL-SE-/CL-Selbstpruefungslauf
**Stand:** 2026-06-29

## 1. Zweck

Dieses Lastenheft beschreibt einen spaeteren Spec-Kit-Prueflauf gegen die
generische Secure-Development-Basis. Ziel ist nicht sofortige Haertung, sondern
eine nachvollziehbare Selbstpruefung, ob TinyPl0 die Anforderungen aus
Richtlinie Sichere Entwicklung, Checklisten, Sammelband, mitgeltenden
Dokumenten und Governance-Presets behandelt, begruendet oder als offen markiert.

Das Lastenheft startet keinen Spec-Kit-Lauf und erzeugt keine
projektspezifischen `docs/security/`-Nachweise. Diese entstehen erst im spaeter
bewusst gestarteten Lauf.

## 2. Ausgangslage

TinyPl0 ist ein Repository in der Level-1-/Level-2-Arbeitsstruktur.
Sichere Entwicklung ist fuer heutige, geopolitisch angespannte
Softwareentwicklung ein Muss. Deshalb wird die Selbstpruefung unabhaengig davon
vorbereitet, ob die Primaersprache als Memory-Safe Language (MSL) erkannt wird.

MSL-Status bleibt ein Pruefpunkt. Er ersetzt aber keine Pruefung von APIs,
I/O, Authentifizierung, Autorisierung, Kryptografie, Logging,
Abhaengigkeiten, Build-/Release-Pfaden oder agentischer Entwicklung.

## 3. Pruefgrundlagen

Der spaetere Spec-Kit-Lauf muss mindestens diese Grundlagen beruecksichtigen:

- `docs/secure-development/Richtlinie_Sichere-Entwicklung.md`
- `docs/secure-development/Checklistensammelband_Sichere-Entwicklung.md`
- `docs/secure-development/checklisten/CL_01_*.md` bis `CL_12_*.md`
- `docs/secure-development/mitgeltende-dokumente/`
- `docs/secure-development/mitgeltende-dokumente/Verzahnung_Richtlinie_Checklisten_Spec-Kit-Presets.md`
- `constitution.md` und `.specify/memory/constitution.md`, soweit vorhanden
- installierte Governance-Presets, soweit sie Projekt-Policy sind
- vorhandene Spec-Kit-Artefakte, `docs/security/`, Tests, CI und Review-Notizen

## 4. Zielbild des spaeteren Prueflaufs

Der spaetere Lauf erzeugt eine Evidenz- und Anwendbarkeitsmatrix. Jeder
relevante Pruefpunkt erhaelt einen Status:

- `Applicable`: gilt fuer TinyPl0 und braucht Evidenz oder Umsetzung.
- `AlreadySatisfied`: ist im aktuellen Stand bereits nachweisbar erfuellt.
- `N/A`: gilt fuer diesen Lauf nicht und braucht eine kurze Begruendung.
- `Open`: gilt, ist aber noch nicht ausreichend geklaert oder belegt.
- `FollowUp`: fachlich relevant, aber bewusst ausserhalb dieses Laufs.

Jeder Pruefpunkt braucht mindestens Begruendung, Evidenzpfad oder Open-Markierung,
Owner, Follow-up und Re-Evaluation-Trigger.

## 5. Scope

Im spaeteren Prueflauf werden insbesondere behandelt:

- Standards-Anwendbarkeit, MSL-Status und sprachspezifische Secure-Coding-Regeln
- Eingabevalidierung, Trust Boundaries, Fehlerbehandlung und sichere Ausgabe
- Authentifizierung, Autorisierung, Rollen, Secrets und Konfiguration
- Datei-, Netzwerk-, Datenbank-, UI-, CLI-, API- oder Prozessgrenzen
- Dependency-, Supply-Chain-, SBOM-, AI-SBOM-, VEX- und SLSA-Punkte
- BSI C3A/C5, NIS2, CRA, EU AI Act und DORA nur bei fachlicher Anwendbarkeit
- A11Y/WCAG 2.2 AA, DE-first/EN-second, CEFR B2 und didaktische Kommentare
- Sandbox, agentische Entwicklung, Toolchain und Spec-Kit-Governance

## 6. Abgrenzung

- Keine automatische Haertung des Repositorys.
- Kein Sammellauf ueber mehrere Repositories.
- Keine Feature-Branch-Erzeugung durch dieses Lastenheft.
- Keine erfundene formale Freigabe, kein QISMS-/Audit-Claim ohne Evidenz.
- Keine Repo-Sichtbarkeit, Branch-Protection, Secrets, Provider oder Modelle konfigurieren.
- Keine echte Kundendaten, produktiven Tokens oder privaten Pfade dokumentieren.

## 7. Mindestanforderungen an den spaeteren Spec-Kit-Lauf

1. Aktuellen Repository-Stand lesen und bereits erledigte Punkte nicht neu umsetzen.
2. Die Verzahnungsdatei zuerst nutzen, um Richtlinie, CLs, Presets und Evidenzpfade zuzuordnen.
3. Alle relevanten Pruefpunkte als `Applicable`, `AlreadySatisfied`, `N/A`, `Open` oder `FollowUp` klassifizieren.
4. Fuer `Applicable` und `AlreadySatisfied` konkrete Evidenzpfade benennen.
5. Fuer `N/A` und `FollowUp` kurze technische oder fachliche Begruendung erfassen.
6. Fuer `Open` Owner, Follow-up, Prioritaet, Risiko und Re-Evaluation-Trigger festhalten.
7. Positive Aussagen zur Einhaltung nur mit konkreter Evidenz treffen.
8. Human-only-Punkte sichtbar abgrenzen und nicht als erledigt behaupten.
9. Ergebnis als auditfaehige, fuer Auszubildende verstaendliche Markdown-Dokumentation ablegen.

## 8. Erwartete Ergebnisartefakte

| Artefakt | Erwartung |
|---|---|
| Spec-Kit `spec.md` | Ziel, Scope, Nicht-Ziele, Pruefgrundlagen und Statuslogik dokumentiert |
| Spec-Kit `plan.md` | Pruefstrategie, Evidenzpfade, Standards und Presets nachvollziehbar |
| Spec-Kit `tasks.md` | Konkrete Pruef-, Dokumentations- und Follow-up-Aufgaben ableitbar |
| Evidenzmatrix | `Applicable`, `AlreadySatisfied`, `N/A`, `Open`, `FollowUp` mit Begruendung |
| `docs/security/` | Projektspezifische Nachweise oder begruendete N/A-/Open-Eintraege |
| Abschlussnotiz | Ergebnis, offene Risiken, Restrisiken und Re-Evaluation-Trigger |

## 9. Akzeptanzkriterien

- Alle relevanten Punkte aus Richtlinie, Sammelband, CL_01 bis CL_12 und mitgeltenden Dokumenten sind sichtbar behandelt.
- Kein relevanter Governance-Preset-Pruefpunkt wurde stillschweigend ausgelassen.
- Jeder ausgelassene Punkt ist als `N/A` oder `FollowUp` begruendet.
- Jeder offene Punkt ist als `Open` mit Owner, Folgeaktion und Re-Evaluation-Trigger dokumentiert.
- Jede positive Aussage verweist auf konkrete Evidenz.
- Das Projekt bleibt nach der Pruefung baubar, testbar und fuer Lernende nachvollziehbar.

<!-- intake-authoring:prompts -->
## Getrennte Folgeaufträge / Separate follow-up requests

Spec Kit führt von der Anforderung zur Spezifikation. Wähle erst nach Prüfung der Reihenfolge und eigenem Auftrag eine Alternative. Specify beschreibt das Feature. Autonomous bearbeitet genau dieses Feature lokal.

*Spec Kit turns a requirement into a specification. Check order and obtain a separate request before choosing. Specify describes the feature. Autonomous handles that single feature locally.*

### Specify
<!-- spec-kit-command-id: speckit.specify -->
```text
$speckit-specify Verwende requirements/intakes/active/Lastenheft_RL-SE-Checklist-Selbstpruefung.md und alle zugehörigen Voraussetzungen. Nur Spezifikation. Keine Implementierung, Commits oder Remote-Aktionen.
```

### Autonomous
<!-- spec-kit-command-id: speckit.autonomous -->
```text
$speckit-autonomous Bearbeite genau requirements/intakes/active/Lastenheft_RL-SE-Checklist-Selbstpruefung.md im Modus LocalImplementation unter Beachtung aller Abhängigkeiten und Abnahmeregeln. Keine Veröffentlichung, Remote-Aktion, Umgehung, Geheimnisse oder Folgefeatures.
```
<!-- intake-authoring:end -->
