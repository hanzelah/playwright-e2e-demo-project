# =============================================================================
# EPEX SPOT Market Data Scraper - Test Runner Script
# AUTHOR: Muhd Hanzelah Zameer Khan
# =============================================================================
# This script builds the project, installs Playwright browsers, and runs tests.
#
# USAGE:
#   .\RunTests.ps1              # Run all tests
#   .\RunTests.ps1 -Verbose     # Run with detailed output
#
# TO CHANGE BROWSER OR HEADLESS MODE:
#   Edit Configuration/BrowserSettings.cs before running
# =============================================================================

[CmdletBinding()]
param(
    [switch]$InstallBrowsers,
    [switch]$SkipBuild
)

$ErrorActionPreference = "Stop"

# Script configuration
$ProjectPath = $PSScriptRoot
$ProjectFile = Join-Path $ProjectPath "EpexSpotScraper.csproj"

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host " EPEX SPOT Market Data Scraper" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# -----------------------------------------------------------------------------
# STEP 1: Check .NET SDK
# -----------------------------------------------------------------------------
Write-Host "[1/4] Checking .NET SDK..." -ForegroundColor Yellow
try {
    $dotnetVersion = dotnet --version
    Write-Host "      Found .NET SDK version: $dotnetVersion" -ForegroundColor Green
}
catch {
    Write-Host "      ERROR: .NET SDK not found. Please install .NET 8.0 SDK or later." -ForegroundColor Red
    Write-Host "      Download from: https://dotnet.microsoft.com/download" -ForegroundColor Yellow
    exit 1
}

# -----------------------------------------------------------------------------
# STEP 2: Restore NuGet packages
# -----------------------------------------------------------------------------
Write-Host "[2/4] Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore $ProjectFile
if ($LASTEXITCODE -ne 0) {
    Write-Host "      ERROR: Package restore failed." -ForegroundColor Red
    exit 1
}
Write-Host "      Packages restored successfully." -ForegroundColor Green

# -----------------------------------------------------------------------------
# STEP 3: Build the project
# -----------------------------------------------------------------------------
if (-not $SkipBuild) {
    Write-Host "[3/4] Building project..." -ForegroundColor Yellow
    dotnet build $ProjectFile --configuration Debug
    if ($LASTEXITCODE -ne 0) {
        Write-Host "      ERROR: Build failed." -ForegroundColor Red
        exit 1
    }
    Write-Host "      Build completed successfully." -ForegroundColor Green
}
else {
    Write-Host "[3/4] Skipping build (-SkipBuild flag set)" -ForegroundColor Yellow
}

# -----------------------------------------------------------------------------
# STEP 4: Install Playwright browsers (if needed)
# -----------------------------------------------------------------------------
$PlaywrightScript = Join-Path $ProjectPath "bin\Debug\net8.0\playwright.ps1"
if ($InstallBrowsers -or -not (Test-Path $PlaywrightScript)) {
    Write-Host "[*] Installing Playwright browsers..." -ForegroundColor Yellow
    
    if (Test-Path $PlaywrightScript) {
        & pwsh $PlaywrightScript install
    }
    else {
        Write-Host "      Playwright script not found. Run 'dotnet build' first." -ForegroundColor Yellow
    }
}

# -----------------------------------------------------------------------------
# STEP 5: Run tests
# -----------------------------------------------------------------------------
Write-Host "[4/4] Running tests..." -ForegroundColor Yellow
Write-Host ""

dotnet test $ProjectFile --logger "console;verbosity=detailed" --no-build

$testExitCode = $LASTEXITCODE

# -----------------------------------------------------------------------------
# RESULTS
# -----------------------------------------------------------------------------
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan

if ($testExitCode -eq 0) {
    Write-Host " All tests PASSED!" -ForegroundColor Green
}
else {
    Write-Host " Some tests FAILED (exit code: $testExitCode)" -ForegroundColor Red
}

Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "TIP: To change browser or headless mode, edit:" -ForegroundColor Yellow
Write-Host "     Configuration/BrowserSettings.cs" -ForegroundColor White
Write-Host ""

exit $testExitCode
