using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform;
using Avalonia.Threading;
using ReMemory.Commands;
using ReMemory.Producers;
using ReMemory.UI.Models.Settings;

namespace ReMemory.UI.Models;

public class ReMemoryDesktopApplication
{
    private readonly Window _window;
    private readonly ReMemoryGlobalInput _input;
    
    private ReMemoryQuery? _cachedQuery = null;
    
    private List<ReMemoryCommand> _commands;
    private List<ICommandProvider> _commandProviders;
    
    public IReadOnlyList<ICommandProvider> CommandProviders => _commandProviders;
    public IReadOnlyList<ReMemoryCommand> Commands => _commands;
    public Window MainWindow => _window;

    public int PrimaryCaretIndex
    {
        get;
        set
        {
            if(field == value) return;
            
            field = value;
            
            _cachedQuery = null;
            
            QueryChanged?.Invoke(Query);

        }
    }
    public string Query
    {
        get;
        set
        {
            if(field == value) return;
            
            field = value;
            
            _cachedQuery = null;
            
            QueryChanged?.Invoke(field);
        }
    }

    public ReMemoryQuery ParsedQuery
    {
        get
        {
            if(_cachedQuery != null) return _cachedQuery;
               
            _cachedQuery = ReMemoryQuery.Parse(Query);
            _cachedQuery.PrimaryCaretPosition = PrimaryCaretIndex;
            
            return _cachedQuery;
        }
    }
    
    public event Action<string>? QueryChanged;
    
    public ReMemoryDesktopApplication(Window window)
    {
        _window = window;
     
        _input = new ReMemoryGlobalInput();
        
        _input.RegisterKeyboardShortcut(ReMemoryApplicationConfiguration.KeyboardShortcutOpen, async () =>
        {
            await ShowAndActivateWindowAsync();
        });
        
        // Basic setup for obsidian as notetaking provider
        var notesOptions = new NoteProviderOptions()
        {
            RootDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/Notes",
            
            Tag = "notes",
            
            UrlPathPattern = "obsidian://open?path={0}",
            UrlEncodePathPattern = true,
        };
        
        var snippetOptions = new SnippetProviderOptions()
        {
            RootDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/Notes/Snippets",
        };
        
        _commandProviders = [
            new MathCommandProvider(),
            new TagProvider(),
            new NotesProvider(notesOptions),
            new SnippetProvider(snippetOptions),
        ];
        
        _commands = [
            OpenInBrowserCommand.CreateDefault("Google Keep", "https://keep.google.com/").SetIcon("icon_terminal"),
            OpenInBrowserCommand.CreateDefault("Google Keep (boodschappen)", "https://keep.google.com/#LIST/1VOmsFCsra8aStrVY6--pEsAYOBT4xsBHtOoDvTBjQ_0CWzw521MUd37zCaB31BXZ3pM"),
            OpenInBrowserCommand.CreateDefault("Azure Devops", "https://devops.azure.com/"),
            OpenInBrowserCommand.CreateDefault("Azure Portal", "https://portal.azure.com/").SetTags(["azure", "portal"]),

            OpenInBrowserCommand.CreateDefault("Azure Portal 2", "https://portal.azure.com/").SetTags(["azure", "something"]),

            OpenInBrowserCommand.CreateDefault("Home", Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)).SetIcon("home_regular"),
            OpenInBrowserCommand.CreateDefault("Software", Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "/Software").SetIcon("folder_regular"),

            new NowCommand(),
            
            FileCommand.CreateDefault("Logo", "/home/folkert/Software/Code/ReMemory/ReMemory.UI/Assets/rememory-logo.png"),

            new GuidCommand() { Name = "Empty guid", AutoGenerate = false, Guid = Guid.Empty },
            new GuidCommand() { Name = "Generate guid", AutoGenerate = true, Guid = Guid.NewGuid() },
        ];
        
        // Whatever.
        _commands = _commands.OrderBy(x => x.Name).ToList();
        
        foreach (var command in _commands)
        {
            command.Refresh();
        }
    }

    public async Task Execute(ReMemoryCommand command)
    {
        var context = new DesktopCommandExecutionContext(this);
        
        await command.ExecuteAsync(context);

        if (!context.KeepOpen)
        {
            await HideWindowAsync();
        }
        
        if (!context.KeepQuery)
        {
            Query = "";
        }
    }

    public async Task HideWindowAsync()
    {
        if (Dispatcher.UIThread.CheckAccess())
        {
            HideWindowInternal();
        }
        else
        {
            await Dispatcher.UIThread.InvokeAsync(HideWindowInternal);
        }
        
        
    }
    
    public async Task ShowAndActivateWindowAsync()
    {
        if (Dispatcher.UIThread.CheckAccess())
        {
            ShowAndActivateWindowInternal();
        }
        else
        {
            await Dispatcher.UIThread.InvokeAsync(ShowAndActivateWindowInternal);
        }
    }

    private void HideWindowInternal()
    {
        _window.Hide();
    }

    private void ShowAndActivateWindowInternal()
    {
        var screen = GetScreenForWindowActivation();
        var position = GetWindowPositionForActivation(screen);
        
        _window.Position = position;
        
        _window.Show();
        _window.Activate();
    }

    private PixelPoint GetWindowPositionForActivation(Screen? screen)
    {
        var safeMargin = new PixelPoint(32, 32);
        
        // Fallback.
        if(screen == null) return safeMargin;

        var screenBounds = screen.Bounds;
        var windowSize = _window.ClientSize;
        
        var config = ReMemoryApplicationConfiguration.WindowOpenLocation;

        if (config == ReMemoryWindowOpenLocation.Center)
        {
            return screenBounds.Center - new PixelPoint((int)windowSize.Width / 2, (int)windowSize.Height / 2);
        }
        
        if (config == ReMemoryWindowOpenLocation.NearCursor)
        {
            int x = (int)_input.MousePosition.X + 1;
            int y = (int)_input.MousePosition.Y + 1;
            
            if(x < screenBounds.X + safeMargin.X) x = screenBounds.X + safeMargin.X;
            if(y < screenBounds.Y + safeMargin.Y) y = screenBounds.Y + safeMargin.Y;
            
            if(x > screenBounds.Right - (int)windowSize.Width - safeMargin.X) x = screenBounds.Right - (int)windowSize.Width - safeMargin.X;
            if(y > screenBounds.Bottom - (int)windowSize.Height - safeMargin.Y) y = screenBounds.Bottom - (int)windowSize.Height - safeMargin.Y;
            
            return new PixelPoint(x, y);
        }
        
        // Fallback: top left!
        return screenBounds.TopLeft + safeMargin;
    }

    private Screen? GetScreenForWindowActivation()
    {
        var config = ReMemoryApplicationConfiguration.WindowOpenScreen;

        if (config == ReMemoryWindowOpenScreen.Active)
        {
            var position = new PixelPoint((int)_input.MousePosition.X, (int)_input.MousePosition.Y);
            var screen = _window.Screens.ScreenFromPoint(position);
            
            return screen;
        }
        
        int index = (int)config - 1;
            
        if(index >= _window.Screens.ScreenCount) return _window.Screens.Primary;
            
        return _window.Screens.All[index];
    }
}