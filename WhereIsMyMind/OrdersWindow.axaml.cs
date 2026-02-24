using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using WhereIsMyMind.Context;

namespace WhereIsMyMind;

public partial class OrdersWindow : Window
{
    public OrdersWindow()
    {
        InitializeComponent();
        LoadOrders();
    }
    private async void LoadOrders()
    {
        using var context = Helper.Create();

        var orders = await context.Orders
                .Include(o => o.Status)
                .Include(o => o.Address)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .ToListAsync();


        OrdersContainer.Items.Clear();

        foreach (var order in orders)
        {
            var card = new OrderCard();
            card.SetData(order);
            OrdersContainer.Items.Add(card);
        }
    }
}