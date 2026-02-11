using System;
using Avalonia.Controls;
using Avalonia.Input;
using ReMemory.UI.ViewModels;

namespace ReMemory.UI.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        
        Deactivated += OnDeactivated;
    }
    
    private void OnDeactivated(object? sender, EventArgs e)
    {        
        if (DataContext is MainWindowViewModel vm && vm.MinimizeApplicationCommand.CanExecute(null))
        {
            vm.MinimizeApplicationCommand.Execute(null);
        }
    }

    private void InputElement_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {    
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e);
        }
    }
}