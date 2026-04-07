param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Debug",
    [switch]$BuildNative
)

$ErrorActionPreference = "Stop"

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")

Push-Location $repoRoot

try {
    if ($BuildNative) {
        & (Join-Path $PSScriptRoot "build-native.ps1") -Configuration $Configuration
    }

    & (Join-Path $PSScriptRoot "build-ui.ps1") -Configuration $Configuration

    Write-Host "Launching Recon.App ($Configuration)..."
    dotnet run --project (Join-Path $repoRoot "src/ui/Recon.App/Recon.App.csproj") -c $Configuration
}
finally {
    Pop-Location
}
