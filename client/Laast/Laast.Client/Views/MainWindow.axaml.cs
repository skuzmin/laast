using Laast.Client.Controls;
using Laast.Client.ViewModels;
using Microsoft.Extensions.Logging;

namespace Laast.Client.Views;

public partial class MainWindow : AppWindow
{
    public MainWindow()
    {
        InitializeComponent();
    }

    public MainWindow(MainWindowViewModel vm, ILogger logger) : this()
    {
        DataContext = vm;
        logger.LogInformation("======= App Start =======");
    }
}