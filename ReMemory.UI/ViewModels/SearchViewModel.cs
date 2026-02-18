using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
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

public partial class SearchViewModel : ViewModelBase, IDisposable
{
    private readonly ReMemoryDesktopApplication? _application;
    private readonly List<ItemViewModel> _allItems;

    public int CaretIndex
    {
        get;
        set
        {
            if(field == value) return;
            
            field = value;
            
            if (_application != null)
            {
                _application.PrimaryCaretIndex = value;
            }
            
            OnPropertyChanged();
            UpdateFilter();
        }
    } = 0;
    
    public string Query
    {
        get;
        set
        {
            if(field == value) return;
            
            // This thing has a super strange two way binding with the application query. Not sure if we want to do it
            // this way tbh.
            // TODO: Make this binding better.
            
            field = value;

            if (_application != null)
            {
                _application.Query = value;
            }
            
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
        
        _application.QueryChanged += ApplicationOnQueryChanged;

        UpdateFilter();
    }

    private void ApplicationOnQueryChanged(string query)
    {
        if(_application == null) return;
        
        Query = _application.Query;
        CaretIndex = _application.PrimaryCaretIndex;
    }

    private void UpdateFilter()
    {
        var selected = SelectedItem;
        
        var query = ReMemoryQuery.Parse(Query);
        query.PrimaryCaretPosition = CaretIndex;
        
        // Console.WriteLine($"query.PrimaryCarretPosition: {query.PrimaryCaretPosition}");
        // Console.WriteLine($"The primary token is then: {query.PrimaryToken}");
        
        var filtered = _allItems.Where(x =>
                x.Command.Matches(query))
                .ToList();

        if (_application != null)
        {
            foreach (var provider in _application.CommandProviders)
            {
                var stopwatch = Stopwatch.StartNew();
                
                filtered.AddRange(provider.GetCommands(query).Select(x => new ItemViewModel(x)));
                
                stopwatch.Stop();
                
                Console.WriteLine($"{provider.GetType().FullName} => {stopwatch.Elapsed.TotalMilliseconds}ms");
            }
        }

        Items = filtered.OrderBy(x => x.Command.Priority).ThenBy(x => x.Command.Name).ToArray();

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
        
        // Console.WriteLine($"query.PrimaryCarretPosition: {_application.ParsedQuery.PrimaryCaretPosition}");
        // Console.WriteLine($"The primary token is then: {_application.ParsedQuery.PrimaryToken}");
        
        await _application.Execute(SelectedItem.Command);
    }

    public void Dispose()
    {
        if(_application == null) return;
        
        _application.QueryChanged -= ApplicationOnQueryChanged;
    }
}