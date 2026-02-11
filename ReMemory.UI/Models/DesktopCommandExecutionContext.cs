using System.Threading.Tasks;
using Avalonia.Input.Platform;

namespace ReMemory.UI.Models;

public class DesktopCommandExecutionContext(ReMemoryDesktopApplication app) : IRMCommandExecutionContext
{
    public bool KeepOpen { get; set; } = false;
    
    public void PreventClosing()
    {
        KeepOpen = true;
    }

    public void NotifyError(string message)
    {
        
    }

    public void NotifyInfo(string message)
    {
        
    }

    public void CopyText(string text)
    {
        var clipboard = app.MainWindow.Clipboard;

        if (clipboard == null)
        {
            NotifyError("No clipboard configured.");
            return;
        }
        
        // TODO asyncify all this stuff
        Task.Run(async () => await clipboard.SetTextAsync(text));
    }
}