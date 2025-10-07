using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Practca5;

public partial class AdminWindow : Window
{
    public AdminWindow()
    {
        InitializeComponent();
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainControlAdm.Content = new AdminProfile();
    }

    private void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainControlAdm.Content = new UsersForAdmin();
    }

    private void Button_Click_2(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainControlAdm.Content = new ItemsManager();
    }

    
}