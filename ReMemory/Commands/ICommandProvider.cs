using ReMemory.Query;

namespace ReMemory.Commands;

public class ReMemoryQuery
{
    public string RawQuery { get; init; }
    public IReadOnlyList<QueryToken> Tokens { get; init; }

    public static ReMemoryQuery Parse(string content)
    {
        var lexer = new QueryLexer(content);
        var tokens = lexer.Tokenize();
        
        return new ReMemoryQuery()
        {
            RawQuery = content,
            Tokens = tokens
        };
    }
}

public interface ICommandProvider
{
    public IEnumerable<ReMemoryCommand> GetCommands(ReMemoryQuery reMemoryQuery);
}