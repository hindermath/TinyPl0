# TP1-03 · P-Code lesen / Reading P-code

## Quellprüfung / Source review

Stand 2026-12-13 · WCAG 2.2 AA · [Anleitung](../VM_INSTRUCTION_SET.md),
[Übungen](../../specs/009-pcode-format-extensions/quickstart.md) und
[Prüfdatei](../../tests/a11y/docfx-a11y.spec.mjs).

Die Anleitung gliedert die vier Wege mit Überschriften. Sie erklärt die
erwarteten Ausgaben vor Ort und nennt Fehler mit Code und Byte ab null.
Die Tabelle hat Spaltenüberschriften. Die Information bleibt ohne Farbe
oder Zeigegerät lesbar (1.3.1, 1.4.1, 2.4.6, 3.3.1). Beide Sprachfassungen
stehen zusammen, Deutsch zuerst. Der Quellabgleich umfasst die Links,
XML-Typen und beide Listen für Anleitung, Übungen und sechs API-Seiten.

The guide uses headings for the four paths. It explains expected output
and identifies errors by code and zero-based byte. The table has column
headers. Reading does not depend on colour or a pointer. German appears
before English. The source review covers links, XML types and both lists
for the guide, exercises and six API pages.

## Offene Prüfung der Ausgabe / Pending output review

Der Koordinator erzeugt mit `docfx docfx.json` die Seiten in `_site`.
Mit `MANAGE_DOCS_SERVER=1` prüft `npm run test:docs:a11y` per Playwright
und axe alle Seiten der Liste sowie per lynx die Textfolge. Erwartet
werden null gemeldete Verstöße und lesbare Begriffe wie `PC_REF`, `46`,
`SaveV1` und `LoadV1`. Zusätzlich per Tastatur zum Inhalt springen,
Fokus prüfen und mit VoiceOver Sprache, Überschriften, Tabellenbezüge und
Fehlerort vorlesen (2.1.1, 2.4.1, 2.4.7, 2.4.11, 3.1.1, 3.1.2).
Ergebnis und Grenzen im [Nachweis](../../specs/009-pcode-format-extensions/evidence.md)
ergänzen. Keine Aussage über die Konformität der erzeugten Seiten.

The coordinator builds the site and runs the commands above. Expect zero
reported axe violations and readable terms in lynx. Also use the keyboard
to skip to content and verify visible, unobscured focus. Check language,
headings, table relationships and error location with VoiceOver. Record
outcomes and limits in the evidence. Rendered conformance remains open.

## Messung am 13.12.2026 / Results on 2026-12-13

15 von 15 Playwright-Tests bestanden. Zusätzlich zeigten Quickstart, Anleitung und
alle sechs neuen API-Seiten sichtbaren Fokus nach Tab, eine Seitensprache,
Hauptinhalt, Überschriften und Text in lynx. axe meldete dort keine Verstöße.
Die zugängliche Tabellenzeile zum letzten Lit enthält PC_REF und 46 zusammen.
VoiceOver war nicht aktiv. Die akustische Prüfung und der Sprachwechsel
innerhalb von Absätzen bleiben offen. Das Ergebnis gilt für den geprüften Umfang.

15 of 15 Playwright tests passed. The walkthrough, guide and six new API pages
also exposed visible keyboard focus after Tab, a page language, main content,
headings and lynx text. axe reported no violations on those pages. The accessible
row for the last Lit combines PC_REF with 46. VoiceOver was inactive. Speech
output and language switching inside paragraphs remain unverified. These results
apply only to the checks performed.
