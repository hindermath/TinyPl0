# TP1-01 · Prüf- und Zustandsmodell / Evidence and state model

## Deutsch

- **Referenzfall.** `name` ist eindeutig. `folder` verweist auf den PL/0-Quelltext, `group` beschreibt die Fallgruppe. Dialekt, Grenzen und Eingabeverhalten stammen aus dem Katalog. Pro Fall gelten Übersetzungserfolg, Diagnosecodes, Referenz-P-Code und Laufzeitwerte, soweit hinterlegt. Die Liste unten bindet den Umfang. [Katalog](../../tests/data/expected/catalog/cases.json) · [Soll-P-Code](../../tests/data/expected/code/) · [Zuordnung](../../docs/TRACEABILITY_MATRIX.md)
- **Wahl.** Frisch ohne Wahl → Standard. Gültige Wahl → erst nach Bestätigung wirksam. Eine für einen Folgeauftrag vorgesehene gespeicherte Wahl muss sichtbar sein. Zurücksetzen stellt den Standard erst nach Bestätigung her. Ungültige Wahl oder Abbruch erhält wirksame Wahl und bestehende Dateiinhalte. Der Dialogentwurf ist vom bestätigten Zustand getrennt. TP1-01 definiert dafür weder einen neuen Dateityp noch eine Datenmigration.
- **Prüfbeleg.** Je Gate und Fallgruppe Revision, Eingabe- und Vergleichshash, Befehl, Plattform, Exitcode, Eingabe, Soll, Ist und Nachweisgrenze festhalten. Bei Dateischutz den Inhalt vor und nach dem Aufruf vergleichen. Fehlende Pflichtnachweise bleiben offen. Beispielwerte sind synthetisch. JSON-Artefakte verwenden stabile Feldnamen, UTF-8 und LF. Der P-Code-Leser behält das historische Format gemäß Vertrag. [Vertrag](contracts/extension-selection.md)

## English

- **Reference case.** `name` is unique. `folder` locates the PL/0 source and `group` describes the case group. Read the dialect, limits and input behaviour from the catalog. Check compilation result, diagnostics, golden P-code and runtime values wherever specified. The list below fixes the scope.
- **Choice.** A fresh start without a choice uses the default. A valid choice takes effect after confirmation. A future design must show any saved choice. A confirmed reset restores the default. An invalid choice or cancellation preserves the effective choice and existing file contents. The dialog draft is separate from the confirmed state. TP1-01 defines no new file type or data migration.
- **Evidence record.** For each gate and case group, record the revision, input and comparison hash, command, platform, exit code, input, expected and actual results, and limits. Compare file contents before and after the call for file protection checks. Keep missing mandatory evidence open. Use synthetic values. JSON records use stable keys, UTF-8 and LF. The P-code reader retains its historical format.

## Fallinventar / Case inventory

41 Fälle, davon 39 `extended` und zwei `classic`. Die Reihenfolge folgt dem Katalog.

41 cases, with 39 `extended` and two `classic`. The order follows the catalog.

- `feature_const_var_assignment.pl0` · `extended`
- `feature_begin_end_sequence.pl0` · `extended`
- `feature_if_then_relops.pl0` · `extended`
- `feature_while_do.pl0` · `extended`
- `feature_odd_condition.pl0` · `extended`
- `feature_procedure_call_nested_levels.pl0` · `extended`
- `feature_unary_minus_precedence.pl0` · `extended`
- `feature_parentheses.pl0` · `extended`
- `feature_input_qstmt.pl0` · `extended`
- `feature_output_bangstmt.pl0` · `extended`
- `feature_io_roundtrip_q_bang.pl0` · `extended`
- `error_undeclared_identifier.pl0` · `extended`
- `error_assign_to_const.pl0` · `extended`
- `error_missing_then.pl0` · `extended`
- `error_missing_do.pl0` · `extended`
- `error_bad_factor.pl0` · `extended`
- `error_qstmt_non_variable.pl0` · `extended`
- `error_bangstmt_missing_expression.pl0` · `extended`
- `compat_relop_brackets.pl0` · `extended`
- `compat_store_trace_output.pl0` · `extended`
- `dialect_classic_reject_qstmt.pl0` · `classic`
- `dialect_classic_reject_bangstmt.pl0` · `classic`
- `dialect_extended_accept_qstmt.pl0` · `extended`
- `dialect_extended_accept_bangstmt.pl0` · `extended`
- `limit_identifier_max_length_ok.pl0` · `extended`
- `limit_identifier_too_long.pl0` · `extended`
- `limit_number_max_digits_ok.pl0` · `extended`
- `limit_number_too_long.pl0` · `extended`
- `limit_amax_exceeded.pl0` · `extended`
- `limit_levmax_exceeded.pl0` · `extended`
- `limit_cxmax_exceeded.pl0` · `extended`
- `limit_txmax_exceeded.pl0` · `extended`
- `error_duplicate_identifier_same_scope.pl0` · `extended`
- `error_call_non_procedure.pl0` · `extended`
- `error_missing_end.pl0` · `extended`
- `error_missing_period.pl0` · `extended`
- `error_multiple_errors_recovery.pl0` · `extended`
- `runtime_division_by_zero.pl0` · `extended`
- `io_input_negative_and_whitespace.pl0` · `extended`
- `io_input_non_integer.pl0` · `extended`
- `io_input_eof_before_value.pl0` · `extended`
