namespace ReMemory.Commands;

public class NowCommand : ReMemoryCommand
{
    public override async Task ExecuteAsync(IRMCommandExecutionContext context)
    {
        await context.CopyTextAsync(DateTime.UtcNow.ToString("o"));
    }

    public override void Refresh()
    {
        base.Refresh();
        
        var iso = DateTime.UtcNow.ToString("o");
        
        Name = "Now";
        
        Action = "Copy";
        Description = $"Copy {iso}";
    }
}