# Recon Roadmap

This folder tracks how the project should evolve from the current scaffold into
a usable reconstruction application.

## Documents

- `ui-roadmap.md`
  - UI shell, slice viewers, 3D viewport, workflow controls, and presentation
    concerns.
- `engine-roadmap.md`
  - Native reconstruction engine, interop-facing API growth, performance work,
    and validation tasks.

## How to use these notes

1. Review the roadmap before starting a larger feature.
2. Keep UI work and engine work separated unless a task truly spans both.
3. When a milestone is finished, update the matching roadmap file before moving
   to the next milestone.
4. If a feature changes the architecture boundary, update
   `docs/architecture.md` as well.

## Current focus split

- UI track: make the WPF shell useful for dataset review, slice interaction,
  and renderer hosting.
- Engine track: make the native DLL capable of producing real buffers,
  metadata, and reconstruction results behind a stable API.
