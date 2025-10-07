using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Practca5.Data;
using Practca5.Views;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System;

namespace Practca5;

public partial class BasketUser : UserControl
{
    public BasketUser()
    {
        InitializeComponent();
        LoadBasket();
    }

    public void LoadBasket()
    {
        var user = Session.CurrentLogin.User;
        if (user == null)
        {
            BasketGrid.ItemsSource = new List<Basket>();
            return;
        }
        var baskets = App.DbContext.Baskets
            .Where(b => b.UserId == user.UserId)
            .Include(x => x.Item)
            .Include(y => y.User).ToList();

        BasketGrid.ItemsSource = baskets;
        
    }

    private async void CountTextBox_LostFocus(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is TextBox textBox && textBox.DataContext is Basket basket)
        {
            
            if (int.TryParse(textBox.Text, out int newCount) && newCount > 0)
            {
                
                var basketInDb = App.DbContext.Baskets.FirstOrDefault(b => b.IdBasket == basket.IdBasket);
                if (basketInDb != null)
                {
                    basketInDb.Count = newCount;
                    await App.DbContext.SaveChangesAsync();
                    LoadBasket(); 
                }
            }
            else
            {
                
                textBox.Text = (basket.Count ?? 1).ToString();
            }
        }
    }
    private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var user = Session.CurrentLogin?.User;
        if (user == null)
            return;

        var baskets = App.DbContext.Baskets
            .Where(b => b.UserId == user.UserId)
            .Include(b => b.Item)
            .ToList();

        if (!baskets.Any())
            return;

        
        decimal total = baskets.Sum(b => (decimal)(b.Item.Price * (b.Count ?? 0)));

        
        var order = new Order
        {
            UserId = user.UserId,
            OrderDate = DateTime.Now,
            Status = "Зарезервирован",
            TotalAmount = total
        };

        
        App.DbContext.Orders.Add(order);
        await App.DbContext.SaveChangesAsync(); 

        
      
        foreach (var basket in baskets)
        {
            if (basket.Item != null)
            {
                int count = basket.Count ?? 1;
                if (basket.Item.StockQuantity < count)
                    basket.Item.StockQuantity = 0; 
                else
                    
                basket.Item.StockQuantity -= basket.Count ?? 1;

                App.DbContext.OrderItems.Add(new OrderItem
                {
                    OrderId = order.OrderId,
                    ItemId = basket.ItemId ?? 0,
                    Quantity = basket.Count ?? 1,
                    PriceAtOrder = (decimal)(basket.Item.Price ?? 0)
                });
            }
        }

        App.DbContext.Baskets.RemoveRange(baskets);

       
        await App.DbContext.SaveChangesAsync();

        
        LoadBasket();

        
    }

  
}