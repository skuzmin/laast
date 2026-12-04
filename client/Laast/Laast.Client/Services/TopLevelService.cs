using Avalonia.Controls;
using Laast.Client.Views;

namespace Laast.Client.Services;

public class TopLevelService(MainWindow window) : ITopLevelService
{
    public TopLevel? GetTopLevel()
    {
        return TopLevel.GetTopLevel(window);
    }
}