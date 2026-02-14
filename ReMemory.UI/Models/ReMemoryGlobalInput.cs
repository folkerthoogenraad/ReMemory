using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using Avalonia.Threading;
using ReMemory.UI.Models.Settings;
using SharpHook;
using SharpHook.Data;

namespace ReMemory.UI.Models;

public class ReMemoryGlobalInput : IDisposable
{
    private class KeyboardShortcutHook(ReMemoryGlobalInput input) : IDisposable
    {
        public required KeyCode Trigger { get; init; }
        public required KeyCode[] AdditionalKeys { get; init; }
        public required Action Callback { get; init; }
        
        public void Dispose()
        {
            input.RemoveKeyboardShortcut(this);
        }
    }
    
    private readonly IGlobalHook _hook;
    private readonly List<KeyboardShortcutHook> _shortcuts = new();
    
    private Vector2 _mousePosition;
    private HashSet<KeyCode> _pressedKeys = new();
    
    public IEnumerable<KeyCode> PressedKeys => _pressedKeys;
    public Vector2 MousePosition => _mousePosition;

    public ReMemoryGlobalInput()
    {
        _hook = new SimpleGlobalHook();

        _hook.KeyPressed += HookOnKeyPressed;
        _hook.KeyReleased += HookOnKeyReleased;
        _hook.MouseMoved += HookOnMouseMoved;

        // TODO this should probably not be here, but check somewhere else.
        if (ReMemoryApplicationConfiguration.EnableGlobalInputHook)
        {
            Task.Run(_hook.RunAsync);
        }
    }

    public IDisposable RegisterKeyboardShortcut(KeyboardShortcut s, Action callback)
    {
        var shortcut = new KeyboardShortcutHook(this)
        {
            Trigger = s.Trigger,
            AdditionalKeys = s.AdditionalKeys.ToArray(),
            Callback = callback
        };
        
        _shortcuts.Add(shortcut);
        
        return shortcut;
    }

    private void RemoveKeyboardShortcut(KeyboardShortcutHook shortcut)
    {
        _shortcuts.Remove(shortcut);
    }

    private void HookOnMouseMoved(object? sender, MouseHookEventArgs e)
    {
        _mousePosition = new Vector2(e.Data.X, e.Data.Y);
    }

    private void HookOnKeyPressed(object? sender, KeyboardHookEventArgs e)
    {
        _pressedKeys.Add(e.Data.KeyCode);
        
        CheckShortcuts(e.Data.KeyCode);
    }

    private void HookOnKeyReleased(object? sender, KeyboardHookEventArgs e)
    {
        _pressedKeys.Remove(e.Data.KeyCode);
    }

    private void CheckShortcuts(KeyCode pressed)
    {
        // Yes this can be just a dictionary lookup, but honestly we have only one shortcut
        // now so this is effectively free.
        foreach (var shortcut in _shortcuts)
        {
            if(shortcut.Trigger != pressed) continue;
            if (!shortcut.AdditionalKeys.All(x => _pressedKeys.Contains(x))) continue;
            
            shortcut.Callback();
        }
    }

    public void Dispose()
    {
        _hook.Stop();
    }
}