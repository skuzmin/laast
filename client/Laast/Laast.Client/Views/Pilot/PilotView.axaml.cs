using System.Linq;
using Avalonia.Threading;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.VisualTree;
using Laast.Client.Controls;
using Laast.Client.ViewModels.Pilot;

namespace Laast.Client.Views.Pilot;

public partial class PilotView : UserControl
{
    public PilotView()
    {
        InitializeComponent();
        DataContextChanged += (_, _) =>
        {
            if (DataContext is PilotViewModel vm)
            {
                vm.SelectionChanged += RefreshGlows;
            }
        };
    }

    private void ConfigsGrid_OnLoadingRow(object? sender, DataGridRowEventArgs e)
    {
        Dispatcher.UIThread.Post(() => UpdateGlow(e.Row));
    }

    private void RefreshGlows()
    {
        foreach (var row in ConfigsGrid.GetVisualDescendants().OfType<DataGridRow>())
        {
            UpdateGlow(row);
        }
    }

    private static void UpdateGlow(DataGridRow row)
    {
        var root = row.GetVisualDescendants().OfType<DataGridFrozenGrid>().FirstOrDefault();
        if (root is null)
        {
            return;
        }

        var glow = root.Children.OfType<WaveGlow>().FirstOrDefault();
        var selected = (row.DataContext as PilotItemViewModel)?.IsSelected == true;

        if (selected && glow is null)
        {
            glow = new WaveGlow();
            Grid.SetColumnSpan(glow, root.ColumnDefinitions.Count);
            root.Children.Insert(0, glow);
        }
        else if (!selected && glow is not null)
        {
            root.Children.Remove(glow);
        }
    }
}