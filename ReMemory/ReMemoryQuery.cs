using System.Text;
using ReMemory.Query;

namespace ReMemory;

public class ReMemoryQuery
{
    private QueryToken? _cachedPrimaryToken = null;
    
    public string RawQuery { get; init; }
    public IReadOnlyList<QueryToken> Tokens { get; init; }
    
    public int PrimaryCaretPosition
    {
        get;
        set
        {
            field = value;
            
            _cachedPrimaryToken = null;
        }
    }
    
    public QueryToken? PrimaryToken => _cachedPrimaryToken ??= Tokens.FirstOrDefault(x => PrimaryCaretPosition >= x.StartIndex && PrimaryCaretPosition <= x.EndIndex);

    public bool IsPrimary(QueryToken token) => PrimaryToken == token;
    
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
    
    // =========================================================== //
    // Honestly this should very much be refactored as this is a 
    // really damn ugly way of doing things.
    // =========================================================== //
    public string ReplaceToken(QueryToken source, string text)
    {
        var builder = new StringBuilder();
        
        builder.Append(RawQuery.Substring(0, source.StartIndex));
        builder.Append(text);
        builder.Append(RawQuery.Substring(source.EndIndex));
        
        return builder.ToString();
    }

    public bool HasTag(string tag)
    {
        return Tokens.Any(x => x.Type == QueryTokenKind.Tag && x.Value == tag);
    }
}