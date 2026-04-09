using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Recon.Native;

namespace Recon.App.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private AlgorithmOption? _selectedAlgorithm;
    private string _expandedVisualizationPanel = string.Empty;
    private int _selectedWorkspaceIndex;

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

        FooterSummary = "Shell scaffold updated to separate Reconstruction and Visualization workspaces.";
        WorkflowHint = "Use the Reconstruction workspace for configuration and the Visualization workspace for result inspection.";
        ReconstructionWorkspaceHint = "Configure projections, geometry, volume settings, and algorithm choices while keeping a single focused preview visible.";
        VisualizationWorkspaceHint = "Inspect the reconstructed result through synchronized axial, coronal, sagittal, and 3D views.";
        ProjectionPreviewTitle = "Projection Preview";
        ProjectionPreviewDescription = "Current source projection, preprocessing result, or calibration image preview.";
        HistogramHint = "Histogram, min/max, and run log panel reserved for preview diagnostics and windowing tools.";
        HistogramMinimumLabel = "Min";
        HistogramMaximumLabel = "Max";
        HistogramMinimumValue = "128";
        HistogramMaximumValue = "4096";
        RenderingSummary = "4-up visualization layout for orthogonal slices plus a future 3D renderer.";
        RenderingHint = "Next step: replace placeholder viewers with real slice and volume rendering controls.";
        AxialSlice = axialSlice;
        CoronalSlice = coronalSlice;
        SagittalSlice = sagittalSlice;

        Algorithms = BuildAlgorithms();
        SelectedAlgorithm = Algorithms.FirstOrDefault();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public string WindowTitle { get; }

    public string NativeEngineBadge { get; }

    public string NativeEngineSummary { get; }

    public string NativeEngineDetails { get; }

    public string NativeEngineLocation { get; }

    public string FooterSummary { get; }

    public string WorkflowHint { get; }

    public string ReconstructionWorkspaceHint { get; }

    public string VisualizationWorkspaceHint { get; }

    public string ProjectionPreviewTitle { get; }

    public string ProjectionPreviewDescription { get; }

    public string HistogramHint { get; }

    public string HistogramMinimumLabel { get; }

    public string HistogramMaximumLabel { get; }

    public string HistogramMinimumValue { get; }

    public string HistogramMaximumValue { get; }

    public string RenderingSummary { get; }

    public string RenderingHint { get; }

    public SliceViewportCard AxialSlice { get; }

    public SliceViewportCard CoronalSlice { get; }

    public SliceViewportCard SagittalSlice { get; }

    public ObservableCollection<AlgorithmOption> Algorithms { get; }

    public int SelectedWorkspaceIndex
    {
        get => _selectedWorkspaceIndex;
        set => SetProperty(ref _selectedWorkspaceIndex, value);
    }

    public string ExpandedVisualizationPanel
    {
        get => _expandedVisualizationPanel;
        private set
        {
            if (SetProperty(ref _expandedVisualizationPanel, value))
            {
                OnPropertyChanged(nameof(IsVisualizationExpanded));
                OnPropertyChanged(nameof(ExpandedVisualizationTitle));
                OnPropertyChanged(nameof(ExpandedVisualizationDescription));
                OnPropertyChanged(nameof(ExpandedVisualizationToolbarSummary));
                OnPropertyChanged(nameof(ExpandedVisualizationPlaceholder));
            }
        }
    }

    public bool IsVisualizationExpanded => !string.IsNullOrWhiteSpace(ExpandedVisualizationPanel);

    public AlgorithmOption? SelectedAlgorithm
    {
        get => _selectedAlgorithm;
        set
        {
            if (SetProperty(ref _selectedAlgorithm, value))
            {
                OnPropertyChanged(nameof(SelectedAlgorithmHint));
            }
        }
    }

    public string SelectedAlgorithmHint =>
        SelectedAlgorithm is null
            ? "Choose an algorithm to inspect its editable parameters."
            : $"{SelectedAlgorithm.Name} is selected. Adjust its state and parameters in the detail panel below.";

    public string ExpandedVisualizationTitle => GetSliceViewport(ExpandedVisualizationPanel)?.Title ?? "Visualization";

    public string ExpandedVisualizationDescription =>
        GetSliceViewport(ExpandedVisualizationPanel)?.Description ??
        "Expanded inspection view.";

    public string ExpandedVisualizationToolbarSummary =>
        ExpandedVisualizationPanel == "Volume3D"
            ? "Clip  Crop  Transfer Function  Reset"
            : GetSliceViewport(ExpandedVisualizationPanel)?.ToolbarSummary ?? string.Empty;

    public string ExpandedVisualizationPlaceholder =>
        ExpandedVisualizationPanel switch
        {
            "Axial" => "Axial viewer placeholder",
            "Coronal" => "Coronal viewer placeholder",
            "Sagittal" => "Sagittal viewer placeholder",
            "Volume3D" => "Volume renderer placeholder",
            _ => "Visualization placeholder"
        };

    public static MainViewModel Create(ReconEngineClient engineClient)
    {
        var engineStatus = engineClient.GetStatus();

        return new MainViewModel(
            engineStatus,
            new SliceViewportCard("Axial Slice", "XY plane at current Z index", "Screenshot  MPR/Clip  Fullscreen"),
            new SliceViewportCard("Coronal Slice", "XZ plane with synchronized cursor and review tools", "Screenshot  MPR/Clip  Fullscreen"),
            new SliceViewportCard("Sagittal Slice", "YZ plane for orthogonal inspection and measurement", "Screenshot  MPR/Clip  Fullscreen"));
    }

    public void ExpandVisualization(string panelKey)
    {
        ExpandedVisualizationPanel = panelKey;
    }

    public void CollapseVisualization()
    {
        ExpandedVisualizationPanel = string.Empty;
    }

    private static ObservableCollection<AlgorithmOption> BuildAlgorithms()
    {
        return
        [
            new AlgorithmOption(
                "Bad Pixel Correction",
                true,
                "Correct detector outliers before the reconstruction pipeline starts.",
                [
                    new SettingRow("Enabled", "True", "Toggle detector correction on or off."),
                    new SettingRow("Filter size", "3", "Neighborhood size for local replacement."),
                    new SettingRow("Global threshold", "32768", "Intensity threshold used to classify outliers.")
                ]),
            new AlgorithmOption(
                "Projection Inferencing",
                false,
                "Reserve space for learned projection-domain preprocessing or inference-driven cleanup.",
                [
                    new SettingRow("Model file", "projection-model.onnx", "Model path or asset identifier."),
                    new SettingRow("Input domain", "Projection16", "Current projection data domain."),
                    new SettingRow("Normalization", "Disabled", "Enable if the model expects normalized input.")
                ]),
            new AlgorithmOption(
                "Median Filter",
                false,
                "Apply a compact median kernel in the projection domain.",
                [
                    new SettingRow("Enabled", "False", "Quick noise cleanup switch."),
                    new SettingRow("Kernel size", "3", "Median kernel width.")
                ]),
            new AlgorithmOption(
                "IO Log Correction",
                true,
                "Correct detector response using an IO calibration file before filtering or backprojection.",
                [
                    new SettingRow("IO file", "io-reference.dat", "Selected calibration source."),
                    new SettingRow("Epsilon", "0.00001", "Numerical guard for division stability."),
                    new SettingRow("Global IO value", "0", "Fallback value when reference data is missing.")
                ]),
            new AlgorithmOption(
                "Noise Reduction",
                false,
                "Bilateral or edge-preserving denoising for projection cleanup.",
                [
                    new SettingRow("Spatial sigma", "3", "Spatial smoothing radius."),
                    new SettingRow("Range sigma", "1.5", "Edge sensitivity in intensity space.")
                ]),
            new AlgorithmOption(
                "Physical BHC",
                false,
                "Beam hardening correction using material and filtration assumptions.",
                [
                    new SettingRow("Tube voltage", "120", "Tube voltage in kVp."),
                    new SettingRow("Object material", "Medium", "Preset used for beam hardening modeling."),
                    new SettingRow("Detector bits", "16 bit", "Target detector precision.")
                ]),
            new AlgorithmOption(
                "Modeledized BHR",
                false,
                "Model-based hardening reduction path with an external configuration file.",
                [
                    new SettingRow("Enabled", "False", "Turn modeled hardening reduction on."),
                    new SettingRow("Model file", "bhr-model.dat", "External model resource."),
                    new SettingRow("Compute mode", "Precomputed", "Switch to recompute if needed.")
                ]),
            new AlgorithmOption(
                "Truncation Correction",
                true,
                "Compensate for clipped detector coverage before backprojection.",
                [
                    new SettingRow("Enabled", "True", "Turn truncation correction on."),
                    new SettingRow("Width left", "200", "Estimated missing width on the left boundary."),
                    new SettingRow("Width right", "200", "Estimated missing width on the right boundary.")
                ]),
            new AlgorithmOption(
                "Filtering",
                true,
                "Projection-domain reconstruction filter applied before backprojection.",
                [
                    new SettingRow("Enabled", "True", "Enable reconstruction filtering."),
                    new SettingRow("Kernel", "Shepp", "Current reconstruction kernel selection."),
                    new SettingRow("Domain", "Projection", "Filtering domain used for this stage.")
                ]),
            new AlgorithmOption(
                "Empty Space Skipping",
                false,
                "Skip known background regions to reduce unnecessary work during reconstruction.",
                [
                    new SettingRow("Segmentation mode", "ThresholdProjection", "Projection-space background detection."),
                    new SettingRow("Mask threshold", "1", "Threshold used to build the background mask."),
                    new SettingRow("Mask radius", "0", "Morphology radius for mask cleanup.")
                ]),
            new AlgorithmOption(
                "Dynamic Optimization",
                false,
                "Optional optimization model for performance or adaptive reconstruction behavior.",
                [
                    new SettingRow("Enabled", "False", "Enable optimized run path."),
                    new SettingRow("Model file", "dynamic-optimizer.json", "Optimization resource file.")
                ]),
            new AlgorithmOption(
                "Backprojection",
                true,
                "Core reconstruction step that maps filtered projections into the output volume.",
                [
                    new SettingRow("Enabled", "True", "Backprojection is mandatory for volume generation."),
                    new SettingRow("Interpolation", "Bilinear", "Interpolation strategy used during accumulation."),
                    new SettingRow("Precision", "Half", "Working precision for the first GPU implementation.")
                ]),
            new AlgorithmOption(
                "Volume Unit Scaling",
                false,
                "Map reconstructed voxel units into a display or downstream analysis domain.",
                [
                    new SettingRow("Enabled", "False", "Activate value remapping."),
                    new SettingRow("Old voxel value 1", "0", "First source anchor."),
                    new SettingRow("New voxel value 1", "0", "First target anchor.")
                ]),
            new AlgorithmOption(
                "Metal Artifact Reduction",
                false,
                "Reduce streaking from high-density materials with threshold and smoothing controls.",
                [
                    new SettingRow("Frequency split sigma", "1", "Split sigma for the artifact pipeline."),
                    new SettingRow("Border smoothing radius", "4", "Blend width around detected artifacts."),
                    new SettingRow("Threshold", "0.075", "Current artifact threshold.")
                ]),
            new AlgorithmOption(
                "Metal Hardening Reduction",
                false,
                "Additional hardening reduction tuned for metallic structures and local growth masks.",
                [
                    new SettingRow("Strength", "2.5", "Overall reduction strength."),
                    new SettingRow("Hardness", "0.9", "Hardening intensity scale."),
                    new SettingRow("Sigma", "0.5", "Smoothing sigma for reduction.")
                ]),
            new AlgorithmOption(
                "Ring Artifact Reduction",
                false,
                "Suppress ring artifacts in the reconstructed volume by center and correction level.",
                [
                    new SettingRow("Center X", "-1", "Auto-detect when left negative."),
                    new SettingRow("Center Y", "-1", "Auto-detect when left negative."),
                    new SettingRow("Correction level", "2", "Aggressiveness of the ring suppression.")
                ]),
            new AlgorithmOption(
                "Noise Reduction Volume",
                false,
                "Post-reconstruction volume denoising applied after core backprojection.",
                [
                    new SettingRow("Iterations", "4", "Number of denoising iterations."),
                    new SettingRow("P1", "0.7", "Primary denoising parameter."),
                    new SettingRow("P2", "0.03", "Secondary denoising parameter.")
                ]),
            new AlgorithmOption(
                "Scatter Correction",
                false,
                "Projection-domain scatter compensation with a small parameter set.",
                [
                    new SettingRow("Parameter 1", "0.1", "Primary scatter coefficient."),
                    new SettingRow("Parameter 2", "0.15", "Secondary scatter coefficient."),
                    new SettingRow("Parameter 3", "0", "Reserved for future tuning.")
                ])
        ];
    }

    private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private SliceViewportCard? GetSliceViewport(string panelKey)
    {
        return panelKey switch
        {
            "Axial" => AxialSlice,
            "Coronal" => CoronalSlice,
            "Sagittal" => SagittalSlice,
            "Volume3D" => new SliceViewportCard(
                "3D Volume Rendering",
                RenderingSummary,
                "Clip  Crop  Transfer Function  Reset"),
            _ => null
        };
    }
}

public sealed class AlgorithmOption : INotifyPropertyChanged
{
    private bool _isActive;

    public AlgorithmOption(string name, bool isActive, string summary, IEnumerable<SettingRow> settings)
    {
        Name = name;
        _isActive = isActive;
        Summary = summary;
        Settings = [.. settings];
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Name { get; }

    public string Summary { get; }

    public ObservableCollection<SettingRow> Settings { get; }

    public bool IsActive
    {
        get => _isActive;
        set
        {
            if (_isActive == value)
            {
                return;
            }

            _isActive = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsActive)));
        }
    }
}

public sealed record SettingRow(string Label, string Value, string Note);

public sealed record SliceViewportCard(string Title, string Description, string ToolbarSummary);
