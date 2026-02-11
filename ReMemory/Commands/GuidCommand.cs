namespace ReMemory.Commands;

public class GuidCommand : RMCommand
{
    public Guid Guid { get; set; }
    public bool AutoGenerate { get; set; }

    public GuidCommand()
    {
        Icon = "";
    }
    
    public override void Execute(IRMCommandExecutionContext context)
    {
        context.CopyText(Guid.ToString());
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