using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using ReMemory.Commands;

namespace ReMemory.UI.ViewModels;

public class ItemViewModel : ViewModelBase
{
    public Geometry? Icon { get; set; }
    
    public ReMemoryCommand Command { get; set; }

    public ItemViewModel():
        this(new DummyCommand())
    {
    }
    
    public ItemViewModel(ReMemoryCommand command)
    {
        Command = command;
        
        LoadIcon();
    }

    private void LoadIcon()
    {
        if (Application.Current == null)
        {
            return;
        }

        if (Command.Icon == null)
        {
            return;
        }
        
        if(!Application.Current.TryFindResource(Command.Icon, out var value))
        {
            return;
        }

        if (value is not Geometry icon)
        {
            return;
        }
        
        Icon = icon;
    }
}