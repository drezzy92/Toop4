using System.Windows;
using System.Windows.Controls;
using Top4.Models;

namespace Top4.Views;

public partial class TrainerNamePage : Page
{
    public TrainerNamePage()
    {
        InitializeComponent();
    }

    private void ContinueButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TrainerNameTextBox.Text))
        {
            MessageBox.Show("Bitte gib einen Trainernamen ein.");
            return;
        }

        GameState.Current.TrainerName = TrainerNameTextBox.Text.Trim();

        NavigationService?.Navigate(new BattlePage());
    }
}