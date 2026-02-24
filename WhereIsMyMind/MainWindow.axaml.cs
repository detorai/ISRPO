using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using WhereIsMyMind.Context;

namespace WhereIsMyMind
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
        }

        private async void btnLogin_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            string email = txtLogin.Text?.Trim() ?? "";
            string password = txtPassword.Text?.Trim() ?? "";

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                await ShowMessage("Ошибка", "Заполните все поля!", true);
                return;
            }

            try
            {
                using var context = Helper.Create();
                var user = await context.Users
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u => u.Email == email);

                if (user != null && user.Password == password)
                {
                    await ShowMessage("Успешно", $"Добро пожаловать, {user.Name}!", false);

                    UserData.CurrentUser = user;

                    var mainMenu = new MainMenu();
                    mainMenu.Show();
                    this.Close();
                }
                else
                {
                    await ShowMessage("Ошибка", "Неверный логин или пароль!", true);
                }
            }
            catch (Exception ex)
            {
                await ShowMessage("Ошибка", $"Ошибка подключения к БД: {ex.Message}", true);
            }
        }
        

        private void btnGuest_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            UserData.CurrentUser = null;

            var guestWindow = new MainMenu();
            guestWindow.Show();
            this.Close();
        }

        private async Task ShowMessage(string title, string message, bool isError)
        {
            var msgWindow = new Window
            {
                Title = title,
                Width = 250,
                Height = 120,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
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
                Margin = new Thickness(0, 15, 0, 10),

                FontSize = 12
            });

            var btnOk = new Button
            {
                Content = "OK",
                Width = 70,
                Height = 25,

            };

            btnOk.Click += (s, e) => msgWindow.Close();
            panel.Children.Add(btnOk);

            msgWindow.Content = panel;
            await msgWindow.ShowDialog(this);
        }
    }
}