namespace ReMemory.Utils.Tests;

[TestClass]
public sealed class SearchTrieTest
{
    [TestMethod]
    public void Test_StoreAndRetrieve()
    {
        var trie = new SearchTrie<int>();
        
        trie.Add("test", 12);
        
        Assert.AreEqual(12, trie.Get("test").Single());
    }
    
    [TestMethod]
    public void Test_StoreAndRetrieve_MultipleSameKey()
    {
        var trie = new SearchTrie<int>();
        
        trie.Add("test", 12);
        trie.Add("test", 8);
        trie.Add("test", 24);
        
        Assert.HasCount(3, trie.Get("test"));
        
        Assert.AreEqual(12, trie.Get("test")[0]);
        Assert.AreEqual(8, trie.Get("test")[1]);
        Assert.AreEqual(24, trie.Get("test")[2]);
    }
    
    [TestMethod]
    public void Test_StoreAndRetrieve_DifferentKeys()
    {
        var trie = new SearchTrie<int>();
        
        trie.Add("test1", 12);
        trie.Add("test2", 8);
        trie.Add("test3", 24);
        
        Assert.HasCount(1, trie.Get("test1"));
        Assert.HasCount(1, trie.Get("test2"));
        Assert.HasCount(1, trie.Get("test3"));
        
        Assert.AreEqual(12, trie.Get("test1")[0]);
        Assert.AreEqual(8, trie.Get("test2")[0]);
        Assert.AreEqual(24, trie.Get("test3")[0]);
    }
}