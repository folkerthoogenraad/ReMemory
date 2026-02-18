namespace ReMemory.Producers;

public interface ICommandProvider
{
    public IEnumerable<ReMemoryCommand> GetCommands(ReMemoryQuery reMemoryQuery);
}