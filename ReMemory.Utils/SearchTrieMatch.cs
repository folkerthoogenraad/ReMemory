using System.Collections;

namespace ReMemory.Utils;

public struct SearchTrieMatch<T>
{
    public required string Key { get; set; }
    public required T Value { get; set; }
}

public static class SearchTrieMatchExtensions
{
    public static IEnumerable<SearchTrieMatch<T>> Match<T>(this SearchTrie<T> tree, string key)
    {
        var parent = tree.GetNode(key);
        
        if(parent == null) yield break;

        if (parent.HasValues)
        {
            foreach (var value in parent.Values)
            {
                yield return new SearchTrieMatch<T>() { Key = parent.Key, Value = value };
            }
        }
        
        var queue = new Queue<SearchTrie<T>>();

        foreach (var child in parent.Children)
        {
            queue.Enqueue(child.Value);
        }

        while (queue.TryDequeue(out var child))
        {
            if (child.HasValues)
            {
                foreach (var value in child.Values)
                {
                    yield return new SearchTrieMatch<T>() { Key = child.Key, Value = value };
                }
            }
            
            foreach (var subchild in child.Children)
            {
                queue.Enqueue(subchild.Value);
            }
        }
    }
}