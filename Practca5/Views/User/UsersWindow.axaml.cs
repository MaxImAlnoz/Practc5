using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Practca5.Data;

namespace Practca5;

public partial class UsersWindow : Window
{
    public UsersWindow()
    {
        InitializeComponent();
       
        
    }


    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainControl.Content = new UserProfile();
    }

    private void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainControl.Content = new ItemsForUser();
    }

    private void Button_Click_2(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainControl.Content = new BasketUser();
    }

    private void Button_Click_3(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainControl.Content = new Zakaz();
    }
}