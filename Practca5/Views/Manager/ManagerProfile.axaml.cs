using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using Practca5.Data;
using Practca5.Views;
using System;


namespace Practca5;

public partial class ManagerProfile : UserControl
{
    public ManagerProfile()
    {
        InitializeComponent();
        LoadData();

    }

    private void LoadData()
    {
        var login = Session.CurrentLogin;
        if (login.User != null)
        {
            NameUserTb.Text = login.User.Name ?? "N/A";
            DescUserTb.Text = login.User.Description ?? "N/A";
            PhoneUserTb.Text = login.User.PhoneNumber ?? "N/A";
            LoginUserTb.Text = login.Login1 ?? "N/A";
            PasswordUserTb.Text = "********" ?? "N/A";
        }
        else
        {
            return;
        }
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var login = Session.CurrentLogin;
        



        if (login == null) return;


        if (PasswordUserTb.Text == "********")
        {
            PasswordUserTb.Text = login.Password ?? "N/A";
            HideBtn.Content = "hide";
        }

        else
        {
            PasswordUserTb.Text = "********";
            HideBtn.Content = "show";
        }


    }

    private async void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var login = Session.CurrentLogin;
        if (login != null)
        {
            var editWindow = new EditUser();


            var parentWindow = this.GetVisualRoot() as Window;
            if (parentWindow != null)
            {
                await editWindow.ShowDialog(parentWindow);
                LoadData();
            }
        }
    }


    private async void Button_Click_3(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var login = Session.CurrentLogin;
        if (login != null)
        {
            var editWindow = new EditManager();


            var parentWindow = this.GetVisualRoot() as Window;
            if (parentWindow != null)
            {
                await editWindow.ShowDialog(parentWindow);
                LoadData();
            }
        }
    }
}