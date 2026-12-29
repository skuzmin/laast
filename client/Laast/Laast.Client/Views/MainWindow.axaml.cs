using System;
using Laast.Client.Controls;
using Laast.Client.Services;
using Laast.Client.ViewModels;

namespace Laast.Client.Views;

public partial class MainWindow : AppWindow
{
    private readonly IBoardService? _boardService;
    private readonly IHotkeyBindingService? _hotkeyBindings;

    public MainWindow()
    {
        InitializeComponent();
    }

    public MainWindow(MainWindowViewModel vm, IBoardService boardService,
        IHotkeyBindingService? hotkeyBindings = null) : this()
    {
        DataContext = vm;
        _boardService = boardService;
        _hotkeyBindings = hotkeyBindings;
        Opened += OnOpened;
    }

    private void OnOpened(object? s, EventArgs e)
    {
        Opened -= OnOpened;
        _boardService?.InitBoard();
        _hotkeyBindings?.Attach(this);
    }
}