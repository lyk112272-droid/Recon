using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Recon.App.ViewModels;
using Recon.Native;

namespace Recon.App;

public partial class MainWindow : Window
{
    private const double HistogramAbsoluteMinimum = 0;
    private const double HistogramAbsoluteMaximum = 4096;
    private const double HistogramThumbSize = 16;

    private double _histogramMinimumValue = 128;
    private double _histogramMaximumValue = 3072;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = MainViewModel.Create(new ReconEngineClient());
        Loaded += (_, _) => UpdateHistogramRangeVisuals();
        SizeChanged += (_, _) => UpdateHistogramRangeVisuals();
    }

    private void ExpandVisualization_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not MainViewModel viewModel ||
            sender is not Button { Tag: string panelKey })
        {
            return;
        }

        viewModel.ExpandVisualization(panelKey);
    }

    private void CollapseVisualization_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not MainViewModel viewModel)
        {
            return;
        }

        viewModel.CollapseVisualization();
    }

    private void HistogramMinThumb_DragDelta(object sender, DragDeltaEventArgs e)
    {
        var currentPosition = GetThumbLeft(HistogramMinThumb);
        var maxAllowed = GetThumbLeft(HistogramMaxThumb);
        var nextPosition = Math.Clamp(currentPosition + e.HorizontalChange, 0, maxAllowed);

        _histogramMinimumValue = PositionToHistogramValue(nextPosition);
        _histogramMinimumValue = Math.Min(_histogramMinimumValue, _histogramMaximumValue);

        UpdateHistogramRangeVisuals();
    }

    private void HistogramMaxThumb_DragDelta(object sender, DragDeltaEventArgs e)
    {
        var currentPosition = GetThumbLeft(HistogramMaxThumb);
        var minAllowed = GetThumbLeft(HistogramMinThumb);
        var nextPosition = Math.Clamp(currentPosition + e.HorizontalChange, minAllowed, GetTrackWidth());

        _histogramMaximumValue = PositionToHistogramValue(nextPosition);
        _histogramMaximumValue = Math.Max(_histogramMaximumValue, _histogramMinimumValue);

        UpdateHistogramRangeVisuals();
    }

    private void UpdateHistogramRangeVisuals()
    {
        if (!IsLoaded || HistogramRangeCanvas.ActualWidth <= HistogramThumbSize)
        {
            return;
        }

        var minPosition = HistogramValueToPosition(_histogramMinimumValue);
        var maxPosition = HistogramValueToPosition(_histogramMaximumValue);

        Canvas.SetLeft(HistogramMinThumb, minPosition);
        Canvas.SetLeft(HistogramMaxThumb, maxPosition);

        Canvas.SetLeft(HistogramSelectedRange, minPosition + (HistogramThumbSize / 2));
        HistogramSelectedRange.Width = Math.Max(0, maxPosition - minPosition);

        HistogramMinimumValueText.Text = ((int)Math.Round(_histogramMinimumValue)).ToString();
        HistogramMaximumValueText.Text = ((int)Math.Round(_histogramMaximumValue)).ToString();
    }

    private double HistogramValueToPosition(double value)
    {
        var trackWidth = GetTrackWidth();

        if (trackWidth <= 0)
        {
            return 0;
        }

        return ((value - HistogramAbsoluteMinimum) / (HistogramAbsoluteMaximum - HistogramAbsoluteMinimum)) * trackWidth;
    }

    private double PositionToHistogramValue(double position)
    {
        var trackWidth = GetTrackWidth();

        if (trackWidth <= 0)
        {
            return HistogramAbsoluteMinimum;
        }

        return HistogramAbsoluteMinimum + ((position / trackWidth) * (HistogramAbsoluteMaximum - HistogramAbsoluteMinimum));
    }

    private double GetTrackWidth()
    {
        return Math.Max(0, HistogramRangeCanvas.ActualWidth - HistogramThumbSize);
    }

    private static double GetThumbLeft(Thumb thumb)
    {
        var left = Canvas.GetLeft(thumb);
        return double.IsNaN(left) ? 0 : left;
    }
}