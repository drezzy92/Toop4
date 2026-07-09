using System.Windows;
using System.Windows.Controls;

namespace Top4.Views;

public partial class MainMenuPage : Page
{
    public MainMenuPage()
    {
        InitializeComponent();
    }

    private void StartButton_Click(object sender, RoutedEventArgs e)
    {
        NavigationService?.Navigate(new TrainerNamePage());
    }

    private void ExitButton_Click(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }
}