using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using Microsoft.EntityFrameworkCore;
using Practca5.Data;
using Practca5.Views;
using System.Linq;

namespace Practca5;

public partial class ItemsForUser : UserControl
{
    public ItemsForUser()
    {
        InitializeComponent();
        App.DbContext.Items.ToList();

        var items = App.DbContext.Items.ToList();
        ItemsGrid.ItemsSource = items;



    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var user = Session.CurrentLogin.User;
        if (user == null) {return; }
        if (sender is Button button && button.DataContext is Item item)
        {
            try
            {
                var existing = App.DbContext.Baskets
               .FirstOrDefault(b => b.UserId == user.UserId && b.ItemId == item.IdItem);

                if (existing != null)
                {
                    
                    existing.Count = (existing.Count ?? 0) + 1;
                }
                else
                {

                    App.DbContext.Baskets.Add(new Basket
                    {
                        UserId = user.UserId,
                        ItemId = item.IdItem,
                        Count = 1
                    });
                }

                App.DbContext.SaveChanges();
                var mainWindow = this.FindAncestorOfType<MainWindow>();
                if (mainWindow?.Content is BasketUser basketView)
                {
                    basketView.LoadBasket();
                }
            }
            catch
            {
                System.Diagnostics.Debug.WriteLine("Error");
            }
        }
    }
}