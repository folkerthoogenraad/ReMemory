using System.Threading.Tasks;
using Avalonia.Input.Platform;
using Avalonia.Threading;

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

    public async Task CopyTextAsync(string text)
    {
        var clipboard = app.MainWindow.Clipboard;

        if (clipboard == null)
        {
            NotifyError("No clipboard configured.");
            return;
        }

        if (Dispatcher.UIThread.CheckAccess())
        {
            await clipboard.SetTextAsync(text);
        }
        else
        {
            await Dispatcher.UIThread.InvokeAsync(async () =>
            {
                await clipboard.SetTextAsync(text);
            });
        }
    }
}