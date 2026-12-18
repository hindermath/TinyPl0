import json
import pathlib
import shutil
import subprocess
import tempfile
import unittest


REPOSITORY = pathlib.Path(__file__).parents[2]


class RegistryProbeAuthorityTests(unittest.TestCase):
    def test_bash_rejects_alternate_executable_registry_without_authority(self) -> None:
        with tempfile.TemporaryDirectory() as temporary:
            registry = pathlib.Path(temporary) / "npm-tools.json"
            registry.write_text(json.dumps({"tools": []}), encoding="utf-8")

            result = subprocess.run(
                [
                    "bash",
                    str(REPOSITORY / "scripts/maintain-agentic-brew-apps.sh"),
                    "--compare-only",
                    "--npm-agent-registry",
                    str(registry),
                ],
                cwd=REPOSITORY,
                capture_output=True,
                text=True,
                check=False,
            )

            self.assertEqual(2, result.returncode)
            self.assertIn("--allow-external-registry-probes", result.stderr)

    @unittest.skipUnless(shutil.which("pwsh"), "PowerShell 7 is required.")
    def test_powershell_rejects_alternate_executable_registry_without_authority(self) -> None:
        with tempfile.TemporaryDirectory() as temporary:
            registry = pathlib.Path(temporary) / "npm-tools.json"
            registry.write_text(json.dumps({"tools": []}), encoding="utf-8")

            result = subprocess.run(
                [
                    "pwsh",
                    "-NoProfile",
                    "-File",
                    str(REPOSITORY / "scripts/maintain-agentic-winget-apps.ps1"),
                    "-CompareOnly",
                    "-NpmAgentRegistry",
                    str(registry),
                ],
                cwd=REPOSITORY,
                capture_output=True,
                text=True,
                check=False,
            )

            self.assertNotEqual(0, result.returncode)
            self.assertIn("AllowExternalRegistryProbes", result.stderr)


    @unittest.skipUnless(shutil.which("pwsh"), "PowerShell 7 is required.")
    def test_msl_delegation_enforces_opt_in_and_reviewed_default_hashes(self) -> None:
        # A local stub proves that no driver runs until both checks pass.
        with tempfile.TemporaryDirectory() as temporary:
            root = pathlib.Path(temporary)
            scripts = root / "scripts"
            for name in ("maintain-agentic-brew-apps.sh", "maintain-agentic-winget-apps.ps1",
                         "lib/windows-maintenance-hardening.psm1",
                         "config/required-cli-tools-registry.json", "config/npm-agent-cli-registry.json"):
                (scripts / name).parent.mkdir(parents=True, exist_ok=True)
                shutil.copyfile(REPOSITORY / "scripts" / name, scripts / name)
            alternate = root / "fixture.json"
            alternate.write_text('{"tools": []}', encoding="utf-8")
            (scripts / "lib/invoke-msl-toolchains.ps1").write_text(
                "Write-Output 'fixture-driver-ran'; exit 0\n", encoding="utf-8")
            commands = [
                (["bash", str(scripts / "maintain-agentic-brew-apps.sh"), "--msl-only", "--compare-only"],
                 "--npm-agent-registry", "--allow-external-registry-probes"),
                (["pwsh", "-NoProfile", "-File", str(scripts / "maintain-agentic-winget-apps.ps1"),
                  "-MslOnly", "-CompareOnly"], "-NpmAgentRegistry", "-AllowExternalRegistryProbes"),
            ]
            commands.append((commands[0][0], "--cli-registry", commands[0][2]))
            for command, option, consent in commands:
                with self.subTest(option=option):
                    args = command + [option, str(alternate)]
                    denied = subprocess.run(args, cwd=root, capture_output=True, text=True, timeout=15)
                    self.assertNotEqual(0, denied.returncode)
                    self.assertIn(consent, denied.stderr)
                    self.assertNotIn("fixture-driver-ran", denied.stdout)
                    granted = subprocess.run(args + [consent], cwd=root, capture_output=True, text=True, timeout=15)
                    self.assertEqual(0, granted.returncode, granted.stderr)
                    self.assertIn("fixture-driver-ran", granted.stdout)
            for leaf in ("required-cli-tools-registry.json", "npm-agent-cli-registry.json"):
                default = scripts / "config" / leaf
                original = default.read_bytes()
                default.write_bytes(original + b"\n")
                for command, _, consent in commands[:2]:
                    with self.subTest(registry=leaf, shell=command[0]):
                        blocked = subprocess.run(command + [consent], cwd=root, capture_output=True, text=True, timeout=15)
                        self.assertNotEqual(0, blocked.returncode)
                        self.assertNotIn("fixture-driver-ran", blocked.stdout)
                default.write_bytes(original)


if __name__ == "__main__":
    unittest.main()
