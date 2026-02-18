using System.Diagnostics;

namespace ReMemory.Utils;

public class SearchTrie<T>
{
    private string _key = string.Empty;
    private List<T>? _values;
    private Dictionary<char, SearchTrie<T>>? _children;
    
    public string Key => _key;
    public IReadOnlyList<T> Values => _values ?? [];

    public bool HasValues
    {
        get
        {
            if (_values == null) return false;
            
            Debug.Assert(_values.Count > 0);
                
            return true;

        }
    }
    
    public IEnumerable<KeyValuePair<char, SearchTrie<T>>> Children => _children ?? [];

    public void Add(string key, T value)
    {
        Add(key, key, value);
    }
    
    private void Add(string fullKey, ReadOnlySpan<char> key, T value)
    {
        if (key.Length == 0)
        {
            _key = fullKey; // TODO maybe only on first add value? Idk?
            
            AddValue(value);
            
            return;
        }
        
        _children ??= new();

        if (!_children.TryGetValue(GetKeyChar(key), out var node))
        {
            node = new SearchTrie<T>();
            
            _children.Add(GetKeyChar(key), node);
        }
        
        node.Add(fullKey, key.Slice(1), value);
    }
    
    public IReadOnlyList<T> Get(ReadOnlySpan<char> key)
    {
        return GetNode(key)?._values ?? [];
    }

    public SearchTrie<T>? GetNode(ReadOnlySpan<char> key)
    {
        if(key.Length == 0) return this;
        
        if(_children == null) return null;
        if(!_children.TryGetValue(GetKeyChar(key), out var node)) return null;
        
        return node.GetNode(key.Slice(1));
    }
    
    private void AddValue(T value)
    {
        _values ??= new();
        
        _values.Add(value);
    }
    
    public static char GetKeyChar(ReadOnlySpan<char> key)
    {
        return char.ToLowerInvariant(key[0]);
    }
}