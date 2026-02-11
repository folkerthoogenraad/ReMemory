using System;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Platform.Storage;
using ReMemory.Commands;
using ReMemory.UI.ViewModels;

namespace ReMemory.UI.Views;

public partial class ItemView : UserControl
{
    public ItemView()
    {
        InitializeComponent();
        
        AddHandler(
            InputElement.PointerPressedEvent,
            InputElement_OnPointerPressed,
            RoutingStrategies.Bubble);
    }

    private async void InputElement_OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        // This doesn't work on linux...
        if(DataContext is not ItemViewModel model) return;
        if(model.Command is not FileCommand file) return;
        
        var l = TopLevel.GetTopLevel(this);

        if (l == null)
        {
            Console.WriteLine("Uh oh! No top level! :(");
            return;
        }

        var f = await l.StorageProvider.TryGetFileFromPathAsync(file.Path);
        
        if (!File.Exists(file.Path))
        {
            Console.WriteLine("Uh oh! This should have existed.");
            return;
        }
        
        var data = new DataTransfer();
        data.Add(DataTransferItem.CreateFile(f));
        
        await DragDrop.DoDragDropAsync(e, data, DragDropEffects.Copy);
    }
}