param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Debug"
)

$ErrorActionPreference = "Stop"

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")

Push-Location $repoRoot

try {
    Write-Host "Building Recon.sln ($Configuration)..."
    dotnet build (Join-Path $repoRoot "Recon.sln") -c $Configuration
}
finally {
    Pop-Location
}
