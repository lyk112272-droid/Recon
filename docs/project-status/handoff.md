# Recon Handoff

## Purpose

This document is for resuming work on `Recon` from another local PC or by
another contributor without having to rediscover the current structure and
recent decisions.

## Project summary

`Recon` is a Windows-first desktop application for reconstruction workflows.
The intended split is:

- `C# WPF`
  - desktop UI shell
  - slice review workflow
  - future 3D renderer host
- `C++ DLL`
  - reconstruction and image-processing engine
  - reusable outside the WPF app
- `C# interop layer`
  - `P/Invoke` boundary between UI and native engine

## Current repository structure

- `src/ui/Recon.App`
  - WPF application shell
- `src/interop/Recon.Native`
  - managed interop and DLL resolver
- `src/native/recon_engine`
  - native C++ DLL scaffold built through `CMake`
- `docs/architecture.md`
  - architecture and data-flow notes
- `docs/ui`
  - reference UI analysis and proposed information architecture for `Recon`
- `docs/roadmap`
  - future work split into UI and engine tracks
- `scripts`
  - local build/run helpers

## Confirmed working state

The following were verified in the current environment:

- `dotnet build Recon.sln`
  - success
- `scripts/build-native.ps1`
  - success after installing `CMake`
- `scripts/dev.ps1 -BuildNative`
  - launches the WPF app successfully

## Important implementation decisions

1. UI and engine are intentionally separated.
2. The first UI framework is `WPF` on `.NET 8`.
3. The native engine is a `C++20` DLL built with `CMake`.
4. Interop uses `C API + P/Invoke`, not direct C++ class exposure.
5. The initial 3D area is only a placeholder; real renderer integration is a
   later milestone.

## Current UI state

- Main window now separates work into:
  - `Reconstruction`
  - `Visualization`
- Reconstruction mode currently includes:
  - left-side category tabs: `Proj`, `Vol`, `Geo`, `Algo`, `GPU`, `Tool`
  - single large projection preview area
  - projection frame slider
  - histogram and run-status area
- Visualization mode currently includes:
  - 4-up viewer layout for orthogonal slices and 3D view
  - per-view expand and collapse behavior
- The `Algo` tab now uses:
  - a 2-column algorithm list
  - a fixed detail panel below the list
  - active-state highlighting
- No real dataset loader is connected yet.
- No real image buffers are rendered in the UI yet.

## Current engine state

- Native DLL scaffold exists and builds.
- Public header exists at `src/native/recon_engine/include/recon_engine.h`.
- Exported APIs currently include:
  - version smoke test
  - demo slice generation function
- The managed interop layer can locate the built DLL from the current output
  structure.

## How to continue locally

### Requirements

- Windows
- `.NET SDK`
- `Visual Studio 2022` with C++ build tools
- `CMake`

### Common commands

```powershell
pwsh ./scripts/build-ui.ps1
pwsh ./scripts/build-native.ps1
pwsh ./scripts/dev.ps1 -BuildNative
```

## Recommended next steps

### UI track

1. Replace viewer placeholders with real image buffers.
2. Build a reusable slice viewer control for axial, coronal, and sagittal modes.
3. Connect the histogram range control to actual preview values.
4. Decide which top toolbar actions should stay as text and which should become icons.

### Engine track

1. Extend the demo slice API with metadata.
2. Define clear buffer ownership and release rules.
3. Add the first native smoke test.

## Related documents

- `docs/architecture.md`
- `docs/ui/recon-ui-information-architecture.md`
- `docs/roadmap/README.md`
- `docs/roadmap/ui-roadmap.md`
- `docs/roadmap/engine-roadmap.md`
- `docs/project-status/work-log.md`
