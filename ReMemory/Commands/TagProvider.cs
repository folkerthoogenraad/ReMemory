using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using ReMemory.Query;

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

public class TagProvider : ICommandProvider, INotifyPropertyChanged
{
    private Dictionary<string, ReMemoryCommand> _tags = new();

    public TagProvider()
    {
        RegisterTag("azure");
        RegisterTag("portal");
        RegisterTag("test3");
        RegisterTag("test4");
        RegisterTag("anderetag");
        RegisterTag("nogeentag");
    }

    public void RegisterTag(string tag)
    {
        _tags.Add(tag, new AutoFillCommand(tag));
        
        OnPropertyChanged();   
    }
    
    public void RemoveTag(string tag)
    {
        _tags.Remove(tag);
        
        OnPropertyChanged();
    }
    
    public IEnumerable<ReMemoryCommand> GetCommands(ReMemoryQuery query)
    {
        var primaryToken = query.PrimaryToken;
        
        if(primaryToken == null) yield break;
        if(primaryToken.Type != QueryTokenKind.Tag) yield break;
        
        foreach (var (tag, command) in _tags)
        {
            if (tag.StartsWith(primaryToken.Value) && !tag.Equals(primaryToken.Value))
            {
                yield return command;
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}