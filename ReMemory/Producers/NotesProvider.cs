using System.Text;
using System.Text.Encodings.Web;
using ReMemory.Commands;
using ReMemory.Query;
using ReMemory.Utils;

namespace ReMemory.Producers;

public class Note
{
    private SearchTrie<bool> _matches;
    
    public string Name { get; set; }
    public string FilePath { get; set; }
    public string Url { get; set; }

    public Note(string name, string filePath, string url)
    {
        Name = name;
        FilePath = filePath;
        
        Url = url;
        
        _matches = new SearchTrie<bool>();

        foreach (var part in name.Split(" "))
        {
            _matches.Add(part, true);
        }

        foreach (var word in ScanWordsInFile(filePath))
        {
            _matches.Add(word, true);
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

    public bool IsSplitChar(char ch)
    {
        return !char.IsLetterOrDigit(ch) && ch != '_';
    }

    public IEnumerable<string> ScanWordsInFile(string path)
    {
        // Barf, AI generated slob in this function. I don't want to rewrite it now though.
        using var reader = new StreamReader(path);

        var buffer = new char[4096];
        var sb = new StringBuilder();

        int read;
        while ((read = reader.Read(buffer, 0, buffer.Length)) > 0)
        {
            for (int i = 0; i < read; i++)
            {
                char c = buffer[i];

                if (IsSplitChar(c))
                {
                    if (sb.Length > 0)
                    {
                        yield return sb.ToString();
                        sb.Clear();
                    }
                }
                else
                {
                    sb.Append(c);
                }
            }
        }

        if (sb.Length > 0)
        {
            yield return sb.ToString();
        }
    }
}

public class NoteProviderOptions
{
    public required string RootDirectory { get; set; }
    public string FileTypeMatch { get; set; } = "*.md";
    
    public string? Tag { get; set; }

    public string[] ExcludePaths { get; set; } = [];

    public string UrlPathPattern { get; set; } = "{0}";
    public bool UrlEncodePathPattern { get; set; } = false;
}

public class NotesProvider : ICommandProvider
{
    private NoteProviderOptions _options;
    private string[] _tags;
    
    private List<Note> _notes = new();
    
    public NotesProvider(NoteProviderOptions options)
    {
        _options = options;
        
        foreach(var filePath in Directory.EnumerateFiles(options.RootDirectory, options.FileTypeMatch, new EnumerationOptions() { RecurseSubdirectories = true }))
        {
            var name = Path.GetFileName(filePath);
            var path = Path.GetFullPath(filePath);
            
            var pathString = options.UrlEncodePathPattern ? UrlEncoder.Default.Encode(Path.GetFullPath(path)) : path;
            var url = string.Format(options.UrlPathPattern, pathString);
            
            var note = new Note(
                name: name, 
                filePath: filePath, 
                url: url);
            
            AddNote(note);
        }
        
        _notes.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.CurrentCulture));
        
        // Create the tags list for all children :)
        _tags = [];

        if (_options.Tag != null)
        {
            _tags = [_options.Tag];
        }
    }

    private void AddNote(Note note)
    {
        _notes.Add(note);
    }
    
    public IEnumerable<ReMemoryCommand> GetCommands(ReMemoryQuery reMemoryQuery)
    {
        var identifiers = reMemoryQuery.Tokens.Where(x => x.Type == QueryTokenKind.Identifier || x.Type == QueryTokenKind.Number).Select(x => x.Value).ToArray();
        var hasRequiredTag = _options.Tag == null || reMemoryQuery.HasTag(_options.Tag);
        
        if(identifiers.Length == 0 && !hasRequiredTag) return [];
        
        var matchingNotes = _notes.Where(x => x.Matches(identifiers)).ToList();
        
        if(matchingNotes.Count == 0) return [];

        if (hasRequiredTag)
        {
            // Don't add all the results, only if #notes is provided. If not provided, add autofill option to add #notes instead.
        
            return matchingNotes.Select(note => new FileCommand() { Path = note.Url, Name = note.Name, Tags = _tags});
        }
        else
        {
            return [new AddTagCommand("notes") { Name = $"Notes: {matchingNotes.Count} matching notes found", Description = "Add #notes to the query to view them.", Tags = _tags, Priority = 1} ];
        }
    }
}