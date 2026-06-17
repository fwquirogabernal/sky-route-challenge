<#
.SYNOPSIS
    Single entry point to run the SkyRoute stack (backend API + Angular frontend) locally.

.DESCRIPTION
    Launches the .NET API (http://localhost:5080) and the Angular dev server
    (http://localhost:4200), each in its own console window. Runs pre-flight checks
    (dotnet, node version) and installs frontend deps on first run. Press Ctrl+C in this
    window to shut both down.

.PARAMETER Backend
    Run only the backend.

.PARAMETER Frontend
    Run only the frontend.

.PARAMETER SkipInstall
    Skip the automatic 'npm install' even if node_modules is missing.

.EXAMPLE
    ./run.ps1                 # run both
    ./run.ps1 -Backend        # API only
    ./run.ps1 -Frontend       # frontend only
#>
[CmdletBinding()]
param(
    [switch]$Backend,
    [switch]$Frontend,
    [switch]$SkipInstall
)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$backendDir = Join-Path $root 'backend'
$frontendDir = Join-Path $root 'frontend'
$apiProject = 'src/SkyRoute.Api'
$minNode = [version]'22.22.3'

# Default: run both when no specific switch was passed.
$runBackend = $Backend -or -not ($Backend -or $Frontend)
$runFrontend = $Frontend -or -not ($Backend -or $Frontend)

function Test-Tool([string]$name) {
    if (-not (Get-Command $name -ErrorAction SilentlyContinue)) {
        throw "'$name' was not found on PATH. Please install it before running."
    }
}

function Assert-NodeVersion {
    Test-Tool 'node'
    $raw = (& node --version).TrimStart('v')
    if ([version]$raw -lt $minNode) {
        $msg = "Node $raw is too old; Angular CLI needs >= $minNode."
        if (Get-Command nvm -ErrorAction SilentlyContinue) {
            $msg = $msg + " A Node version manager (nvm) is installed - run 'nvm use 24' and retry."
        }
        throw $msg
    }
    Write-Host "  node $raw OK" -ForegroundColor DarkGray
}

function Start-DevService([string]$title, [string]$workingDir, [string]$command) {
    Write-Host "  starting $title..." -ForegroundColor DarkGray
    # Single-quoted literal keeps $host intact; the title is interpolated separately.
    $inner = '$host.UI.RawUI.WindowTitle = ' + "'$title'; " + $command
    $argList = @('-NoExit', '-NoProfile', '-Command', $inner)
    return Start-Process -FilePath 'powershell' -WorkingDirectory $workingDir -ArgumentList $argList -PassThru
}

function Stop-Tree([int]$processId) {
    # taskkill /T kills the whole child tree (dotnet, node, ng, ...).
    taskkill /PID $processId /T /F *> $null
}

$processes = @()

Write-Host 'SkyRoute launcher' -ForegroundColor Cyan
Write-Host 'Pre-flight checks...' -ForegroundColor Cyan

try {
    if ($runBackend) {
        Test-Tool 'dotnet'
        Write-Host '  dotnet OK' -ForegroundColor DarkGray
    }

    if ($runFrontend) {
        Assert-NodeVersion
        Test-Tool 'npm'
        if (-not (Test-Path (Join-Path $frontendDir 'node_modules')) -and -not $SkipInstall) {
            Write-Host '  installing frontend dependencies (first run)...' -ForegroundColor Yellow
            Push-Location $frontendDir
            try { & npm install } finally { Pop-Location }
        }
    }

    Write-Host ''
    if ($runBackend) {
        $processes += Start-DevService 'SkyRoute API' $backendDir "dotnet run --project $apiProject"
    }
    if ($runFrontend) {
        $processes += Start-DevService 'SkyRoute Web' $frontendDir 'npm start'
    }

    Write-Host ''
    Write-Host 'Running:' -ForegroundColor Green
    if ($runBackend)  { Write-Host '  API : http://localhost:5080  (OpenAPI: /openapi/v1.json)' }
    if ($runFrontend) { Write-Host '  Web : http://localhost:4200' }
    Write-Host ''
    Write-Host 'Press Ctrl+C here to stop everything.' -ForegroundColor Cyan

    # Block until the user interrupts or a service exits; the finally block tears services down.
    while ($true) {
        foreach ($p in $processes) {
            if ($p.HasExited) {
                Write-Host "A service exited (PID $($p.Id), code $($p.ExitCode)). Shutting down." -ForegroundColor Yellow
                return
            }
        }
        Start-Sleep -Milliseconds 500
    }
}
finally {
    if ($processes.Count -gt 0) {
        Write-Host ''
        Write-Host 'Stopping services...' -ForegroundColor Cyan
        foreach ($p in $processes) {
            if (-not $p.HasExited) { Stop-Tree $p.Id }
        }
    }
}
