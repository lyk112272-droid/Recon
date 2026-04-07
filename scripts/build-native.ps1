param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Debug"
)

$ErrorActionPreference = "Stop"

if (-not (Get-Command cmake -ErrorAction SilentlyContinue)) {
    throw "CMake is not installed. Install CMake first, then rerun scripts/build-native.ps1."
}

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")
$buildPreset = if ($Configuration -eq "Release") { "build-native-release" } else { "build-native-debug" }

Push-Location $repoRoot

try {
    Write-Host "Configuring and building native engine ($Configuration)..."
    cmake --preset $($buildPreset -replace '^build-', '')
    cmake --build --preset $buildPreset
}
finally {
    Pop-Location
}
