using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Threading;
using SharpHook;
using SharpHook.Data;

namespace ReMemory.UI.Models;

public class ReMemoryKeyboardShortcuts : IDisposable
{
    private readonly ReMemoryDesktopApplication _app;
    private readonly IGlobalHook _hook;
    
    private HashSet<KeyCode> _pressedKeys = new();

    public ReMemoryKeyboardShortcuts(ReMemoryDesktopApplication app)
    {
        _app = app;
        _hook = new SimpleGlobalHook();
            
        _hook.KeyPressed += HookOnKeyPressed;
        _hook.KeyReleased += HookOnKeyReleased;
            
        Task.Run(_hook.RunAsync);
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
        if (pressed == KeyCode.VcSpace && _pressedKeys.Contains(KeyCode.VcLeftShift) && _pressedKeys.Contains(KeyCode.VcLeftControl))
        {
            Dispatcher.UIThread.Invoke(() =>
            {
                _app.ShowAndActivateWindow();
            });
        }
    }

    public void Dispose()
    {
        _hook.Stop();
    }
}