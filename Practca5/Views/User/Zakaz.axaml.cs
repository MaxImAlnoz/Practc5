using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Practca5.Data;
using Practca5.Views;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Practca5;

public partial class Zakaz : UserControl
{
    public Zakaz()
    {
        InitializeComponent();
        ShowDg();
    }

    private void ShowDg()
    {
       
        var user = Session.CurrentLogin?.User;
        if (user == null)
        {
            OrdersGrid.ItemsSource = new List<Order>();
            return;
        }

        
        var orders = App.DbContext.Orders
            .Where(o => o.UserId == user.UserId)
            .ToList();

        bool Changed = false;
        foreach (var order in orders)
        {
            if (order.Status == "Зарезервирован" &&
                (DateTime.UtcNow - order.OrderDate).TotalDays >= 2)
            {
                order.Status = "Выполнен"; 
                Changed = true;
            }
        }


        if (Changed)
        {
            App.DbContext.SaveChanges();
        }

        
        var displayOrders = orders.OrderByDescending(o => o.OrderDate).ToList();
        OrdersGrid.ItemsSource = displayOrders;
    }

}