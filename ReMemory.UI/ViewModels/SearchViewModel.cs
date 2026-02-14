using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;
using Avalonia.Collections;
using CommunityToolkit.Mvvm.Input;
using ReMemory.Commands;
using ReMemory.Query;
using ReMemory.UI.Models;

namespace ReMemory.UI.ViewModels;

public partial class SearchViewModel : ViewModelBase
{
    private readonly ReMemoryDesktopApplication? _application;
    private readonly List<ItemViewModel> _allItems;

    public string Query
    {
        get;
        set
        {
            if(field == value) return;
            
            field = value;
            
            OnPropertyChanged();
            UpdateFilter();
        }
    } = "";
    public ItemViewModel[] Items
    {
        get;
        set
        {
            if(field == value) return;

            field = value;
            
            OnPropertyChanged();
        }
    } = [];
    public ItemViewModel? SelectedItem
    {
        get;
        set
        {
            if(field == value) return;

            field = value;
            
            OnPropertyChanged();
        }
    }

    public SearchViewModel()
    {
        _allItems = [
            new ItemViewModel(new DummyCommand()),
            new ItemViewModel(new DummyCommand()),
            new ItemViewModel(new DummyCommand())
        ];
        
        UpdateFilter();
    } 
    
    public SearchViewModel(ReMemoryDesktopApplication application)
    {
        _application = application;
        
        _allItems = application.Commands.Select(command => new ItemViewModel(command)).ToList();

        UpdateFilter();
    }

    private void UpdateFilter()
    {
        var selected = SelectedItem;
        
        var query = ReMemoryQuery.Parse(Query);
        
        var filtered = string.IsNullOrWhiteSpace(Query)
            ? _allItems
            : _allItems.Where(x =>
                x.Command.Matches(Query))
                .ToList();

        if (_application != null)
        {
            foreach (var provider in _application.CommandProviders)
            {
                filtered.AddRange(provider.GetCommands(query).Select(x => new ItemViewModel(x)));
            }
        }

        Items = filtered.ToArray();

        if (Items.Contains(SelectedItem))
        {
            SelectedItem = selected;
        }
        else
        {
            SelectedItem = Items.FirstOrDefault();
        }
    }

    [RelayCommand]
    private async Task MinimizeWindow()
    {
        if(_application == null) return;
        
        await _application.HideWindowAsync();
    }

    public async Task ExecuteSelectedCommand()
    {
        if(SelectedItem == null) return;
        if(_application == null) return;
        
        await _application.Execute(SelectedItem.Command);
        
        Query = "";
    }
}