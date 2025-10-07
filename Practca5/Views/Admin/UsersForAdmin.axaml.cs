using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using Practca5.Data;
using System.Collections.Generic;
using System.Linq;

namespace Practca5;

public partial class UsersForAdmin : UserControl
{
    public UsersForAdmin()
    {
        InitializeComponent();
        LoadUsers();
    }

    private void LoadUsers()
    {
        var userRole = App.DbContext.Roles.FirstOrDefault(r => r.NameRole == "Пользоват");
        var adminRole = App.DbContext.Roles.FirstOrDefault(r => r.NameRole == "Модератор");

        if (userRole == null && adminRole == null)
            return; 

        
        var roleIds = new List<int?>();
        if (userRole != null) roleIds.Add(userRole.RoleId);
        if (adminRole != null) roleIds.Add(adminRole.RoleId);

        
        var users = App.DbContext.Users
            .Where(u => roleIds.Contains(u.RoleId))
            .Include(u => u.Role) 
            .ToList();


        if (UsersGrid is DataGrid dataGrid)
        {
            dataGrid.ItemsSource = users;
        }

    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is Button button && button.DataContext is User selectedUser)
        {
            var editWindow = new EditUserForManager(selectedUser);
            editWindow.Show();
        }
    }

    private void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is Button button && button.DataContext is User selectedUser)
        {
            var busketWindow = new UserPurchasesWindow(selectedUser.UserId, selectedUser.Name);
            busketWindow.Show();
        }
    }

    private void Button_Click_2(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var newModer = new CreateModeratorWindow();
        newModer.Show();
    }
}