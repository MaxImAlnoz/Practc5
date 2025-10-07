using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using Microsoft.EntityFrameworkCore;
using Practca5.Data;
using System.Linq;

namespace Practca5;

public partial class UserPurchasesWindow : Window
{
    public UserPurchasesWindow(int userId, string userName)
    {
        InitializeComponent();

        Title = $"Покупки: {userName}";

        var orders = App.DbContext.Orders
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToList();


        Dispatcher.UIThread.InvokeAsync(() =>
        {
            var ordersGrid = this.FindControl<DataGrid>("OrdersGrid");
            if (ordersGrid != null)
            {
                ordersGrid.ItemsSource = orders;
            }
        });


    }
    private void ViewOrderItemsButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is Button button && button.DataContext is Order order)
        {
            
            var orderItems = App.DbContext.OrderItems
                .Where(oi => oi.OrderId == order.OrderId)
                .Include(oi => oi.Item)
                .ToList();

            var detailsWindow = new OrderDetailsWindow(order, orderItems);
            detailsWindow.Show();
        }
    }
}