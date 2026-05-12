param(
    [switch]$NoKill
)

$ErrorActionPreference = "Stop"
$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")

function Import-DotEnv {
    param([string]$FilePath)

    if (-not (Test-Path $FilePath)) { return }

    Get-Content $FilePath | ForEach-Object {
        $line = $_.Trim()
        if ([string]::IsNullOrWhiteSpace($line) -or $line.StartsWith("#")) { return }
        $parts = $line -split "=", 2
        if ($parts.Count -ne 2) { return }
        $key = $parts[0].Trim()
        $value = $parts[1].Trim().Trim('"')
        [Environment]::SetEnvironmentVariable($key, $value, "Process")
    }
}

function New-DevWindow {
    param([string]$Title, [string]$Command)

    $bootstrap = @"
`$Host.UI.RawUI.WindowTitle = '$Title'
Set-Location '$repoRoot'
if (Test-Path '.env') {
    Get-Content '.env' | ForEach-Object {
        `$line = `$_.Trim()
        if ([string]::IsNullOrWhiteSpace(`$line) -or `$line.StartsWith('#')) { return }
        `$parts = `$line -split '=', 2
        if (`$parts.Count -ne 2) { return }
        `$k = `$parts[0].Trim()
        `$v = `$parts[1].Trim().Trim('`"')
        [Environment]::SetEnvironmentVariable(`$k, `$v, 'Process')
    }
}
$Command
"@

    Start-Process powershell -ArgumentList @("-NoExit", "-Command", $bootstrap) | Out-Null
}

if (-not $NoKill) {
    Get-Process Graafikud.Api -ErrorAction SilentlyContinue | Stop-Process -Force
    Get-Process graafikud -ErrorAction SilentlyContinue | Stop-Process -Force
}

Import-DotEnv (Join-Path $repoRoot ".env")

New-DevWindow -Title "Graafikud Backend" -Command "dotnet run --project src\Backend\Graafikud.Api"
New-DevWindow -Title "Graafikud Mobile" -Command "dotnet build src\Frontend\graafikud.csproj -t:Run -f net9.0-android"

Write-Host "Started backend + mobile windows."
