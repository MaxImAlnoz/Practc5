using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using Microsoft.EntityFrameworkCore;
using Practca5.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Practca5;

public partial class UserForMan : UserControl
{
    public UserForMan()
    {
        InitializeComponent();
        LoadUsers();
    }



    public void LoadUsers()
    {

        var userRole = App.DbContext.Roles
            .FirstOrDefault(r => r.NameRole == "Пользоват");

        if (userRole == null)
        {
            UsersGrid.ItemsSource = new System.Collections.Generic.List<User>();
            return;
        }


        var users = App.DbContext.Users
            .Where(u => u.RoleId == userRole.RoleId)
            .Include(u => u.Role)
            .ToList();

        UsersGrid.ItemsSource = users;
    }

    private bool GetUserFromButton(object? sender, out User? user)
    {
        user = null;
        if (sender is Button button && button.DataContext is User u)
        {
            user = u;
            return true;
        }
        return false;
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (GetUserFromButton(sender, out var user))
        {
            var editWindow = new EditUserForManager(user);
            var parent = this.GetVisualRoot() as Window;
            editWindow.ShowDialog(parent);
        }
    }

    private async void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is Button button && button.DataContext is User user)
        {
            var purchasesWindow = new UserPurchasesWindow(user.UserId, user.Name ?? "Пользователь");
            var parentWindow = this.GetVisualRoot() as Window;
            await purchasesWindow.ShowDialog(parentWindow);
        }
    }

    private async void Button_Click_2(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is Button button && button.DataContext is User user)
        {
            var confirm = new Deleter();
            confirm.FindControl<TextBlock>("MessageText").Text =
                $"Удалить пользователя ID={user.UserId}?";

            var parentWindow = this.GetVisualRoot() as Window;

            if (parentWindow != null)
            {
                bool? result = await confirm.ShowDialog<bool?>(parentWindow);

                if (result == true)
                {
                    try
                    {
                        App.DbContext.Users.Remove(user);
                        await App.DbContext.SaveChangesAsync();
                        LoadUsers(); 
                    }
                    catch (Exception ex)
                    {
                        var err = new Deleter();
                        err.FindControl<TextBlock>("MessageText").Text = $"Ошибка: {ex.Message}";
                        await err.ShowDialog(parentWindow);
                    }
                }
            }
           

        }
    }
}