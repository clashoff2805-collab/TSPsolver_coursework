using Avalonia.Controls;
using Avalonia.Interactivity;

namespace TSP_APP.Views;

public partial class ErrorWindow : Window
{
    public ErrorWindow()
    {
        InitializeComponent();
    }

    public ErrorWindow(string message)
    {
        InitializeComponent();
        var textBlock = this.FindControl<TextBlock>("ErrorText");
        if (textBlock != null) textBlock.Text = message;
    }

    private void Ok_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}