using System.Windows;
using Top4.Views;

namespace Top4;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        MainFrame.Navigate(new MainMenuPage());
    }
}