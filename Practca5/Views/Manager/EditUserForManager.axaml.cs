using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using Practca5.Data;
using System.Linq;
using static Azure.Core.HttpHeader;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Practca5;

public partial class EditUserForManager : Window
{
    private readonly User _user;
    private readonly Login? _login;

    public EditUserForManager(User user)
    {
        InitializeComponent();

        _user = user;

        
        _login = App.DbContext.Logins
            .FirstOrDefault(l => l.UserId == user.UserId);

       
        NameTb.Text = _user.Name ?? "";
        DescTb.Text = _user.Description ?? "";
        PhoneTb.Text = _user.PhoneNumber ?? "";
        LoginTb.Text = _login?.Login1 ?? "";
        PasswordTb.Text = _login?.Password ?? "";
    }

    private async void SaveButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        
        _user.Name = NameTb.Text;
        _user.Description = DescTb.Text;
        _user.PhoneNumber = PhoneTb.Text;

        if (_login != null)
        {
            _login.Login1 = LoginTb.Text;
            _login.Password = PasswordTb.Text;
            App.DbContext.Logins.Update(_login);
        }
        else if (!string.IsNullOrWhiteSpace(LoginTb.Text))
        {
            
            var newLogin = new Login
            {
                UserId = _user.UserId,
                Login1 = LoginTb.Text,
                Password = PasswordTb.Text
            };
            App.DbContext.Logins.Add(newLogin);
        }
        if (string.IsNullOrWhiteSpace(NameTb.Text))
        {
            ErrorTb.Text = "Поле 'Имя' обязательно для заполнения.";
            return;
        }
        if (string.IsNullOrWhiteSpace(LoginTb.Text))
        {
            ErrorTb.Text = "Поле 'Логин' обязательно для заполнения.";
            return;
        }
        if (string.IsNullOrWhiteSpace(PasswordTb.Text))
        {
            ErrorTb.Text = "Поле 'Пароль' обязательно для заполнения.";
            return;
        }
        if (string.IsNullOrWhiteSpace(DescTb.Text))
        {
            ErrorTb.Text = "Поле 'Описание' обязательно для заполнения.";
            return;
        }
        if (string.IsNullOrWhiteSpace(PhoneTb.Text))
        {
            ErrorTb.Text = "Поле 'Телефон' обязательно для заполнения.";
            return;
        }
        App.DbContext.Users.Update(_user);
        await App.DbContext.SaveChangesAsync();

        Close();
    }

    private void CancelButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }
}