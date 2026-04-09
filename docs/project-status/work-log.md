# Recon Work Log

## 2026-04-07

### Project setup

- Created the repository at `E:\Cursor\Recon`.
- Initialized git and connected the project to GitHub.
- Created the remote repository and pushed `main`.

### Initial architecture direction

- Chose a split between:
  - `C# WPF` for desktop UI
  - `C++ DLL` for reconstruction and image processing
  - `C# P/Invoke` interop layer in between
- Chose `Windows x64` as the initial target environment.
- Chose `dotnet + CMake` as the build approach.

### Code scaffold added

- Added `Recon.sln`.
- Added `src/ui/Recon.App` WPF shell.
- Added `src/interop/Recon.Native` interop project.
- Added `src/native/recon_engine` C++ DLL scaffold.
- Added `CMakeLists.txt` and `CMakePresets.json`.
- Added build scripts:
  - `scripts/build-ui.ps1`
  - `scripts/build-native.ps1`
  - `scripts/dev.ps1`

### UI work completed

- Added the main WPF window layout.
- Added placeholder regions for:
  - reconstruction session controls
  - axial slice
  - coronal slice
  - sagittal slice
  - 3D renderer host
  - native engine status
- Added `MainViewModel` for simple startup state binding.

### Engine and interop work completed

- Added public native header at `src/native/recon_engine/include/recon_engine.h`.
- Added native implementation with:
  - version API
  - demo grayscale slice generation API
- Added DLL resolution logic in `Recon.Native`.
- Updated DLL lookup paths to match the actual `CMake` output structure.

### Documentation added

- Updated `README.md`.
- Added `docs/architecture.md`.
- Added `docs/ui/recon-ui-information-architecture.md`.
- Added roadmap documents:
  - `docs/roadmap/README.md`
  - `docs/roadmap/ui-roadmap.md`
  - `docs/roadmap/engine-roadmap.md`
- Added project-status documents:
  - `docs/project-status/handoff.md`
  - `docs/project-status/work-log.md`

### Verification completed

- Verified `dotnet build Recon.sln`.
- Installed `CMake`.
- Verified native build through `scripts/build-native.ps1`.
- Verified app launch through `scripts/dev.ps1 -BuildNative`.

### Notes for the next session

- The UI still uses placeholders and does not render real buffers yet.
- The native DLL builds successfully, but the engine API is still minimal.
- The next useful milestone is to pass one sample grayscale buffer from native
  code into the WPF slice viewer.
- The current UI direction is now anchored around:
  - `Reconstruction` workspace for configuration and execution
  - `Visualization` workspace for 4-up result inspection

## 2026-04-09

### UI reference analysis

- Reviewed reference reconstruction UIs and separated the useful workflow
  patterns from the old visual styling.
- Captured the resulting structure in:
  - `docs/ui/recon-ui-information-architecture.md`

### Workspace restructure

- Reworked the WPF shell into two primary workspaces:
  - `Reconstruction`
  - `Visualization`
- Aligned the overall flow with the reference tools:
  - reconstruction for setup and execution
  - visualization for result inspection

### Reconstruction UI changes

- Rebuilt the left workspace around category tabs:
  - `Proj`
  - `Vol`
  - `Geo`
  - `Algo`
  - `GPU`
  - `Tool`
- Enlarged the projection preview area.
- Added a projection frame slider.
- Added a histogram section and changed min/max into a single range-style
  control.
- Removed explanatory helper text from the UI to keep the workspace cleaner.

### Visualization UI changes

- Added a 4-up visualization layout:
  - axial
  - coronal
  - sagittal
  - 3D volume rendering
- Added per-view expand and collapse behavior so one viewer can temporarily fill
  the visualization workspace.
- Merged visualization toolbar actions into the top command area to save screen
  space.

### Algorithm panel changes

- Changed the algorithm list from a long single-column flow into a 2-column
  layout.
- Kept the selected algorithm detail editor in a separate lower panel so it
  stays visible while browsing the list.
- Retained active-state highlighting for enabled algorithms.

### Verification completed

- Verified `dotnet build Recon.sln` after each major UI restructure step.
- Relaunched the app multiple times to visually validate the new layout.

### Notes for the next session

- The workspace layout is now much closer to the intended direction.
- The next meaningful UI step is to replace placeholders with real image data.
- The next cleanup step is to decide which top-level actions should be text
  buttons and which should become compact icon buttons.
