# S-ADR 0004 · P-Code sicher ersetzen / Replace P-code safely

TP1-03 · 2026-12-13 · Umgesetzt / Implemented

Der Aufrufer wählt einen eigenen lokalen Ordner und reguläre Dateien.
Der Inhalt gilt als fremd. Gemäß NIST SSDF und CWE Top 25 prüfen wir vor
variabler Speicheranforderung Kennung, Version, Modell und beide Anzahlen.
Dann folgen Feldrollen, Ziele, Typen und Dateiende. Ein Fehler gibt nur
Code und Ort zurück. Der [Entwurf](../../architecture/adr/0005-pcode-format.md)
trennt die Prüfung von der Ausführung.

Direktes Überschreiben könnte bei Abbruch alte Daten zerstören. Daher erst
die unveränderliche Kopie prüfen, eine zufällig benannte Nachbardatei exklusiv
anlegen, schreiben, Puffer leeren und schließen. Vor dem atomaren Umbenennen
Abbruch prüfen. Danach gilt Erfolg. Bei Fehler nur die selbst angelegte Datei
aufräumen. Ein blockiertes Löschen kann sie zurücklassen. Das Verfahren setzt
ein lokales Dateisystem mit atomarem Umbenennen und einen geschützten Ordner
voraus. Es sichert weder konkurrierende Autoren noch Stromausfall ab.
[Prüfungen](../security-quality-scenarios.md) bei Änderungen wiederholen.

The caller selects a private local directory and regular files. Treat content
as untrusted. Under NIST SSDF and CWE Top 25, check signature, version, model
and both counts before variable allocation. Check roles, targets, tags and
exact end next. Errors return only code and location. Validation is separate
from execution.

Direct writes could destroy previous data on cancellation. Validate the
snapshot first. Create an exclusive random sibling, write, flush and close.
Check cancellation before atomic rename. Success is final after rename.
On failure clean up only the owned file. Denied deletion can leave it behind.
Use a protected directory and a local file system supporting atomic rename.
Concurrent writers and power loss remain risks. Repeat the linked tests on change.
