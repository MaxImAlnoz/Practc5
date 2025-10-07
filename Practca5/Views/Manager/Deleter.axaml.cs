using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace Practca5;

public partial class Deleter : Window
{
    public Deleter()
    {
        InitializeComponent();
    }

    private void YesButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close(true); 
    }

    private void NoButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close(false); 
    }
}