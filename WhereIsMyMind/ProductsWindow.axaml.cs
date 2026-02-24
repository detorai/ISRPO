using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WhereIsMyMind.Context;
using WhereIsMyMind.Models;

namespace WhereIsMyMind;

public partial class ProductsWindow : Window
{
    private List<Product> _allProducts = new();
    public ProductsWindow()
    {
        InitializeComponent();
        ConfigureFiltersVisibility();

        txtSearch.TextChanged += (s, e) => ApplyFilters();
        cmbSort.SelectionChanged += (s, e) => ApplyFilters();
        cmbSupplierFilter.SelectionChanged += (s, e) => ApplyFilters();

        LoadSuppliers();
        LoadProducts();
    }
    private void ConfigureFiltersVisibility()
    {
        var currentUser = UserData.CurrentUser;

        if (currentUser == null)
        {
            panelFilters.IsVisible = false;
            return;
        }

        string role = currentUser.Role?.RoleName ?? "";
        panelFilters.IsVisible = (role == "Администратор" || role == "Менеджер");
    }

    private async void LoadSuppliers()
    {
        try
        {
            using var context = Helper.Create();
            var suppliers = await context.Suppliers.ToListAsync();

            cmbSupplierFilter.Items.Clear();

            var allItem = new ComboBoxItem();
            allItem.Content = "Все поставщики";
            allItem.Tag = 0;
            cmbSupplierFilter.Items.Add(allItem);

            
            foreach (var supplier in suppliers)
            {
                var item = new ComboBoxItem();
                item.Content = supplier.SupplierName;  
                item.Tag = supplier.SupplierId;                
                cmbSupplierFilter.Items.Add(item);
            }

            cmbSupplierFilter.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            await ShowMessage("Ошибка", $"Не удалось загрузить поставщиков: {ex.Message}", true);
        }
    }

    private async void LoadProducts()
    {
        try
        {
            var context = Helper.Create();
            _allProducts = await context.Products
                .Include(p => p.Category)
                .Include(p => p.Manufacturer)
                .Include(p => p.Supplier)
                .ToListAsync();

            ApplyFilters();
        }
        catch (Exception ex)
        {
            await ShowMessage("Ошибка", $"Не удалось загрузить товары: {ex.Message}", true);
        }
    }

    private void ApplyFilters()
    {
        try
        {
            var filteredProducts = _allProducts.AsEnumerable();

            string searchText = txtSearch.Text?.ToLower() ?? "";
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                filteredProducts = filteredProducts.Where(p =>
                    (p.ProductName?.ToLower().Contains(searchText) ?? false) ||
                    (p.Description?.ToLower().Contains(searchText) ?? false) ||
                    (p.Category?.CategoryName?.ToLower().Contains(searchText) ?? false) ||
                    (p.Manufacturer?.ManufacturerName?.ToLower().Contains(searchText) ?? false) ||
                    (p.Supplier?.SupplierName?.ToLower().Contains(searchText) ?? false)
                );
            }

            if (cmbSupplierFilter.SelectedItem is ComboBoxItem selectedItem)
            {
                int supplierId = (int)selectedItem.Tag;
                if (supplierId > 0)
                {
                    filteredProducts = filteredProducts.Where(p => p.SupplierId == supplierId);
                }
            }

            string sortOption = (cmbSort.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Без сортировки";

            switch (sortOption)
            {
                case "По возрастанию остатка":
                    filteredProducts = filteredProducts.OrderBy(p => p.Quantity);
                    break;
                case "По убыванию остатка":
                    filteredProducts = filteredProducts.OrderByDescending(p => p.Quantity);
                    break;
            }

            DisplayProducts(filteredProducts.ToList());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка фильтрации: {ex.Message}");
        }
    }

    private void DisplayProducts(List<Product> products)
    {
        ProductsContainer.Items.Clear();

        foreach (var product in products)
        {
            var card = new ProductCard();
            card.SetData(product);

            card.PointerPressed += (s, e) =>
            {
                if (UserData.CurrentUser?.Role?.RoleName == "Администратор")
                {
                    OpenEditWindow(product.ProductId);
                }
            };

            ProductsContainer.Items.Add(card);
        }

        txtTotalProducts.Text = $"Всего товаров: {products.Count}";
    }

    private async void OpenEditWindow(int productId)
    {
        var editWindow = new ProductEditWindow(productId);
        editWindow.Closed += (s, e) => LoadProducts();
        await editWindow.ShowDialog(this);
    }

    private async Task ShowMessage(string title, string message, bool isError)
    {
        var msgWindow = new Window
    {
        Title = title,
        Width = 300,
        Height = 150,
        WindowStartupLocation = WindowStartupLocation.CenterScreen, 
        CanResize = false,
        Background = isError ? 
            new SolidColorBrush(Color.Parse("#FFE6B0B0")) : 
            new SolidColorBrush(Color.Parse("#FFB0E6B0"))
    };

    var panel = new StackPanel { Margin = new Thickness(10) };

    panel.Children.Add(new TextBlock
    {
        Text = message,
        TextWrapping = TextWrapping.Wrap,
        Margin = new Thickness(0, 20, 0, 20),
        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
    });

    var btnOk = new Button
    {
        Content = "OK",
        Width = 80,
        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
    };
    
    btnOk.Click += (s, e) => msgWindow.Close();
    panel.Children.Add(btnOk);
    
    msgWindow.Content = panel;
    
    if (this.IsVisible)
    {
        await msgWindow.ShowDialog(this);
    }
    else
    {
        msgWindow.Show(); 
    }
    }
}