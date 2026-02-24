using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using System;
using System.Linq;
using WhereIsMyMind.Models;

namespace WhereIsMyMind;

public partial class OrderCard : UserControl
{
    public int OrderId { get; private set; }
    public OrderCard()
    {
        InitializeComponent();
    }
    public void SetData(Order order)
    {
        try
        {
            OrderId = order.OrderId;


            string articleNumbers = "";
            if (order.OrderItems != null && order.OrderItems.Any())
            {
                var items = order.OrderItems.Select(oi =>
                {
                    string productArticle = oi.Product?.Article ?? "???";
                    return $"{productArticle}, {oi.Quantity}";
                });

                articleNumbers = string.Join(", ", items);
            }

            string status = order.Status?.StatusName ?? "Не указан";
            txtOrderStatus.Text = status;

            statusBorder.Background = GetStatusColor(status);

            txtDeliveryAddress.Text = order.Address?.Address1 ?? "Адрес не указан";

            txtOrderDate.Text = order.ProductDate.ToString("dd.MM.yyyy");

            txtDeliveryDate.Text = order.DeliveryDate.ToString("dd.MM.yyyy");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка загрузки заказа: {ex.Message}");
        }
    }

    private IBrush GetStatusColor(string status)
    {
        return status.ToLower() switch
        {
            "новый" => new SolidColorBrush(Color.Parse("#FFA500")), 
            "завершен" => new SolidColorBrush(Color.Parse("#2E8B57")), 
            _ => throw new NotImplementedException(),
        };
    }
}