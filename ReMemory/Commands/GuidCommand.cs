namespace ReMemory.Commands;

public class GuidCommand : ReMemoryCommand
{
    public Guid Guid { get; set; }
    public bool AutoGenerate { get; set; }

    public GuidCommand()
    {
        Icon = "";
    }
    
    public override async Task ExecuteAsync(IRMCommandExecutionContext context)
    {
        await context.CopyTextAsync(Guid.ToString());
    }

    public override void Refresh()
    {
        base.Refresh();

        if (AutoGenerate)
        {
            Guid = Guid.NewGuid();
        }
        
        Action = "Copy";
        Description = $"Copy {Guid}";
    }
}