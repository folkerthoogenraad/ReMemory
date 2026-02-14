namespace ReMemory.Commands;

public class DummyCommand : ReMemoryCommand
{
    public DummyCommand()
    {
        Name = "Copy 'Name'";
        Icon = "window_regular";
        Description = "Copies the name of something to another window where you can see that name again.";
        Tags = ["copy", "notes", "interactivity"];
        Action = "Copy";
    }

    public override Task ExecuteAsync(IRMCommandExecutionContext context)
    {
        return Task.CompletedTask;
    }
}