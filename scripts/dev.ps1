param(
    [switch]$NoKill,
    [switch]$BackendOnly,
    [switch]$FrontendOnly
)

$ErrorActionPreference = "Stop"

if ($BackendOnly -and $FrontendOnly) {
    throw "Use either -BackendOnly or -FrontendOnly, not both."
}

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")

function Import-DotEnv {
    param([string]$FilePath)

    if (-not (Test-Path $FilePath)) {
        return
    }

    Get-Content $FilePath | ForEach-Object {
        $line = $_.Trim()
        if ([string]::IsNullOrWhiteSpace($line) -or $line.StartsWith("#")) {
            return
        }

        $parts = $line -split "=", 2
        if ($parts.Count -ne 2) {
            return
        }

        $key = $parts[0].Trim()
        $value = $parts[1].Trim().Trim('"')
        if (-not [string]::IsNullOrWhiteSpace($key)) {
            [Environment]::SetEnvironmentVariable($key, $value, "Process")
        }
    }
}

function Stop-ExistingProcesses {
    $names = @("Graafikud.Api", "graafikud")
    foreach ($name in $names) {
        Get-Process -Name $name -ErrorAction SilentlyContinue | Stop-Process -Force
    }
}

function New-DevWindow {
    param(
        [string]$Title,
        [string]$Command
    )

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
    Stop-ExistingProcesses
}

Import-DotEnv (Join-Path $repoRoot ".env")

if (-not $FrontendOnly) {
    New-DevWindow -Title "Graafikud Backend" -Command "dotnet run --project src\Backend\Graafikud.Api"
}

if (-not $BackendOnly) {
    New-DevWindow -Title "Graafikud Frontend" -Command "dotnet build src\Frontend\graafikud.csproj -t:Run -f net9.0-windows10.0.19041.0"
}

Write-Host "Started development windows."
