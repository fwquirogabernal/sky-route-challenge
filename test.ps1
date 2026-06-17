<#
.SYNOPSIS
    Run the full SkyRoute test suite — backend (.NET) and frontend (Angular) — from one command.

.DESCRIPTION
    Executes `dotnet test` for the backend solution and `ng test` (Vitest, headless) for the
    frontend. Prints a combined summary and exits non-zero if any suite fails.

.PARAMETER Backend
    Run only the backend tests.

.PARAMETER Frontend
    Run only the frontend tests.

.PARAMETER SkipInstall
    Skip the automatic 'npm install' even if node_modules is missing.

.EXAMPLE
    ./test.ps1                # run both suites
    ./test.ps1 -Backend       # backend only
    ./test.ps1 -Frontend      # frontend only
#>
[CmdletBinding()]
param(
    [switch]$Backend,
    [switch]$Frontend,
    [switch]$SkipInstall
)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$solution = Join-Path $root 'backend/SkyRoute.slnx'
$frontendDir = Join-Path $root 'frontend'
$minNode = [version]'22.22.3'

$runBackend = $Backend -or -not ($Backend -or $Frontend)
$runFrontend = $Frontend -or -not ($Backend -or $Frontend)

function Test-Tool([string]$name) {
    if (-not (Get-Command $name -ErrorAction SilentlyContinue)) {
        throw "'$name' was not found on PATH."
    }
}

$results = [ordered]@{}

Write-Host 'SkyRoute test runner' -ForegroundColor Cyan

if ($runBackend) {
    Write-Host ''
    Write-Host '== Backend (.NET) ==' -ForegroundColor Cyan
    Test-Tool 'dotnet'
    & dotnet test $solution --nologo
    $results['Backend'] = ($LASTEXITCODE -eq 0)
}

if ($runFrontend) {
    Write-Host ''
    Write-Host '== Frontend (Angular) ==' -ForegroundColor Cyan
    Test-Tool 'node'
    $nodeRaw = (& node --version).TrimStart('v')
    if ([version]$nodeRaw -lt $minNode) {
        throw "Node $nodeRaw is too old; Angular needs >= $minNode. Run 'nvm use 24' and retry."
    }
    Test-Tool 'npm'

    Push-Location $frontendDir
    try {
        if (-not (Test-Path 'node_modules') -and -not $SkipInstall) {
            Write-Host '  installing frontend dependencies (first run)...' -ForegroundColor Yellow
            & npm install
        }
        & npx ng test --watch=false
        $results['Frontend'] = ($LASTEXITCODE -eq 0)
    }
    finally {
        Pop-Location
    }
}

Write-Host ''
Write-Host 'Summary' -ForegroundColor Cyan
$allPassed = $true
foreach ($key in $results.Keys) {
    $passed = $results[$key]
    if ($passed) {
        Write-Host ("  {0,-9} PASS" -f $key) -ForegroundColor Green
    }
    else {
        Write-Host ("  {0,-9} FAIL" -f $key) -ForegroundColor Red
        $allPassed = $false
    }
}

if (-not $allPassed) {
    Write-Host ''
    Write-Host 'Some tests failed.' -ForegroundColor Red
    exit 1
}

Write-Host ''
Write-Host 'All tests passed.' -ForegroundColor Green
exit 0
