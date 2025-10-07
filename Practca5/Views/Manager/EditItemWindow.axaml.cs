using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.IdentityModel.Tokens;
using Practca5.Data;
using System.Collections.Generic;

namespace Practca5;

public partial class EditItemWindow : Window
{
    private readonly Item _item;
    private readonly bool _isNew;

    public EditItemWindow(Item item)
    {
        InitializeComponent();
        _item = item;
        _isNew = item.IdItem == 0;

        if (!_isNew)
        {
           
            NameBox.Text = item.NameItem ?? "";
            DescBox.Text = item.Description ?? "";
            PriceBox.Text = item.Price?.ToString() ?? "";
            StockBox.Text = item.StockQuantity?.ToString() ?? "0";
            ImageBox.Text = item.ImageUrl ?? "";
        }
        else
        {
            Title = "Новый товар";
        }
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
        NameBox = this.FindControl<TextBox>("NameBox");
        DescBox = this.FindControl<TextBox>("DescBox");
        PriceBox = this.FindControl<TextBox>("PriceBox");
        StockBox = this.FindControl<TextBox>("StockBox");
        ImageBox = this.FindControl<TextBox>("ImageBox");
    }

    
    private void SaveButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(NameBox.Text))
            errors.Add("Название обязательно.");

        if (!double.TryParse(PriceBox.Text, out double price) || price <= 0)
            errors.Add("Цена должна быть положительным числом.");

        if (!int.TryParse(StockBox.Text, out int stock) || stock < 0)
            errors.Add("Количество на складе должно быть >= 0.");

        if (errors.Count > 0)
        {
            ErrorTextBlock.Text = string.Join("\n", errors);
            return;
        }

        if (ImageBox.Text.IsNullOrEmpty())
            errors.Add("Url обязвтельно");

        _item.NameItem = NameBox.Text.Trim();
        _item.Description = DescBox.Text.Trim();
        _item.Price = price;
        _item.StockQuantity = stock;
        _item.ImageUrl = ImageBox.Text.Trim();

        if (_isNew)
        {
            App.DbContext.Items.Add(_item);
        }

        App.DbContext.SaveChanges();
        Close(true);
    }

    private void CancelButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close(false);
    }

    private void ShowError(string message)
    {
        var err = new Deleter();
        err.FindControl<TextBlock>("MessageText").Text = message;
        err.ShowDialog(this);
    }
}