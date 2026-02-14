using System.Diagnostics;

namespace ReMemory.Commands;

public class OpenInBrowserCommand : ReMemoryCommand
{
    public string Url { get; set; }
    
    public override Task ExecuteAsync(IRMCommandExecutionContext context)
    { 
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = Url,
                UseShellExecute = true
            };

            Process.Start(psi);
        }
        catch (Exception ex)
        {
            context.NotifyError(ex.Message);
        }
        
        return Task.CompletedTask;
    }

    public static OpenInBrowserCommand CreateDefault(string name, string url, string[]? tags = null)
    {
        tags ??= [];
        
        return new OpenInBrowserCommand()
        {
            Name=name,
            Description = $"Open {name} in browser window", 
            Action = "Open", 
            Url = url, 
            Tags = tags
        };
    }
}