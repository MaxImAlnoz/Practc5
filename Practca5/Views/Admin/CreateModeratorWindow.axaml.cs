using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Practca5.Data;
using System.Linq;
using static Azure.Core.HttpHeader;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Practca5;

public partial class CreateModeratorWindow : Window
{
    public CreateModeratorWindow()
    {
        InitializeComponent();
    }
    private async void CreateButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var name = NameTb.Text?.Trim();
        var phone = PhoneTb.Text?.Trim();
        var login = LoginTb.Text?.Trim();
        var password = Passworda.Text?.Trim();

        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(phone) ||
            string.IsNullOrWhiteSpace(login) ||
            string.IsNullOrWhiteSpace(password))
        {
            ErrorTb.Text = "Все поля обязательны.";
            return;
        }

        
        if (App.DbContext.Logins.Any(l => l.Login1 == login))
        {
            ErrorTb.Text = "Логин уже занят.";
            return;
        }

        
        var moderatorRole = App.DbContext.Roles
            .FirstOrDefault(r => r.NameRole == "Модератор");

        if (moderatorRole == null)
        {
            ErrorTb.Text = "Роль 'Модератор' не найдена в базе данных.";
            return;
        }

        
        var user = new User
        {
            Name = name,
            PhoneNumber = phone,
            Description = "Модератор",
            RoleId = moderatorRole.RoleId
        };

        App.DbContext.Users.Add(user);
        await App.DbContext.SaveChangesAsync();

        
        var userLogin = new Login
        {
            UserId = user.UserId,
            Login1 = login,
            Password = password
        };

        App.DbContext.Logins.Add(userLogin);
        await App.DbContext.SaveChangesAsync();

        Close();
    }

    private void CancelButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();

    }
}