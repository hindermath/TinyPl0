# TinyPl0 · Freigabe für Registry-Prüfungen / Registry probe authorization

Die TinyPl0-Varianten von `scripts/maintain-agentic-brew-apps.sh` und
`scripts/maintain-agentic-winget-apps.ps1` verlangen eine ausdrückliche
Freigabe für alternative CLI-Registries. Für Bash gilt
`--allow-external-registry-probes` für CLI und npm. PowerShell benötigt
`-AllowExternalRegistryProbes` für npm. Das gilt auch im Prüfmodus und
vor der MSL-Delegation. Die Freigabe hebt weder die Prüfsummen der
Standarddateien noch die im Code zugelassenen Befehle und Argumente auf.

Die lokale Variante von `scripts/tests/test_linux_maintenance_hardening.py`
erteilt diese Freigabe nur für die eigenen temporären Dateien `cli.json`
und `npm.json`. Verweise auf andere Dateien und weitere Registry-Argumente
sind ausgeschlossen. Bei einer erneuten Übernahme aus Level 0 beide Stände
prüfen und die lokalen Vertragsprüfungen erneut ausführen.

The TinyPl0 Bash and PowerShell maintainers require explicit approval for
alternate executable registries. Bash requires
`--allow-external-registry-probes` for CLI and npm. PowerShell requires
`-AllowExternalRegistryProbes` for npm. This also applies in comparison
mode and before MSL delegation. The approval preserves the default file
digests and the code-defined command and argument restrictions.

The local Linux maintenance test helper grants approval only for its own
temporary `cli.json` and `npm.json` fixtures. It rejects links to other
files and registry argument overrides. Check both versions before the next
Level 0 update and repeat the local contract tests.

## SHA-256 für die Testvariante / Test variant SHA-256

- Level 0 · `8c3650c49fd2e205565734786a8aee47df1fce5526c21bf1f680cca58e8cb49e`
- TinyPl0 · `51e6650327020b2aaa7745cec951ce3f415e2948b23e8d3f805c9309251232c9`

```bash
python3 -m unittest scripts.tests.test_registry_probe_authority scripts.tests.test_linux_maintenance_hardening scripts.tests.test_msl_toolchains
```
