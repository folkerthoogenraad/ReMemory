using System.Text;
using System.Xml;
using ReMemory.Commands;
using ReMemory.Query;
using ReMemory.Utils;

namespace ReMemory.Producers;

public class Snippet
{
    private SearchTrie<bool> _matches;

    public string Command { get; }
    public string? Language { get; }
    public string Description { get; }

    public Snippet(string command, string? language, string description)
    {
        Command = command;
        Language = language;
        Description = description;
        
        _matches = new();
        
        foreach (var part in command.Split(" "))
        {
            _matches.Add(part, true);
        }
        
        foreach (var part in description.Split(" "))
        {
            _matches.Add(part, true);
        }
    }

    public static IEnumerable<Snippet> ReadFromFile(string filename)
    {
        string[] lines = File.ReadAllLines(filename);

        var parser = new SnippetParser(lines);

        while (parser.HasCurrent)
        {
            var result = parser.NextSnippet();
            
            if(result == null) continue;
            
            yield return result;
        }
    }
    
    public bool Matches(string[] identifiers)
    {
        foreach (var id in identifiers)
        {
            var node = _matches.GetNode(id);
            
            if(node == null) return false;
        }
        
        return true;
    }
}

public class SnippetParser
{
    private string[] _lines;
    private int _index = 0;
    
    private StringBuilder _descriptionBuilder = new(); 
    private StringBuilder _commandBuilder = new(); 

    public bool HasCurrent => _index < _lines.Length;
    public bool HasNext => _index < _lines.Length;
    
    public string Current
    {
        get
        {
            if(!HasCurrent) return string.Empty;
            
            return _lines[_index];
        }
    }

    public bool Next()
    {
        _index++;
        
        return HasCurrent;
    }
    
    public SnippetParser(string[] lines)
    {
        _lines = lines;
    }

    public Snippet? NextSnippet()
    {
        _commandBuilder.Clear();
        
        // Skip all lines not starting with >
        while(HasCurrent && !Current.StartsWith(">")) Next();
        
        if(!HasCurrent) return null;

        var description = GetDescription();
        
        if(description == null) return null;
        
        var (command, language) = GetCommand();
        
        if(command == null) return null;
        
        return new Snippet(command, language, description);
    }

    public string? GetDescription()
    {
        _descriptionBuilder.Clear();

        while (HasCurrent && Current.StartsWith(">"))
        {
            _descriptionBuilder.AppendLine(Current.Substring(1));
            
            Next();
        }
        
        return _descriptionBuilder.ToString().Trim();;
    }

    public (string? Command, string? Language) GetCommand()
    {
        _commandBuilder.Clear();
        
        if(!HasCurrent) return (null, null);
        if(!Current.StartsWith("```")) return (null, null);
        
        var language = Current.Substring(3);
        
        Next();

        while (HasCurrent && !Current.StartsWith("```"))
        {
            _commandBuilder.AppendLine(Current);
            
            Next();
        }
        
        var command = _commandBuilder.ToString().Trim();
        
        return (command, language);
    }
}

public class SnippetProviderOptions
{
    public string RootDirectory { get; set; }
}

public class SnippetProvider : ICommandProvider
{
    private List<Snippet> _snippets = new();

    public SnippetProvider(SnippetProviderOptions options)
    {
        foreach(var filePath in Directory.EnumerateFiles(options.RootDirectory, "*.md", new EnumerationOptions() { RecurseSubdirectories = true }))
        {
            _snippets.AddRange(Snippet.ReadFromFile(filePath));
        }
    }
    
    public IEnumerable<ReMemoryCommand> GetCommands(ReMemoryQuery reMemoryQuery)
    {
        var identifiers = reMemoryQuery.Tokens.Where(x => x.Type == QueryTokenKind.Identifier || x.Type == QueryTokenKind.Number).Select(x => x.Value).ToArray();
        
        var matchingSnippets = _snippets.Where(x => x.Matches(identifiers)).ToList();

        return matchingSnippets.Select(snippet => new CopyCommand(snippet.Command) { Name = snippet.Command, Description= snippet.Description });
    }
}