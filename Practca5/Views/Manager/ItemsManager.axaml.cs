using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using Practca5.Data;
using System.Linq;

namespace Practca5;

public partial class ItemsManager : UserControl
{
    public ItemsManager()
    {
        InitializeComponent();
        LoadItems();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void LoadItems()
    {
        var items = App.DbContext.Items.ToList();
        this.FindControl<DataGrid>("ItemsGrid").ItemsSource = items;
    }

    private async void AddNewItemButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var editWindow = new EditItemWindow(new Item()); 
        var parent = this.GetVisualRoot() as Window;
        var result = await editWindow.ShowDialog<bool?>(parent);

        if (result == true)
        {
            LoadItems(); 
        }
    }

    private async void ItemsGrid_DoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
    {
        var element = e.Source as Control;
        var item = element?.DataContext as Item;
        if (item == null)
            return;
        var EditWindow = new EditItemWindow(item);
        var parent = this.GetVisualRoot() as Window;
        var result = await EditWindow.ShowDialog<bool?>(parent);
        if (result == true)
        {
            LoadItems();
        }

    }

    private async void DeleteItemButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is Button button && button.DataContext is Item item)
        {
            var confirm = new Deleter();
            confirm.FindControl<TextBlock>("MessageText").Text = $"Удалить товар '{item.NameItem}'?";
            var parent = this.GetVisualRoot() as Window;
            bool? result = await confirm.ShowDialog<bool?>(parent);

            if (result == true)
            {
                try
                {
                    App.DbContext.Items.Remove(item);
                    await App.DbContext.SaveChangesAsync();
                    LoadItems();
                }
                catch (System.Exception ex)
                {
                    var err = new Deleter();
                    err.FindControl<TextBlock>("MessageText").Text = $"Ошибка: {ex.Message}";
                    await err.ShowDialog(parent);
                }
            }
        }
    }
}