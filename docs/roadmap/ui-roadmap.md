# UI Roadmap

## Goal

Turn the current WPF scaffold into a practical Windows desktop application for
reconstruction review, slice inspection, and 3D visualization control.

## Scope

- Dataset loading workflow
- Main shell layout and workspace navigation
- Slice viewers for `X`, `Y`, and `Z`
- 3D renderer host and renderer-facing controls
- Image effects, overlays, color maps, and review tools
- Status, logging, and operator feedback

## Current status

- WPF application scaffold exists.
- Main window already has placeholder panels for:
  - reconstruction session controls
  - orthogonal slice views
  - 3D rendering host
  - native engine status
- No real dataset loading or image rendering is connected yet.

## Milestone 1: Basic workflow shell

### Target

Make the shell usable enough that the operator can understand where to load
data, run reconstruction, and inspect output.

### Tasks

- Define the main workspace layout more clearly:
  - input/configuration panel
  - slice review area
  - 3D area
  - status/log area
- Add commands or buttons for:
  - open dataset
  - run reconstruction
  - cancel current run
  - refresh previews
- Add a simple view model structure so screen state is no longer hard-coded.
- Decide how logs and progress should be shown in the UI.

## Milestone 2: Slice viewer foundation

### Target

Display real grayscale image buffers from either sample data or native-engine
output.

### Tasks

- Build a reusable slice viewer control.
- Support:
  - grayscale bitmap rendering
  - resize behavior
  - cursor crosshair
  - slice index labels
- Connect each viewer to one orthogonal plane:
  - axial
  - coronal
  - sagittal
- Define a shared state model for synchronized slice navigation.

## Milestone 3: Review tools and image presentation

### Target

Make slice review useful for real inspection rather than just display.

### Tasks

- Add window/level controls.
- Add zoom and pan.
- Add overlay toggles.
- Add color map selection.
- Add annotation hooks for future measurements or markers.
- Define how image effects should be applied:
  - in managed UI code
  - or by requesting processed buffers from the engine

## Milestone 4: 3D renderer integration

### Target

Replace the placeholder 3D panel with a real renderer host.

### Tasks

- Choose the first renderer integration path.
- Host the renderer inside the WPF application.
- Add basic interaction:
  - rotate
  - pan
  - zoom
- Add renderer-facing controls:
  - transfer function preset
  - opacity range
  - clipping plane toggle
  - segmentation visibility

## Milestone 5: Operator-ready polish

### Target

Make the UI feel like a coherent application rather than a prototype shell.

### Tasks

- Improve command states and validation messages.
- Add persistent settings for recent datasets and display preferences.
- Improve layout responsiveness for large monitors.
- Add error dialogs and recovery paths when reconstruction or rendering fails.
- Refine theming and visual hierarchy.

## UI design rules

- Keep heavy computation out of the WPF layer.
- Keep view models responsible for workflow state, not image-processing logic.
- Use the interop layer as the only gateway to native calls.
- Prefer reusable viewer controls over one-off window-specific logic.

## Immediate next UI tasks

1. Replace placeholder text with command buttons and status summaries.
2. Introduce a reusable slice viewer control.
3. Feed one sample grayscale buffer into the axial viewer first.
4. Expand the same pattern to coronal and sagittal views.
