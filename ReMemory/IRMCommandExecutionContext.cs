namespace ReMemory;

public interface IRMCommandExecutionContext
{
    public void PreventClosing();
    
    public void NotifyError(string message);
    public void NotifyInfo(string message);
    
    public void CopyText(string text);
}