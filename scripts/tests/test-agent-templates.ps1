#Requires -Version 7
# Nur künstliche Beispiele verwenden. / Use synthetic examples only.
[CmdletBinding()]
param([string]$RepositoryRoot = (Split-Path (Split-Path $PSScriptRoot)))
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path $RepositoryRoot).ProviderPath
$approved = Get-Content -LiteralPath "$root/scripts/config/agent-template-paths.txt"
$prompt = '.codex/prompts/speckit.plan.md'
$fixture = [IO.Directory]::CreateTempSubdirectory('template check ').FullName

function Assert-AgentIndex([string]$Directory) {
    $paths = git -C $Directory ls-files -- .codex
    if ($LASTEXITCODE) { throw 'Git index unavailable' }
    foreach ($path in $paths) {
        if ($path -cnotlike '.codex/prompts/*.md' -or $approved -cnotcontains $path) {
            throw 'Unexpected tracked Codex file'
        }
    }
}

function Assert-Scan([string]$Expected, [string]$Folder = '.codex') {
    foreach ($shell in 'bash','pwsh') {
        $output = if ($shell -eq 'bash') {
            & bash "$root/scripts/scan-agent-secrets.sh" --fail-on-high $fixture
        } else {
            & pwsh -NoProfile -File "$root/scripts/scan-agent-secrets.ps1" -FailOnHigh -WorkspaceRoot $fixture
        }
        $code = $LASTEXITCODE
        $expectedExit = if ($Expected -eq 'high') { 2 } else { 0 }
        if ($code -ne $expectedExit -or ($output -join "`n") -notmatch "(?m)^$Expected\s+\| $([regex]::Escape($Folder)) \|" -or
            ($output -join "`n").Contains('SYNTHETIC_VALUE')) {
            throw "$shell expected $Expected for $Folder and exit $expectedExit, got exit $code"
        }
    }
}

try {
    Assert-AgentIndex $root
    if (@($approved | Where-Object { $_ -clike '.codex/*' }).Count -ne 9) { throw 'Expected nine reviewed prompts' }
    git init -q $fixture
    if ($LASTEXITCODE) { throw 'Fixture init failed' }
    Copy-Item "$root/.gitignore" $fixture
    [void][IO.Directory]::CreateDirectory("$fixture/.codex/prompts")
    Set-Content "$fixture/$prompt" 'Example'
    git -C $fixture add -- $prompt
    if ($LASTEXITCODE) { throw 'Approved prompt ignored' }
    Assert-Scan ok
    Set-Content "$fixture/AGENTS.md" 'Example'
    Assert-Scan ok 'AGENTS.md'
    Set-Content "$fixture/.codex/prompts/speckit.unknown.md" 'Example'
    Assert-Scan low
    Set-Content "$fixture/.codex/prompts/speckit.unknown.md" ('pass' + 'word=SYNTHETIC_VALUE')
    Assert-Scan high
    Set-Content "$fixture/.codex/prompts/speckit.unknown.md" 'Example'
    Set-Content "$fixture/.codex/config.toml" 'Example'
    Assert-Scan medium
    Remove-Item "$fixture/.codex/config.toml"
    Set-Content "$fixture/.codex/history.jsonl" '{}'
    Assert-Scan medium
    Set-Content "$fixture/.codex/auth.json" '{}'
    Assert-Scan high
    Remove-Item "$fixture/.codex/auth.json"
    # Ein erlaubter Pfad darf einen Treffer nie verdecken. / Paths cannot mask content.
    Set-Content "$fixture/$prompt" ('pass' + 'word=SYNTHETIC_VALUE')
    Assert-Scan high
    Set-Content "$fixture/$prompt" 'Example'
    Set-Content "$fixture/AGENTS.md" ('pass' + 'word=SYNTHETIC_VALUE')
    Assert-Scan high 'AGENTS.md'
    foreach ($file in 'auth.json','history.jsonl','state_5.sqlite','sessions/test.jsonl','prompts/private.md') {
        git -C $fixture check-ignore -q -- ".codex/$file"
        if ($LASTEXITCODE) { throw "Missing ignore rule for $file" }
    }
    git -C $fixture add -f -- .codex/history.jsonl
    if ($LASTEXITCODE) { throw 'Forced index fixture failed' }
    try { Assert-AgentIndex $fixture; throw 'Runtime data accepted' }
    catch { if ($_.Exception.Message -ne 'Unexpected tracked Codex file') { throw } }
    'PASS: Agentenvorlagen und Git-Index / Agent templates and Git index'
} finally {
    Remove-Item -LiteralPath $fixture -Recurse -Force
}
