# Recon

Recon is a Windows-first desktop application scaffold for reconstruction
workflows, orthogonal slice review, and a future 3D rendering viewport.

The repository is intentionally split between a managed WPF shell and a native
C++ engine so the reconstruction DLL can later be reused by other tools.

## Repository layout

- `src/ui/Recon.App`
  - WPF desktop app shell for workflow controls, slice panels, and the future
    3D renderer host.
- `src/interop/Recon.Native`
  - C# interop layer responsible for locating `recon_engine.dll` and calling
    exported C APIs through `P/Invoke`.
- `src/native/recon_engine`
  - Native C++ DLL project built with `CMake`.
- `docs/architecture.md`
  - High-level architecture, boundaries, and build responsibilities.
- `docs/ui`
  - reference-driven UI structure notes for the `Recon` application shell.
- `docs/roadmap`
  - UI and engine progress notes for ongoing implementation planning.
- `docs/project-status`
  - handoff notes and work logs for resuming from another PC or contributor.
- `scripts`
  - PowerShell helpers for managed build, native build, and local development.

## Tooling choices

- UI: `WPF` on `.NET 8`
- Native engine: `C++20` DLL
- Interop boundary: `C API` + `P/Invoke`
- Native build system: `CMake`
- Target runtime: `Windows x64`

## Getting started

### 1. Build the managed solution

```powershell
pwsh ./scripts/build-ui.ps1
```

### 2. Build the native engine

`cmake` is required for this step.

```powershell
pwsh ./scripts/build-native.ps1
```

### 3. Run the app

```powershell
pwsh ./scripts/dev.ps1
```

If the native DLL is not available yet, the WPF app still launches and reports
that the engine has not been loaded.

## Current status

- WPF shell with placeholders for `X`, `Y`, and `Z` slice viewports
- Placeholder 3D renderer host panel
- Native engine resolver and smoke-test version API
- CMake-based native DLL scaffold

## Next milestones

1. Replace placeholder viewports with live image buffers.
2. Add dataset loading and reconstruction commands.
3. Expand the native C API for volume generation and filtering.
4. Introduce a renderer integration strategy for the 3D viewport.
