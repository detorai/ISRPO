using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WhereIsMyMind.Context;
using WhereIsMyMind.Models;

namespace WhereIsMyMind;

public partial class ProductEditWindow : Window
{
    private Product? _currentProduct;
    private string? _selectedImagePath;
    private int? _productId;

    public ProductEditWindow() : this(null)
    {
    }

    public ProductEditWindow(int? productId = null)
    {
        InitializeComponent();

        _productId = productId;


        _ = LoadComboBoxDataAsync();

        if (productId.HasValue)
        {
            txtWindowTitle.Text = "Редактирование товара";
            btnDelete.IsVisible = true;
            _ = LoadProductAsync(productId.Value);
        }
    }

    private async Task LoadComboBoxDataAsync()
    {
        try
        {
            var context = Helper.Create();

            var categories = await context.Categories.ToListAsync();
            cmbCategory.Items.Clear();

            foreach (var category in categories)
            {
                var item = new ComboBoxItem
                {
                    Content = category.CategoryName,
                    Tag = category.CategoryId                  
                };
                cmbCategory.Items.Add(item);
            }

            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;

            var manufacturers = await context.Manufacturers.ToListAsync();
            cmbManufacturer.Items.Clear();

            foreach (var manufacturer in manufacturers)
            {
                var item = new ComboBoxItem
                {
                    Content = manufacturer.ManufacturerName,
                    Tag = manufacturer.ManufacturerId
                };
                cmbManufacturer.Items.Add(item);
            }

            if (cmbManufacturer.Items.Count > 0)
                cmbManufacturer.SelectedIndex = 0;

            var suppliers = await context.Suppliers.ToListAsync();
            cmbSupplier.Items.Clear();

            foreach (var supplier in suppliers)
            {
                var item = new ComboBoxItem
                {
                    Content = supplier.SupplierName,
                    Tag = supplier.SupplierId
                };
                cmbSupplier.Items.Add(item);
            }

            if (cmbSupplier.Items.Count > 0)
                cmbSupplier.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            await ShowMessage("Ошибка", $"Не удалось загрузить справочники: {ex.Message}", true);
        }
    }

    private async Task LoadProductAsync(int productId)
    {
        try
        {
            var context = Helper.Create();
            _currentProduct = await context.Products
                .Include(p => p.Category)
                .Include(p => p.Manufacturer)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.ProductId == productId);

            if (_currentProduct != null)
            {
                txtProductName.Text = _currentProduct.ProductName;
                txtArticle.Text = _currentProduct.Article;
                txtDescription.Text = _currentProduct.Description;
                txtPrice.Text = _currentProduct.Price.ToString();
                txtDiscount.Text = _currentProduct.Discount.ToString();
                txtQuantity.Text = _currentProduct.Quantity.ToString();
                txtUnit.Text = _currentProduct.Unit;
   
                if (_currentProduct.CategoryId !=null && cmbCategory.ItemsSource != null)
                {
                    var categoryList = cmbCategory.ItemsSource as System.Collections.IEnumerable;
                    foreach (var item in categoryList!)
                    {
                        if (item is Category cat && cat.CategoryId == _currentProduct.CategoryId)
                        {
                            cmbCategory.SelectedItem = item;
                            break;
                        }
                    }
                }

                if (_currentProduct.ManufacturerId !=null && cmbManufacturer.ItemsSource != null)
                {
                    var manufacturerList = cmbManufacturer.ItemsSource as System.Collections.IEnumerable;
                    foreach (var item in manufacturerList!)
                    {
                        if (item is Manufacturer man && man.ManufacturerId == _currentProduct.ManufacturerId)
                        {
                            cmbManufacturer.SelectedItem = item;
                            break;
                        }
                    }
                }

                if (_currentProduct.SupplierId != null && cmbSupplier.ItemsSource != null)
                {
                    var supplierList = cmbSupplier.ItemsSource as System.Collections.IEnumerable;
                    foreach (var item in supplierList!)
                    {
                        if (item is Supplier sup && sup.SupplierId == _currentProduct.SupplierId)
                        {
                            cmbSupplier.SelectedItem = item;
                            break;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(_currentProduct.PhotoPath))
                {
                    string imagePath = Path.Combine(AppContext.BaseDirectory, "Assets", _currentProduct.PhotoPath);
                    if (File.Exists(imagePath))
                    {
                        imgProduct.Source = new Bitmap(imagePath);
                        _selectedImagePath = imagePath;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            await ShowMessage("Ошибка", $"Не удалось загрузить товар: {ex.Message}", true);
        }
    }


    private async void btnSelectImage_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Выберите изображение",
            AllowMultiple = false,
            Filters = new()
                {
                    new FileDialogFilter
                    {
                        Name = "Изображения",
                        Extensions = { "png", "jpg", "jpeg", "gif", "bmp" }
                    }
                }
        };

        var result = await dialog.ShowAsync(this);
        if (result != null && result.Any())
        {
            _selectedImagePath = result[0];
            imgProduct.Source = new Bitmap(_selectedImagePath);
        }
    }

    private string SaveImage(string sourcePath)
    {
        if (string.IsNullOrEmpty(sourcePath)) return string.Empty;

        try
        {
            var fileInfo = new FileInfo(sourcePath);
            string fileName = $"{Guid.NewGuid()}{fileInfo.Extension}";
            string destPath = Path.Combine(AppContext.BaseDirectory, "Assets", fileName);

            Directory.CreateDirectory(Path.GetDirectoryName(destPath)!);
            File.Copy(sourcePath, destPath, true);

            return fileName;
        }
        catch
        {
            return string.Empty;
        }
    }


    private async void btnSave_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (!ValidateFields()) return;

        try
        {
            var context = Helper.Create();
            Product product;

            if (_productId.HasValue && _currentProduct != null)
            {
                product = _currentProduct;
            }
            else
            {
                product = new Product();
                context.Products.Add(product);
            }

            product.ProductName = txtProductName.Text.Trim();
            product.Article = txtArticle.Text.Trim();
            product.Description = txtDescription.Text.Trim();
            product.Price = decimal.Parse(txtPrice.Text);
            product.Discount = decimal.Parse(txtDiscount.Text);
            product.Quantity = int.Parse(txtQuantity.Text);
            product.Unit = txtUnit.Text.Trim();

            if (cmbCategory.SelectedItem is Category category)
                product.CategoryId = category.CategoryId;

            if (cmbManufacturer.SelectedItem is Manufacturer manufacturer)
                product.ManufacturerId = manufacturer.ManufacturerId;

            if (cmbSupplier.SelectedItem is Supplier supplier)
                product.SupplierId = supplier.SupplierId;

            if (!string.IsNullOrEmpty(_selectedImagePath))
            {
                product.PhotoPath = SaveImage(_selectedImagePath);
            }

            await context.SaveChangesAsync();

            await ShowMessage("Успешно", "Товар сохранен", false);
            this.Close();
        }
        catch (Exception ex)
        {
            await ShowMessage("Ошибка", $"Не удалось сохранить: {ex.Message}", true);
        }
    }

    private async void btnDelete_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (!_productId.HasValue || _currentProduct == null) return;

        try
        {
            var context = Helper.Create();
            bool hasOrders = await context.OrderItems
                .AnyAsync(oi => oi.ProductId == _productId);

            if (hasOrders)
            {
                await ShowMessage("Ошибка", "Нельзя удалить товар, который есть в заказах", true);
                return;
            }

            context.Products.Remove(_currentProduct);
            await context.SaveChangesAsync();

            await ShowMessage("Успешно", "Товар удален", false);
            this.Close();
        }
        catch (Exception ex)
        {
            await ShowMessage("Ошибка", $"Не удалось удалить: {ex.Message}", true);
        }
    }

    private void btnCancel_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        this.Close();
    }
    private bool ValidateFields()
    {
        if (string.IsNullOrWhiteSpace(txtProductName.Text) ||
            string.IsNullOrWhiteSpace(txtArticle.Text) ||
            string.IsNullOrWhiteSpace(txtPrice.Text) ||
            string.IsNullOrWhiteSpace(txtQuantity.Text) ||
            string.IsNullOrWhiteSpace(txtUnit.Text))
        {
            ShowMessage("Ошибка", "Заполните все обязательные поля!", true);
            return false;
        }

        if (!decimal.TryParse(txtPrice.Text, out _))
        {
            ShowMessage("Ошибка", "Цена должна быть числом!", true);
            return false;
        }

        if (!decimal.TryParse(txtDiscount.Text, out _))
        {
            ShowMessage("Ошибка", "Скидка должна быть числом!", true);
            return false;
        }

        if (!int.TryParse(txtQuantity.Text, out _))
        {
            ShowMessage("Ошибка", "Количество должно быть целым числом!", true);
            return false;
        }

        return true;
    }

    private async Task ShowMessage(string title, string message, bool isError)
    {
        var msgWindow = new Window
        {
            Title = title,
            Width = 300,
            Height = 150,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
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
        await msgWindow.ShowDialog(this);
    }
}