using System;
using Avalonia.Controls;
using Avalonia.Threading;
using Laast.Client.Controls;
using Laast.Client.Models;
using Laast.Client.Services;
using Laast.Client.ViewModels;

namespace Laast.Client.Views;

public partial class MainWindow : AppWindow
{
    private readonly IBoardService? _boardService;
    private readonly IHotkeyBindingService? _hotkeyBindings;
    private readonly DispatcherTimer _saveTimer;

    public MainWindow()
    {
        InitializeComponent();
        _saveTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
        _saveTimer.Tick += (_, _) => SaveWindowPosition();
        Opened += OnOpened;
    }

    public MainWindow(MainWindowViewModel vm, IBoardService boardService,
        IHotkeyBindingService? hotkeyBindings = null) : this()
    {
        DataContext = vm;
        _boardService = boardService;
        _hotkeyBindings = hotkeyBindings;
    }

    private void SaveWindowPosition()
    {
        _saveTimer.Stop();
        if (DataContext is not MainWindowViewModel vm)
        {
            return;
        }

        vm.SaveWindowPosition(vm.IsCompactMode, new WindowPosition(Position.X, Position.Y));
    }


    private void OnPositionChanged(object? sender, PixelPointEventArgs e)
    {
        _saveTimer.Stop();
        _saveTimer.Start();
    }


    public override void Minimize()
    {
        if (DataContext is MainWindowViewModel { UseCompactMode: true } vm)
        {
            vm.IsCompactMode = true;
            vm.ApplyWindowPosition(this, true);
        }
        else
        {
            base.Minimize();
        }
    }

    private void OnOpened(object? s, EventArgs e)
    {
        Opened -= OnOpened;
        PositionChanged -= OnPositionChanged;
        PositionChanged += OnPositionChanged;
        _boardService?.InitBoard();
        _hotkeyBindings?.Attach(this);
    }
}