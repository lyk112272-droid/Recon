using System.Windows;
using Recon.App.ViewModels;
using Recon.Native;

namespace Recon.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = MainViewModel.Create(new ReconEngineClient());
    }
}