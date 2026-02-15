using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using ReMemory.UI.Models;
using ReMemory.UI.Views;

namespace ReMemory.UI.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private ReMemoryDesktopApplication? _application;
    
    public SearchViewModel Search { get; set; }

    public MainWindowViewModel()
    {
        Search = new();
    }

    public MainWindowViewModel(ReMemoryDesktopApplication app)
    {
        _application = app;
        Search = new SearchViewModel(app);
    }

    [RelayCommand]
    private async Task MinimizeApplication()
    {
        if(_application == null) return;
        
        await _application.HideWindowAsync();
    }
}