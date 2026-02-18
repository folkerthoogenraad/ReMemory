namespace ReMemory.Commands;

public class AddTagCommand : ReMemoryCommand
{
    public string Tag { get; set; }
    
    public AddTagCommand(string tag)
    {
        Tag = tag;
    }

    public override Task ExecuteAsync(IRMCommandExecutionContext context)
    {
        context.PreventClosing();
        context.PreventClearing();
        
        var query = context.Query;

        if (query.PrimaryToken != null && Tag.StartsWith(query.PrimaryToken.Value))
        {
            var str = query.ReplaceToken(query.PrimaryToken, $"#{Tag} ");
            
            context.SetQuery(str);
        }
        else
        {
            context.SetQuery($"#{Tag} {query.RawQuery}");
        }
        
        return Task.CompletedTask;
    }
}