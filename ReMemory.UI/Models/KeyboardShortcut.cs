using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using SharpHook.Data;

namespace ReMemory.UI.Models;

public class KeyboardShortcut : IParsable<KeyboardShortcut>
{
    public static readonly KeyboardShortcut None = new() { Trigger = KeyCode.VcUndefined, AdditionalKeys = [] }; 
    
    public required KeyCode Trigger { get; init; }
    public required KeyCode[] AdditionalKeys { get; init; }
    
    public static KeyboardShortcut Parse(string s, IFormatProvider? provider = null)
    {
        if (!TryParse(s, provider, out var result))
        {
            throw new Exception("Failed to parse keyboard shortcut.");
        }
        
        return result;
    }

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out KeyboardShortcut result)
    {
        result = null;
        
        if(s == null) return false;
        
        string[] parts = s.Split("+");
        
        var trigger = parts.Select(short.Parse).Select(x => (KeyCode)x).Last();
        var additionalKeys = parts.Select(short.Parse).Select(x => (KeyCode)x).Take(parts.Length - 1).ToArray();
        
        result = new KeyboardShortcut()
        {
            Trigger = trigger,
            AdditionalKeys = additionalKeys
        };
        
        return true;
    }
}