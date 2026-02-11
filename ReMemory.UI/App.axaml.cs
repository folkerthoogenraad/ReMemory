using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ReMemory.UI.Models;
using ReMemory.UI.ViewModels;
using ReMemory.UI.Views;
using SharpHook;
using SharpHook.Data;

namespace ReMemory.UI;

public partial class App : Application
{
    private Window? _mainWindow;
    private ReMemoryDesktopApplication? _application;
    private ReMemoryKeyboardShortcuts? _shortcuts;
    
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.Exit += DesktopOnExit;
            
            // Avoid duplicate validations from both Avalonia and the CommunityToolkit. 
            // More info: https://docs.avaloniaui.net/docs/guides/development-guides/data-validation#manage-validationplugins
            DisableAvaloniaDataAnnotationValidation();
            
            _mainWindow = new MainWindow
            {
            };
            
            _application = new ReMemoryDesktopApplication(_mainWindow);
            _shortcuts = new ReMemoryKeyboardShortcuts(_application);
            
            _mainWindow.DataContext = new MainWindowViewModel(_application);
            
            desktop.MainWindow = _mainWindow;
            
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void DesktopOnExit(object? sender, ControlledApplicationLifetimeExitEventArgs e)
    {
        Cleanup();
    }

    private void Cleanup()
    {
        _shortcuts?.Dispose();
    }

    private void DisableAvaloniaDataAnnotationValidation()
    {
        // Get an array of plugins to remove
        var dataValidationPluginsToRemove =
            BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

        // remove each entry found
        foreach (var plugin in dataValidationPluginsToRemove)
        {
            BindingPlugins.DataValidators.Remove(plugin);
        }
    }
    
    private void OnTrayOpenClicked(object? sender, EventArgs e)
    {
        _application?.ShowAndActivateWindow();
    }

    private void OnTrayExitClicked(object? sender, EventArgs e)
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.Shutdown();
    }
}