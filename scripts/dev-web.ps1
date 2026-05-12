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

function Ensure-HttpsDevCert {
    try {
        dotnet dev-certs https --trust | Out-Null
    }
    catch {
        Write-Warning "Could not trust HTTPS development certificate automatically. Run 'dotnet dev-certs https --trust' manually if browser warnings continue."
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

$backendProcessName = "Graafikud.Api"
$backendCommand = "dotnet run --project src\Backend\Graafikud.Api"
$webCommand = $null
$webProcessName = $null

$frontendWebProjectPath = Join-Path $repoRoot "src\Frontend.Web\Frontend.Web.csproj"
$webProjectPath = Join-Path $repoRoot "src\Web\Graafikud.Web\Graafikud.Web.csproj"
$desktopProjectPath = Join-Path $repoRoot "src\Frontend\graafikud.csproj"

if (Test-Path $frontendWebProjectPath) {
    $webProcessName = "Frontend.Web"
    $webCommand = "dotnet run --project src\Frontend.Web\Frontend.Web.csproj"
}
elseif (Test-Path $webProjectPath) {
    $webProcessName = "Graafikud.Web"
    $webCommand = "dotnet run --project src\Web\Graafikud.Web"
}
elseif (Test-Path $desktopProjectPath) {
    # Fallback for branches without web frontend projects.
    $webProcessName = "graafikud"
    $webCommand = "dotnet build src\Frontend\graafikud.csproj -t:Run -f net9.0-windows10.0.19041.0"
}
else {
    throw "Could not find a web frontend or desktop frontend project."
}

if (-not $NoKill) {
    Get-Process $backendProcessName -ErrorAction SilentlyContinue | Stop-Process -Force
    if ($webProcessName) {
        Get-Process $webProcessName -ErrorAction SilentlyContinue | Stop-Process -Force
    }
}

Import-DotEnv (Join-Path $repoRoot ".env")
Ensure-HttpsDevCert

New-DevWindow -Title "Graafikud Backend" -Command $backendCommand
New-DevWindow -Title "Graafikud Web" -Command $webCommand

Write-Host "Started backend + web windows."
