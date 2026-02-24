using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using WhereIsMyMind.Context;

namespace WhereIsMyMind;

public partial class GuestWindow : Window
{
    public GuestWindow()
    {
        InitializeComponent();
        LoadProducts();
    }

    private void btnBack_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var authWindow = new MainWindow();
        authWindow.Show();
        this.Close();
    }
    private void LoadProducts()
    {
        using var context = Helper.Create();
        var products = context.Products
            .Include(p => p.Category)
            .Include(p => p.Manufacturer)
            .Include(p => p.Supplier)
            .ToList();

        ProductsContainer.Items.Clear();

        foreach (var product in products)
        {
            var card = new ProductCard();
            card.SetData(product);
            ProductsContainer.Items.Add(card);
        }
    }
}