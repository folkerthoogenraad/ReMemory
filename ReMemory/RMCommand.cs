namespace ReMemory;

public abstract class RMCommand
{
    
    public string Name { get; set; }
    public string Description { get; set; }
    
    public string? Icon { get; set; }
    
    public string Action { get; set; }
    
    public string[] Tags { get; set; }

    public abstract Task ExecuteAsync(IRMCommandExecutionContext context);

    public bool Matches(string query)
    {
        return Name.Contains(query, StringComparison.InvariantCultureIgnoreCase);
    }

    public virtual void Refresh()
    {
    }

    public RMCommand SetIcon(string icon)
    {
        Icon = icon;
        
        return this;
    }
}