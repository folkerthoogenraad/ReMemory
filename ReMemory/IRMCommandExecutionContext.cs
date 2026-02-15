using ReMemory.Commands;

namespace ReMemory;

public interface IRMCommandExecutionContext
{
    public ReMemoryQuery Query { get; }
    
    public void SetQuery(string query);
    
    public void PreventClosing();
    public void PreventClearing();
    
    public void NotifyError(string message);
    public void NotifyInfo(string message);
    
    public Task CopyTextAsync(string text);
}