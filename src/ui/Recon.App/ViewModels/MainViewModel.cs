using Recon.Native;

namespace Recon.App.ViewModels;

public sealed class MainViewModel
{
    private MainViewModel(
        EngineStatus engineStatus,
        SliceViewportCard axialSlice,
        SliceViewportCard coronalSlice,
        SliceViewportCard sagittalSlice)
    {
        WindowTitle = "Recon";
        NativeEngineBadge = engineStatus.IsLoaded ? "Loaded" : "Not loaded";
        NativeEngineSummary = engineStatus.Summary;
        NativeEngineDetails = engineStatus.Details;
        NativeEngineLocation = string.IsNullOrWhiteSpace(engineStatus.LibraryPath)
            ? "Build the native engine to load recon_engine.dll into the app."
            : $"Resolved from: {engineStatus.LibraryPath}";
        FooterSummary = "Scaffold ready for slice review, reconstruction controls, and a future 3D renderer.";
        WorkflowHint = "Next steps: bind dataset loading, connect reconstruction commands, and replace placeholders with live image buffers.";
        RenderingSummary = "Reserved for the future volume renderer host and transfer-function controls.";
        RenderingHint = "Planned integration: volume renderer or DirectX host inside the WPF shell.";
        AxialSlice = axialSlice;
        CoronalSlice = coronalSlice;
        SagittalSlice = sagittalSlice;
    }

    public string WindowTitle { get; }

    public string NativeEngineBadge { get; }

    public string NativeEngineSummary { get; }

    public string NativeEngineDetails { get; }

    public string NativeEngineLocation { get; }

    public string FooterSummary { get; }

    public string WorkflowHint { get; }

    public string RenderingSummary { get; }

    public string RenderingHint { get; }

    public SliceViewportCard AxialSlice { get; }

    public SliceViewportCard CoronalSlice { get; }

    public SliceViewportCard SagittalSlice { get; }

    public static MainViewModel Create(ReconEngineClient engineClient)
    {
        var engineStatus = engineClient.GetStatus();

        return new MainViewModel(
            engineStatus,
            new SliceViewportCard("Axial Slice", "XY plane at current Z index"),
            new SliceViewportCard("Coronal Slice", "XZ plane with overlay and cursor sync"),
            new SliceViewportCard("Sagittal Slice", "YZ plane for orthogonal inspection"));
    }
}

public sealed record SliceViewportCard(string Title, string Description);
