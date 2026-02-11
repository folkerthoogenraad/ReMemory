using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using Avalonia.Collections;
using CommunityToolkit.Mvvm.Input;
using ReMemory.Commands;
using ReMemory.UI.Models;

namespace ReMemory.UI.ViewModels;

public partial class SearchViewModel : ViewModelBase
{
    private readonly List<ItemViewModel> _allItems;
    private readonly ReMemoryDesktopApplication _app;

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
    
    public SearchViewModel(ReMemoryDesktopApplication app)
    {
        _app = app;
        
        _allItems = app.Commands.Select(command => new ItemViewModel(command)).ToList();

        UpdateFilter();
    }

    private void UpdateFilter()
    {
        var selected = SelectedItem;
        
        var filtered = string.IsNullOrWhiteSpace(Query)
            ? _allItems
            : _allItems.Where(x =>
                x.Command.Matches(Query));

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
    private void MinimizeWindow()
    {
        _app.HideWindow();
    }

    public void ExecuteSelectedCommand()
    {
        if(SelectedItem == null) return;
        
        _app.Execute(SelectedItem.Command);
        
        Query = "";
    }
}