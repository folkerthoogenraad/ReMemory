using ReMemory.Commands;
using ReMemory.Query;

namespace ReMemory;

public abstract class ReMemoryCommand
{
    
    public string Name { get; set; }
    public string Description { get; set; }
    
    public string? Icon { get; set; }
    
    public string Action { get; set; }
    
    public string[] Tags { get; set; }

    /// <summary>
    /// Lower priority = better
    /// </summary>
    public int Priority { get; set; } = 0;

    public abstract Task ExecuteAsync(IRMCommandExecutionContext context);

    public bool Matches(ReMemoryQuery query)
    {
        foreach (var token in query.Tokens)
        {
            if (token.Type == QueryTokenKind.Tag)
            {
                if(!Tags.Contains(token.Value)) return false;
            }
            else
            {
                if(!Name.Contains(token.Value, StringComparison.InvariantCultureIgnoreCase))
                {
                    return false;
                }
            }
        }

        return true;
    }

    public virtual void Refresh()
    {
    }

    public ReMemoryCommand SetIcon(string icon)
    {
        Icon = icon;
        
        return this;
    }
    public ReMemoryCommand SetTags(string[] tags)
    {
        Tags = tags;
        
        return this;
    }

}