using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Practca5;

public partial class ManagerWindow : Window
{
    public ManagerWindow()
    {
        InitializeComponent();
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainControlMan.Content = new ManagerProfile();  
    }

    private void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainControlMan.Content = new UserForMan();
    }

    

    private void Button_Click_4(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainControlMan.Content = new ItemsManager();
    }
}