using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using ReMemory.UI.ViewModels;

namespace ReMemory.UI.Views;

public partial class SearchView : UserControl
{
    public SearchView()
    {
        InitializeComponent();
        
        AttachedToVisualTree += OnAttachedToVisualTree;
        
        // To get text input events, otherwise they are handled by the textbox.
        SearchBox.AddHandler(
                InputElement.TextInputEvent,
                SearchBox_OnTextInput,
                RoutingStrategies.Tunnel);
    }
    
    private async void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (DataContext is SearchViewModel model)
        {
            if (e.Key == Key.Enter)
            {
                await model.ExecuteSelectedCommand();
            }
            
            // TODO:" this should be automatically bound
            model.CaretIndex = SearchBox.CaretIndex;
        }
        
        if (SearchBox.IsFocused)
            return;

        // Ignore navigation / modifier keys
        if (e.KeyModifiers != KeyModifiers.None)
            return;

        if (e.Key is >= Key.A and <= Key.Z
            or >= Key.D0 and <= Key.D9
            or Key.Space
            or Key.Escape)
        {
            SearchBox.Focus();
        }
    }
    
    private void OnSearchKeyDown(object? sender, KeyEventArgs e)
    {
        Console.WriteLine("Symbol:" + e.KeySymbol);
        
        if (!SearchBox.IsFocused)
            return;

        if (ListBox.ItemCount > 0 && (e.Key == Key.Up || e.Key == Key.Down))
        {
            if (ListBox.SelectedIndex < 0)
            {
                ListBox.SelectedIndex = 0;
            }
            else
            {
                var delta = e.Key == Key.Down ? 1 : -1;
                var newIndex = ListBox.SelectedIndex + delta;

                if(newIndex < 0) newIndex += ListBox.ItemCount;
                if(newIndex >= ListBox.ItemCount) newIndex -= ListBox.ItemCount;
                
                ListBox.SelectedIndex = newIndex;
            }
            
            e.Handled = true;
        }
        else
        {
            if (ListBox.SelectedIndex < 0)
            {
                ListBox.SelectedIndex = 0;
            }
        }

        if (e.Key == Key.Escape)
        {
            if (string.IsNullOrEmpty(SearchBox.Text) && DataContext is SearchViewModel model)
            {
                model.MinimizeWindowCommand.Execute(null);
                
                return;
            }
            
            SearchBox.Text = "";
            
            if (ListBox.ItemCount > 0)
            {
                ListBox.SelectedIndex = 0;
            }
        }
    }

    private void OnAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        // Run after layout/input are ready
        Dispatcher.UIThread.Post(() =>
        {
            SearchBox?.Focus();
            SearchBox?.SelectAll();
        }, DispatcherPriority.Input);
    }

    private async void ListBox_OnDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (DataContext is SearchViewModel model)
        {
            await model.ExecuteSelectedCommand();
        }
    }

    private void SearchBox_OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (DataContext is not SearchViewModel model)
        {
            return;
        }
        
        model.CaretIndex = SearchBox.CaretIndex;
    }

    private void SearchBox_OnTextInput(object? sender, TextInputEventArgs e)
    {
        Console.WriteLine("Text:" + e.Text);
    }
}