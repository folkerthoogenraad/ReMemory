using System;
using System.Collections.Generic;
using Avalonia.Vulkan;
using SharpHook.Data;

namespace ReMemory.UI.Models.Settings;

public class ReMemoryApplicationConfiguration
{
    // Converters
    private static readonly Func<string, bool> BoolConverter = static s => s == "true";
    private static readonly Func<string, ReMemoryWindowOpenLocation> WindowOpenLocationConverter = static s =>
    {
        if(Enum.TryParse<ReMemoryWindowOpenLocation>(s, out var result)) return result;
        
        return ReMemoryWindowOpenLocation.Default;
    };
    private static readonly Func<string, ReMemoryWindowOpenScreen> ReMemoryScreenConverter = static s =>
    {
        if(Enum.TryParse<ReMemoryWindowOpenScreen>(s, out var result)) return result;
        
        return ReMemoryWindowOpenScreen.Default;
    };
    
    public static bool EnableGlobalInputHook => ReMemoryConfiguration.GetValue(nameof(EnableGlobalInputHook), BoolConverter, true);
    
    public static KeyboardShortcut KeyboardShortcutOpen => ReMemoryConfiguration.GetValue(nameof(KeyboardShortcutOpen), new KeyboardShortcut() { Trigger = KeyCode.VcSpace, AdditionalKeys = [KeyCode.VcLeftShift, KeyCode.VcLeftControl]});
    
    public static ReMemoryWindowOpenScreen WindowOpenScreen => ReMemoryConfiguration.GetValue(nameof(WindowOpenScreen), ReMemoryScreenConverter, ReMemoryWindowOpenScreen.Default);
    public static ReMemoryWindowOpenLocation WindowOpenLocation => ReMemoryConfiguration.GetValue(nameof(WindowOpenLocation), WindowOpenLocationConverter, ReMemoryWindowOpenLocation.Default);
}