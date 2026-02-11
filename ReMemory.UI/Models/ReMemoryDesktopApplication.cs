using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using ReMemory.Commands;

namespace ReMemory.UI.Models;

public class ReMemoryDesktopApplication
{
    private readonly Window _window;
    
    private List<RMCommand> _commands;
    
    public IReadOnlyList<RMCommand> Commands => _commands;
    public Window MainWindow => _window;
    
    public ReMemoryDesktopApplication(Window window)
    {
        _window = window;
        
        _commands = [
            OpenInBrowserCommand.CreateDefault("Google Keep", "https://keep.google.com/").SetIcon("icon_terminal"),
            OpenInBrowserCommand.CreateDefault("Google Keep (boodschappen)", "https://keep.google.com/#LIST/1VOmsFCsra8aStrVY6--pEsAYOBT4xsBHtOoDvTBjQ_0CWzw521MUd37zCaB31BXZ3pM"),
            OpenInBrowserCommand.CreateDefault("Azure Devops", "https://devops.azure.com/"),
            OpenInBrowserCommand.CreateDefault("Azure Portal", "https://portal.azure.com/"),

            OpenInBrowserCommand.CreateDefault("Home", Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)).SetIcon("home_regular"),
            OpenInBrowserCommand.CreateDefault("Software", Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "/Software").SetIcon("folder_regular"),

            new NowCommand(),
            
            FileCommand.CreateDefault("Logo", "/home/folkert/Software/Code/ReMemory/ReMemory.UI/Assets/rememory-logo.png"),

            new GuidCommand() { Name = "Empty guid", AutoGenerate = false, Guid = Guid.Empty },
            new GuidCommand() { Name = "Generate guid", AutoGenerate = true, Guid = Guid.NewGuid() },
        ];
        
        // Whatever.
        _commands = _commands.OrderBy(x => x.Name).ToList();
        
        foreach (var command in _commands)
        {
            command.Refresh();
        }
    }

    public void Execute(RMCommand command)
    {
        var context = new DesktopCommandExecutionContext(this);
        
        command.Execute(context);

        if (!context.KeepOpen)
        {
            HideWindow();
        }
    }

    public void HideWindow()
    {
        _window.Hide();
    }
    
    public void ShowAndActivateWindow()
    {
        // var screen = _window.Screens.Primary;
        //
        // if (screen != null)
        // {
        //     var workingArea = screen.WorkingArea;
        //     
        //     _window.Position = new PixelPoint(
        //         workingArea.X + (workingArea.Width - (int)_window.ClientSize.Width) / 2,
        //         workingArea.Y + (workingArea.Height - (int)_window.ClientSize.Height) / 2
        //     );
        // }
        
        foreach (var command in _commands)
        {
            command.Refresh();
        }
        
        _window.Show();
        _window.Activate();

    }
}