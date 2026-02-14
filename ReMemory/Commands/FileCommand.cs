using System.Diagnostics;

namespace ReMemory.Commands;

public class FileCommand : ReMemoryCommand
{
    public string Path { get; set; }
    
    public override Task ExecuteAsync(IRMCommandExecutionContext context)
    { 
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = Path,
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

    public static FileCommand CreateDefault(string name, string path, string[]? tags = null)
    {
        tags ??= [];
        
        return new FileCommand()
        {
            Name=name, 
            Description = $"Open '{name}'", 
            Action = "Open", 
            Path = path, 
            Tags = tags
        };
    }

}