#Requires -Version 7
<#
.SYNOPSIS
    Prüft Agentenvorlagen und versionierte Dateien. / Check agent templates and tracked files.
.DESCRIPTION
    Prüft Agentenpfade einschließlich lokaler Dateien und zusätzlich versionierte Dateien.
    Checks agent paths including local files, plus Git-tracked files.
    See docs/man/scan-agent-secrets.1.md.
    Kann manuell oder als Bestandteil eines CI-Checks aufgerufen werden.

    Verwendung:
        pwsh scripts/scan-agent-secrets.ps1
        pwsh scripts/scan-agent-secrets.ps1 -FailOnHigh
        pwsh scripts/scan-agent-secrets.ps1 -Verbose
    Use -FailOnHigh to block high findings with exit 2.
.PARAMETER FailOnHigh
    Beendet das Skript mit Exit-Code 2, wenn HIGH-Befunde vorliegen (für CI / pre-push).
    Exit with code 2 on high findings.
.PARAMETER WorkspaceRoot
    Wurzelverzeichnis des Repositories. Standard: Verzeichnis dieses Skripts/../
    Repository root. Defaults to the parent of the script directory.
#>
[CmdletBinding()]
param(
    [switch] $FailOnHigh,
    [string] $WorkspaceRoot = ''
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

# --- Konfiguration / Configuration ---------------------------------------------------

$SecretNamePatterns = @(
    'auth\.json',
    '^\.env(\.[^.]+)?$',
    '.*(secret|credential|creds).*\.(json|yaml|yml|xml|ini|cfg|conf|toml)$',
    '.*id_rsa.*',
    '\.(pem|key|p12|pfx)$'
)

$AllowedSecretNamePatterns = @(
    '^\.env\.(example|sample|template|dist)$'
)

$SecretContentPatterns = @(
    'id_token\s*[:=]',
    'access_token\s*[:=]',
    'refresh_token\s*[:=]',
    'api[_-]?key\s*[:=]',
    'client[_-]?secret\s*[:=]',
    'password\s*=',
    'authorization:\s*bearer',
    'bearer\s+[A-Za-z0-9\-._~+/]+=*',
    'sk-[A-Za-z0-9]{20,}',
    'ghp_[A-Za-z0-9]{20,}',
    'github_pat_[A-Za-z0-9_]{20,}',
    'AIza[0-9A-Za-z_-]{20,}',
    'AKIA[0-9A-Z]{16}',
    '-----BEGIN (RSA|OPENSSH|EC|DSA) PRIVATE KEY-----'
)

# --- Repository-Root ermitteln -------------------------------------------------------

$root = if ($WorkspaceRoot) {
    Resolve-Path $WorkspaceRoot
} else {
    Resolve-Path (Join-Path $PSScriptRoot '..')
}
$rootPath = $root.ProviderPath

Write-Verbose "Repository-Root: $rootPath"

# --- gitleaks: aktuelle Git-Aenderungen pruefen -------------------------------------

function Invoke-GitleaksWorktreeScan {
    param([string]$RepositoryRoot)

    $gitleaks = Get-Command gitleaks -ErrorAction SilentlyContinue
    if (-not $gitleaks) {
        Write-Host 'INFO  gitleaks nicht gefunden; Regex-Fallback bleibt aktiv.' -ForegroundColor Yellow
        return $false
    }

    & git -C $RepositoryRoot rev-parse --is-inside-work-tree *> $null
    if ($LASTEXITCODE -ne 0) {
        Write-Host 'INFO  gitleaks übersprungen; WorkspaceRoot ist kein Git-Repository.' -ForegroundColor Yellow
        return $false
    }

    & gitleaks git --redact --no-banner --no-color --log-level warn --exit-code 2 --pre-commit $RepositoryRoot
    if ($LASTEXITCODE -eq 0) {
        Write-Host 'OK    gitleaks: Keine Secrets im aktuellen Git-Diff gefunden.' -ForegroundColor Green
        return $false
    }

    Write-Host 'HIGH  gitleaks: Mögliche Secrets im aktuellen Git-Diff oder Scan-Fehler.' -ForegroundColor Red
    return $true
}

$gitleaksFoundHigh = Invoke-GitleaksWorktreeScan -RepositoryRoot $rootPath

$agentNameRegex = '(^|/)(auth\.json|\.env(\..*)?|[^/]*(secret|credential|creds)[^/]*|[^/]*id_rsa[^/]*|[^/]*\.(pem|key|p12|pfx))$'
$agentContentRegex = '(id_token|access_token|refresh_token|api[_-]?key|client[_-]?secret|password|authorization:|bearer|sk-[A-Za-z0-9]{20,}|ghp_[A-Za-z0-9]{20,}|github_pat_[A-Za-z0-9_]{20,}|AIza[0-9A-Za-z_-]{20,}|AKIA[0-9A-Z]{16}|-----BEGIN (RSA|OPENSSH|EC|DSA) PRIVATE KEY-----)'
$localPattern = '(/memory/|/memories/|/sessions/|/shell_snapshots/|/logs?/|/(config\.toml|settings(\.local)?\.json|history\.jsonl|state_[0-9]+\.sqlite(-shm|-wal)?|models_cache\.json)$|\.log$)'
function Get-AgentTemplateRisk {
    [CmdletBinding()]
    param([IO.FileSystemInfo]$Item, [string]$Root, [string[]]$Approved)

    # Nur exakte Pfade freigeben. Inhalte immer prüfen.
    # Approve only exact paths. Always check contents.
    if ($Item.Attributes -band [IO.FileAttributes]::ReparsePoint) { return 'high' }
    $risk = 'ok'
    $entries = if ($Item.PSIsContainer) {
        Get-ChildItem -LiteralPath $Item.FullName -Recurse -Force
    } else { $Item }
    $seen = $false
    foreach ($entry in $entries) {
        if ($entry.Attributes -band [IO.FileAttributes]::ReparsePoint) { return 'high' }
        if ($entry.PSIsContainer) { continue }
        $seen = $true
        $relative = [IO.Path]::GetRelativePath($Root, $entry.FullName).Replace([IO.Path]::DirectorySeparatorChar, '/')
        if ($relative -match $agentNameRegex -or $relative -match '[\r\n]') { return 'high' }
        if (Select-String -LiteralPath $entry.FullName -Pattern $agentContentRegex -Quiet) { return 'high' }
        if ($relative -match $localPattern) { $risk = 'medium' }
        elseif ($risk -eq 'ok' -and $Approved -cnotcontains $relative) { $risk = 'low' }
    }
    if (!$seen) { return 'low' }
    return $risk
}

function Get-AgentScanTargets {
    param([IO.DirectoryInfo]$Directory)
    foreach ($entry in Get-ChildItem -LiteralPath $Directory.FullName -Force) {
        if ($entry.Name -in '.git','bin','obj','node_modules','_site','TestResults') { continue }
        if ($entry.Name -in '.claude','.codex','.agents','.gemini','.junie','.opencode','AGENTS.md','CLAUDE.md','GEMINI.md' -or
            ($Directory.Name -eq '.github' -and $entry.Name -in 'agents','prompts','copilot-instructions.md')) {
            $entry
        } elseif ($entry.PSIsContainer -and !($entry.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
            Get-AgentScanTargets $entry
        }
    }
}

$policy = Get-Content -LiteralPath "$PSScriptRoot/config/agent-template-paths.txt"
if (!$policy) { throw 'Missing template policy' }
$agentHigh = $false
foreach ($item in Get-AgentScanTargets (Get-Item -LiteralPath $rootPath -Force)) {
    $relative = [IO.Path]::GetRelativePath($rootPath, $item.FullName).Replace([IO.Path]::DirectorySeparatorChar, '/')
    $risk = Get-AgentTemplateRisk -Item $item -Root $rootPath -Approved $policy
    if ($risk -eq 'high') { $agentHigh = $true }
    if ($risk -eq 'ok') { $risk = 'OK' }
    Write-Host ("{0,-6} | {1} | Agentenprüfung / Agent check" -f $risk,$relative)
}

# --- Nur git-getrackte Dateien laden -------------------------------------------------

$trackedRelative = & git -C $rootPath ls-files
if (-not $trackedRelative) {
    Write-Host 'Keine git-getrackten Dateien gefunden. Scan übersprungen.' -ForegroundColor Yellow
    if ($FailOnHigh -and ($agentHigh -or $gitleaksFoundHigh)) { exit 2 }
    exit 0
}

$trackedFiles = @($trackedRelative | ForEach-Object { Join-Path $rootPath $_ })
Write-Verbose "$($trackedFiles.Count) getrackte Datei(en) werden geprüft."

# --- Scan: Dateinamen ----------------------------------------------------------------

$nameHits = $trackedFiles | Where-Object {
    $relative = [IO.Path]::GetRelativePath($rootPath, $_)
    if ($relative.Replace([IO.Path]::DirectorySeparatorChar, '/') -like '.github/workflows/*') {
        return $false
    }
    $name = Split-Path $_ -Leaf
    if ($AllowedSecretNamePatterns | Where-Object { $name -match $_ }) {
        return $false
    }
    $SecretNamePatterns | Where-Object { $name -match $_ }
}

# --- Scan: Dateiinhalte (Select-String) ----------------------------------------------

# Nur geprüfte Beispielzeilen am Originalpfad. Die Agentenprüfung oben
# kennt keine Ausnahmen. / Only reviewed example lines at their exact path.
# The separate agent scan above never consults this list.
$examples = Get-Content -LiteralPath "$PSScriptRoot/config/reviewed-example-lines.txt"
$contentHits = foreach ($file in $trackedFiles) {
    if (!(Test-Path -LiteralPath $file -PathType Leaf)) { continue }
    $relative = [IO.Path]::GetRelativePath($rootPath, $file).Replace([IO.Path]::DirectorySeparatorChar, '/')
    if ((Get-Item -LiteralPath $file -Force).Attributes -band [IO.FileAttributes]::ReparsePoint) { continue }
    foreach ($hit in Select-String -LiteralPath $file -Pattern $SecretContentPatterns) {
        $bytes = [Text.Encoding]::UTF8.GetBytes($hit.Line)
        $sha = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes)).ToLowerInvariant()
        if ($examples -cnotcontains "$sha $relative") {
            $file
            break
        }
    }
}

# --- Ergebnis ausgeben ---------------------------------------------------------------

$foundHigh = $agentHigh -or $gitleaksFoundHigh

if ($nameHits) {
    $foundHigh = $true
    Write-Host 'HIGH  Secret-ähnliche Dateinamen:' -ForegroundColor Red
    $nameHits | ForEach-Object { Write-Host "      $_" -ForegroundColor Red }
}

if ($contentHits) {
    $foundHigh = $true
    Write-Host 'HIGH  Secret-Muster im Dateiinhalt:' -ForegroundColor Red
    $contentHits | ForEach-Object { Write-Host "      $_" -ForegroundColor Red }
}

if (-not $foundHigh) {
    Write-Host 'OK    Keine Secrets in git-getrackten Dateien gefunden.' -ForegroundColor Green
}

# --- Exit-Code für CI / pre-push -----------------------------------------------------

if ($FailOnHigh -and $foundHigh) {
    Write-Host ''
    Write-Host '╔══════════════════════════════════════════════════════════════╗' -ForegroundColor Red
    Write-Host '║  PUSH ABGEBROCHEN: Mögliche Secrets in getrackten Dateien!  ║' -ForegroundColor Red
    Write-Host '║  Bitte die markierten Dateien bereinigen und erneut pushen.  ║' -ForegroundColor Red
    Write-Host '╚══════════════════════════════════════════════════════════════╝' -ForegroundColor Red
    exit 2
}
