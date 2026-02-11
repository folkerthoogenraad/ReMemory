namespace ReMemory.Commands;

public class NowCommand : RMCommand
{
    public override void Execute(IRMCommandExecutionContext context)
    {
        context.CopyText(DateTime.UtcNow.ToString("o"));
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