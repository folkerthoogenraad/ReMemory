using System.ComponentModel;
using ReMemory.Commands;
using ReMemory.Query;

namespace ReMemory.Producers;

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
        RegisterTag("notes");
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