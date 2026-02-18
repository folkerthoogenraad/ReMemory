namespace ReMemory.Commands;

public class AutoFillCommand : ReMemoryCommand
{
    public AutoFillCommand(string tag)
    {
        Name = "#" + tag;
        Description = tag;
        Icon = "folder_regular";
    }
    
    public override async Task ExecuteAsync(IRMCommandExecutionContext context)
    {
        context.PreventClosing();
        context.PreventClearing();
        
        var query = context.Query;

        if (query.PrimaryToken != null)
        {
            // TODO: A better mechanism of setting this autofill stuff.
            //  There should be a specific path, because currently it really
            //  sucks with the cursor jumping to the end of the string every
            //  time.
            var str = query.ReplaceToken(query.PrimaryToken, Name + " ");
            
            context.SetQuery(str);
        }
    }
}