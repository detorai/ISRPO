using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using System;
using System.IO;
using WhereIsMyMind.Models;

namespace WhereIsMyMind;

public partial class ProductCard : UserControl
{
    public int ProductId { get; private set; }
    public ProductCard()
    {
        InitializeComponent();
    }

    public void SetData(Product product)
    {
        try
        {
            ProductId = product.ProductId;
            txtProductId.Text = product.ProductId.ToString();

            txtName.Text = $"{product.Category?.CategoryName}: {product.ProductName}";
            txtDescription.Text = product.Description ?? "Нет описания";
            txtProducer.Text = $"Производитель: {product.Manufacturer?.ManufacturerName ?? "Не указан"}";
            txtSupplier.Text = $"Поставщик: {product.Supplier?.SupplierName ?? "Не указан"}";
            txtUnit.Text = $"Ед. изм.: {product.Unit ?? "шт"}";

            txtStock.Text = $"Количество на складе: {product.Quantity}";
            txtStock.Foreground = product.Quantity == 0
                ? new SolidColorBrush(Colors.LightBlue)
                : new SolidColorBrush(Colors.Black);

            LoadImage(product.PhotoPath);

            if (product.Discount > 0)
            {
                decimal discountedPrice = product.Price * (1 - (product.Discount / 100m));

                txtOldPrice.Text = $"{product.Price:C}";
                txtOldPrice.IsVisible = true;
                txtFinalPrice.Text = $"{discountedPrice:C}";
                txtDiscount.Text = $"{product.Discount}%";
                txtDiscount.IsVisible = true;

                if (product.Discount > 15)
                {
                    MainBorder.Background = new SolidColorBrush(Color.Parse("#2E8B57"));
                }
            }
            else
            {
                txtOldPrice.IsVisible = false;
                txtFinalPrice.Text = $"{product.Price:C}";
                txtDiscount.IsVisible = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка загрузки товара: {ex.Message}");
        }
    }

    private void LoadImage(string photoPath)
    {
        try
        {
            if (!string.IsNullOrEmpty(photoPath))
            {
                string imagePath = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Assets", 
                    photoPath
                );

                if (System.IO.File.Exists(imagePath))
                {
                    imgPhoto.Source = new Avalonia.Media.Imaging.Bitmap(imagePath);
                    return;
                }
            }

            string defaultImagePath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Assets",
                "picture.png"
            );

            if (System.IO.File.Exists(defaultImagePath))
            {
                imgPhoto.Source = new Avalonia.Media.Imaging.Bitmap(defaultImagePath);
            }
            else
            {
                imgPhoto.Source = null;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка загрузки изображения: {ex.Message}");
            imgPhoto.Source = null;
        }
    }
}
