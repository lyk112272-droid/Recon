# Engine Roadmap

## Goal

Grow the native reconstruction engine into a reusable DLL that can serve the
WPF app and future tools through a stable API boundary.

## Scope

- Reconstruction pipeline logic
- Volume and slice buffer generation
- Native data models and metadata
- Public C API for interop
- Performance-sensitive processing
- Validation, testability, and engine reuse

## Current status

- A `CMake`-based DLL scaffold exists.
- The engine exports a smoke-test version API.
- The managed app can resolve the native DLL through the interop layer.
- No real reconstruction pipeline or buffer output is implemented yet.

## Milestone 1: Native API foundation

### Target

Define a stable first API shape before adding heavy functionality.

### Tasks

- Define basic status/error code conventions.
- Define exported structs for:
  - image dimensions
  - slice metadata
  - reconstruction settings
- Keep the public API in `include/recon_engine.h` simple and C-compatible.
- Decide which memory ownership rules apply for buffers returned to managed code.

## Milestone 2: Demo buffer pipeline

### Target

Return usable image buffers from native code so the UI can stop relying on
placeholders.

### Tasks

- Add one API that generates or returns a test slice buffer.
- Add one API for basic metadata:
  - width
  - height
  - bit depth
  - spacing
- Make the managed layer consume this API first before connecting real recon.
- Validate the round-trip from native DLL to WPF bitmap rendering.

## Milestone 3: Reconstruction command model

### Target

Expose reconstruction as a repeatable operation rather than one-off functions.

### Tasks

- Define engine-side request/response models for reconstruction runs.
- Separate:
  - input loading
  - parameter setup
  - execution
  - result access
- Decide whether long-running work should be synchronous first or task-based.
- Add progress and cancellation hooks if needed.

## Milestone 4: Image processing and review support

### Target

Support the presentation features that the UI will need for slice and 3D
inspection.

### Tasks

- Add filter hooks for image enhancement or preprocessing.
- Add support for colorized overlays or segmentation masks if the engine should
  produce them.
- Define whether window/level and color mapping should happen:
  - inside the engine
  - or in the managed presentation layer
- Keep renderer-facing data structures explicit and versionable.

## Milestone 5: Performance and validation

### Target

Make the engine trustworthy enough for larger datasets and repeated runs.

### Tasks

- Add native smoke tests and reconstruction validation cases.
- Add timing instrumentation around expensive stages.
- Define benchmark datasets or synthetic fixtures.
- Review memory copies between native and managed layers.
- Optimize only after data flow and correctness are stable.

## Engine design rules

- Keep the exported surface narrow and stable.
- Do not expose C++ classes directly across the managed boundary.
- Prefer explicit buffer sizes, metadata structs, and error codes.
- Separate algorithm implementation from API glue code.
- Make features reusable outside the WPF application when possible.

## Immediate next engine tasks

1. Add a real demo slice API that fills a grayscale buffer.
2. Add metadata structs for dimensions and spacing.
3. Define buffer ownership and release rules in the public header.
4. Add the first native smoke test under `src/native/recon_engine/tests`.
