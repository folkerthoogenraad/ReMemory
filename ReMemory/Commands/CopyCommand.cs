namespace ReMemory.Commands;

public class CopyCommand(string content) : ReMemoryCommand
{
    public override async Task ExecuteAsync(IRMCommandExecutionContext context)
    {
        await context.CopyTextAsync(content);
    }
}

public class InfoCommand : ReMemoryCommand
{
    public override Task ExecuteAsync(IRMCommandExecutionContext context)
    {
        context.PreventClosing();
        
        return Task.CompletedTask;
    }
}