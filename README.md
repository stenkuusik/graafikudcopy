# Graafikud

## Overview

This repo is structured as a MAUI Blazor Hybrid frontend with an ASP.NET Core REST API backend.

## Structure

- `src/Frontend/` � .NET MAUI Blazor Hybrid app (UI)
- `src/Backend/Graafikud.Api/` � ASP.NET Core Web API (REST backend)
- `scripts/` � local development launch scripts

## Running locally

    - Connect to Forticlient VPN Taltech to access database

1. Restore and build:

```powershell
dotnet restore
dotnet build graafikud.sln
```

2. Launch backend + web:

```powershell
.\scripts\dev-web.ps1
```

3. Launch backend + phone app (Android):

```powershell
.\scripts\dev-mobile.ps1
```

## Launch scripts

- `scripts/dev-web.ps1`
- Starts backend and web in separate PowerShell windows.
- On branches with `src/Web/Graafikud.Web`, it runs that web project.
- Otherwise, it falls back to Windows MAUI frontend launch.
- `scripts/dev-mobile.ps1`
- Starts backend and Android MAUI frontend in separate PowerShell windows.
- Both scripts load environment variables from `.env`.
- Pass `-NoKill` to skip terminating existing `Graafikud.Api`/frontend processes.

## Manual commands (optional)

If you prefer not to use scripts:

```powershell
dotnet run --project src/Backend/Graafikud.Api
dotnet build src/Frontend/graafikud.csproj -t:Run -f net9.0-windows10.0.19041.0
dotnet build src/Frontend/graafikud.csproj -t:Run -f net9.0-android
```
test change

owner@graafikud.test / Test1234!@#$