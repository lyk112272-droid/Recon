# Recon Architecture

## Layered structure

- `src/ui/Recon.App`
  - WPF shell for desktop workflow, slice review, viewport controls, and future tools.
- `src/interop/Recon.Native`
  - `P/Invoke` boundary for native DLL loading and exported API calls.
- `src/native/recon_engine`
  - Native reconstruction engine built as `recon_engine.dll`.

## Design goals

1. Keep the Windows desktop UI independent from the reconstruction engine.
2. Make the native engine reusable from other applications or command-line tools.
3. Keep the interop boundary narrow and explicit with simple C exports.
4. Grow the renderer and image-processing pipeline incrementally without reshaping the whole repository.

## Data flow

1. The WPF app collects user input, dataset selection, and display settings.
2. The app calls `Recon.Native` wrapper methods instead of calling raw DLL imports directly.
3. `Recon.Native` resolves `recon_engine.dll` and invokes exported C-style functions.
4. The native engine returns buffers, metadata, and status codes back to the managed layer.
5. The WPF app converts those results into slice images, overlays, and future 3D rendering state.

## Build layout

- Managed build: `dotnet build Recon.sln`
- Native build: `cmake --preset native-debug` then `cmake --build --preset build-native-debug`
- Convenience scripts:
  - `scripts/build-ui.ps1`
  - `scripts/build-native.ps1`
  - `scripts/dev.ps1`

## Initial expansion path

1. Replace placeholder viewports with live image buffers.
2. Add dataset loading and reconstruction command models.
3. Extend the native API with volume creation and filter routines.
4. Introduce a dedicated 3D renderer host once slice review and native interop are stable.
