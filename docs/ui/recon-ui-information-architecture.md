# Recon UI Information Architecture

## Purpose

This document translates the observed patterns from reference reconstruction
applications into a practical UI structure for `Recon`.

The goal is not to copy the visual style of those tools. The goal is to reuse
the parts of their workflow that are proven useful for reconstruction work and
remove the parts that would make the first version of `Recon` unnecessarily
heavy.

## Reference observations

The reviewed reference screens suggest a strong separation between two major
working modes:

1. `Reconstruction`
   - configure projection, volume, geometry, algorithms, and execution options
   - inspect source projections and preprocessing results
2. `Visualization`
   - inspect the reconstructed result through orthogonal slices and 3D views

This split is worth keeping in `Recon`.

## Repeated UI patterns from the references

### Reconstruction mode

- top command bar for workflow actions
- left-side category navigation
- central projection preview
- frame slider below the preview
- histogram or status panel at the bottom

### Visualization mode

- 4-up viewer layout
- three orthogonal slice views
- one 3D rendering view
- small per-view toolbars for actions like fullscreen or measurement

### Algorithm editing pattern

- list of algorithms visible at once
- selecting an algorithm changes the detail panel below
- active algorithms are visually highlighted

This interaction pattern is more important than the exact visual appearance.

## What Recon should keep

### Keep these ideas

- clear separation between `Reconstruction` and `Visualization`
- stable left configuration area in reconstruction mode
- single focused preview in reconstruction mode
- 4-up viewer layout in visualization mode
- algorithm list plus detail editor pattern
- local viewer tools attached to each view instead of one overloaded global bar

### Do not copy directly

- dense grid-like forms for every setting from day one
- exposing every advanced geometry field immediately
- exposing all algorithm parameters at the same time
- old-style visual density where almost every row looks equally important

## Recommended top-level mode structure

`Recon` should start with two primary workspaces:

1. `Reconstruction`
2. `Visualization`

Later, if needed, a third mode such as `Analysis` or `Review` can be added.
The first version does not need it.

## Proposed Reconstruction screen

### Main layout

- top toolbar
  - open dataset
  - save configuration
  - start reconstruction
  - stop reconstruction
  - quick status
- left configuration panel
  - `Proj`
  - `Vol`
  - `Geo`
  - `Algo`
  - `GPU`
  - `Tool`
- center preview area
  - currently selected projection or preprocessing preview
- preview footer
  - frame slider
  - current index
  - zoom/readout
- bottom analysis panel
  - histogram
  - status
  - log summary

### Recommended category roles

#### `Proj`

- source projection data
- image dimensions
- number of frames
- bit depth and domain
- preview source selection

#### `Vol`

- output volume size
- midpoint or center
- voxel size
- result volume bounds

#### `Geo`

- source-detector geometry
- offsets
- scan angle and direction
- advanced calibration values

#### `Algo`

- algorithm list
- active state
- per-algorithm parameter editor

#### `GPU`

- device selection
- compute backend options
- memory budget or execution target

#### `Tool`

- non-core utility actions
- import/export helpers
- experimental support functions

## Proposed Visualization screen

### Main layout

- top toolbar
  - load result
  - reset views
  - synchronization toggle
  - volume alignment
  - renderer options shortcut
- main 4-up viewer area
  - top-left: axial
  - top-right: coronal
  - bottom-left: sagittal
  - bottom-right: 3D renderer

### Per-view local actions

Each viewer should be able to expose a compact local toolbar for:

- fullscreen
- screenshot
- measurement mode
- window/level
- synchronization toggle

The 3D view will also need:

- clip
- crop
- render reset
- transfer-function shortcut

## Recommended Algo tab interaction

The reference tools suggest this model:

1. show all algorithms in a selectable list
2. show active state clearly
3. render details only for the currently selected algorithm

For `Recon`, this should become:

- algorithm list on top
- selected algorithm detail editor below
- `Enabled` toggle inside the detail panel
- optional short description or warning text per algorithm

This design is better than making a separate hard-coded screen for every
algorithm.

## Recommended implementation model for WPF

The WPF structure should probably evolve like this:

- `ShellViewModel`
  - current mode
  - global commands
  - dataset/reconstruction session state
- `ReconstructionWorkspaceViewModel`
  - left-side tabs
  - preview state
  - histogram/log state
- `VisualizationWorkspaceViewModel`
  - 4 viewer states
  - synchronization state
  - renderer state
- `AlgorithmCatalogViewModel`
  - algorithm list
  - selected algorithm
  - active states
- reusable viewer controls
  - `ProjectionPreviewControl`
  - `SliceViewerControl`
  - `VolumeViewportControl`

## What to simplify in the first version

The first working version of `Recon` does not need:

- every algorithm exposed in the UI
- every geometry override surfaced as editable text fields
- advanced GPU tuning
- fully featured histogram tools
- all viewer mini-tools at once

The first version should focus on:

1. clear mode separation
2. stable shell layout
3. one useful preview in reconstruction mode
4. one useful 4-up visualization layout
5. algorithm editing pattern, even if only a few demo algorithms are wired in

## Suggested first UI milestones

### Milestone A

- add top-level mode switch between `Reconstruction` and `Visualization`
- make the shell reflect the two-workspace design

### Milestone B

- rebuild the reconstruction workspace around:
  - left category tabs
  - center preview
  - bottom histogram/log panel

### Milestone C

- build the visualization workspace as a real 4-up layout
- replace placeholder content with viewer containers

### Milestone D

- implement the `Algo` interaction pattern:
  - list
  - selection
  - detail editor
  - active state styling

## Immediate design decision

Based on the references reviewed so far, `Recon` should treat:

- `Reconstruction` as a configuration and execution workspace
- `Visualization` as a result inspection workspace

That separation should become the foundation of the next WPF UI changes.
