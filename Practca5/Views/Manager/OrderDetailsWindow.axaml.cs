using Avalonia.Controls;
using Practca5.Data;
using System.Collections.Generic;
using System.Linq;

namespace Practca5;

public partial class OrderDetailsWindow : Window
{
    public OrderDetailsWindow(Order order, List<OrderItem> orderItems)
    {
        InitializeComponent();

        HeaderBlock.Text = $"Заказ #{order.OrderId} от {order.OrderDate:dd.MM.yyyy}";

        
        var itemsWithTotal = orderItems.Select(oi => new
        {
            Item = oi.Item,
            Quantity = oi.Quantity,
            PriceAtOrder = oi.PriceAtOrder,
            Total = oi.Quantity * oi.PriceAtOrder
        }).ToList();

        ItemsGrid.ItemsSource = itemsWithTotal;
    }
}