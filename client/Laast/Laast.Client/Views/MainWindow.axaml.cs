using Laast.Client.Controls;
using Laast.Client.ViewModels;

namespace Laast.Client.Views;

public partial class MainWindow : AppWindow
{
    public MainWindow(MainWindowViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
    }
}