using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using Practca5.Data;
using Practca5.Views;
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace Practca5;

public partial class EditUser : Window
{
    public EditUser()
    {
        InitializeComponent();
        var login = Session.CurrentLogin;
        if(login.User != null)
        {
            NameTb.Text = login.User.Name ?? "";
            DescTb.Text = login.User.Description ?? "";
            PhoneTb.Text = login.User.PhoneNumber ?? "";
            LoginTb.Text = login.Login1 ?? "";
            PasswordTb.Text = login.Password ?? "";
        }
    }

    private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var login = Session.CurrentLogin;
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
        login.User.Name = NameTb.Text;
        login.User.Description = DescTb.Text;
        login.User.PhoneNumber = PhoneTb.Text;
        login.Login1 = LoginTb.Text;
        login.Password = PasswordTb.Text;

        try
        {
            App.DbContext.Logins.Update(login);
            await App.DbContext.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            
            System.Diagnostics.Debug.WriteLine($"Ошибка сохранения: {ex}");
        }

        Close();
    }

    private void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close();
    }
}