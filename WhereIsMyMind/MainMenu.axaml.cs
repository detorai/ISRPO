using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using System.Threading.Tasks;
using WhereIsMyMind.Context;
using WhereIsMyMind.Models;

namespace WhereIsMyMind;

public partial class MainMenu : Window
{
    private User? _currentUser;
    public MainMenu()
    {
        InitializeComponent();
        _currentUser = UserData.CurrentUser;
        UpdateUserInfo();
        ConfigureAccessByRole();
    }

    private void UpdateUserInfo()
    {
        if (_currentUser != null)
        {
            string roleName = _currentUser.Role?.RoleName ?? "Без роли";
            txtUserInfo.Text = $"{_currentUser.Name}";
        }
        else
        {
            txtUserInfo.Text = "Гость";
        }
    }

    private void ConfigureAccessByRole()
    {
        if (_currentUser == null) 
        {
            btnOrders.IsVisible = false;
            btnAddProduct.IsVisible = false;
            btnAddOrder.IsVisible = false;
            return;
        }

        string role = _currentUser.Role?.RoleName ?? "";

        switch (role)
        {
            case "Администратор":
                btnOrders.IsVisible = true;
                btnAddProduct.IsVisible = true;
                btnAddOrder.IsVisible = true;
                break;

            case "Менеджер":
                btnOrders.IsVisible = true;
                btnAddProduct.IsVisible = false;
                btnAddOrder.IsVisible = true;
                break;

            default:
                btnOrders.IsVisible = false;
                btnAddProduct.IsVisible = false;
                btnAddOrder.IsVisible = false;
                break;
        }
    }

    private void btnLogout_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        UserData.CurrentUser = null;

        var authWindiow = new MainWindow();
        authWindiow.Show();
        this.Close();
    }

    private async void btnProducts_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        await OpenProductsWindow();
    }

    private async void btnOrders_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        await OpenOrdersWindow();
    }

    private async void btnAddProduct_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        await OpenProductEditWindow(null);
    }

    private async void btnAddOrder_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        await OpenOrderEditWindow(null);
    }

    private async Task OpenProductsWindow()
    {
        var productsWindow = new ProductsWindow();
        await productsWindow.ShowDialog(this);
    }

    private async Task OpenOrdersWindow()
    {
        var ordersWindow = new OrdersWindow();
        await ordersWindow.ShowDialog(this);
    }

    private async Task OpenProductEditWindow(int? productId)
    {
        var editWindow = new ProductEditWindow(productId);
        await editWindow.ShowDialog(this);
    }

    private async Task OpenOrderEditWindow(int? orderId)
    {
        var editWindow = new OrderEditWindow();
        await editWindow.ShowDialog(this);
    }
}