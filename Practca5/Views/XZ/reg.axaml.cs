using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Practca5.Data;
using System.Linq;
using static Azure.Core.HttpHeader;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Practca5;

public partial class reg : Window
{
    public reg()
    {
        InitializeComponent();
    }

    private async void RegisterButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var name = NameTb.Text?.Trim();
        var phone = PhoneTb.Text?.Trim();
        var login = LoginTb.Text?.Trim();
        var password = PasswordTb.Text?.Trim();


        if (string.IsNullOrWhiteSpace(name) ||
            string.IsNullOrWhiteSpace(phone) ||
            string.IsNullOrWhiteSpace(login) ||
            string.IsNullOrWhiteSpace(password))
        {
            ErrorTb.Text = "Все поля обязательны для заполнения.";
            return;
        }


        if (App.DbContext.Logins.Any(l => l.Login1 == login))
        {
            ErrorTb.Text = "Пользователь с таким логином уже существует.";
            return;
        }


        var userRole = App.DbContext.Roles
            .FirstOrDefault(r => r.NameRole == "Пользоват");

        if (userRole == null)
        {
            ErrorTb.Text = "Роль 'Пользоват' не найдена. Обратитесь к администратору.";
            return;
        }

        var description = DescTb.Text?.Trim();

        
        if (string.IsNullOrWhiteSpace(description))
        {
            ErrorTb.Text = "Поле 'Описание' обязательно для заполнения.";
            return;
        }

        if (description.Length > 10)
        {
            ErrorTb.Text = "Описание не должно превышать 10 символов.";
            return;
        }

        var user = new User
        {
            Name = name,
            PhoneNumber = phone,
            
            Description = DescTb.Text,
            RoleId = userRole.RoleId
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
        App.DbContext.SaveChangesAsync();


        Close();
    }

    private void CancelButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();

    }
}