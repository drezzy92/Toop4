using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Top4.Data;
using Top4.Models;

namespace Top4.Views;

public partial class TeamSelectionPage : Page
{
    private readonly List<Pokemon> _selectedPokemon = new();

    public TeamSelectionPage()
    {
        InitializeComponent();

        TrainerNameText.Text = $"Trainer: {GameState.Current.TrainerName}";

        LoadPokemon();
    }

    private void LoadPokemon()
    {
        foreach (Pokemon pokemon in PokemonDatabase.GetAllPokemon())
        {
            Border card = new Border
            {
                Width = 180,
                Height = 180,
                Margin = new Thickness(10),
                CornerRadius = new CornerRadius(12),
                BorderThickness = new Thickness(2),
                BorderBrush = Brushes.Gray,
                Background = new SolidColorBrush(Color.FromRgb(40, 40, 40)),
                Tag = pokemon
            };

            StackPanel stack = new StackPanel();

            TextBlock name = new TextBlock
            {
                Text = pokemon.Name,
                FontSize = 20,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 15, 0, 10)
            };

            TextBlock spritePlaceholder = new TextBlock
            {
                Text = "🖼️",
                FontSize = 48,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 10, 0, 10)
            };

            TextBlock type = new TextBlock
            {
                Text = pokemon.Type1.ToString(),
                FontSize = 16,
                Foreground = Brushes.LightGray,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            stack.Children.Add(name);
            stack.Children.Add(spritePlaceholder);
            stack.Children.Add(type);

            card.Child = stack;

            card.MouseLeftButtonUp += Card_Click;

            PokemonPanel.Children.Add(card);
        }
    }

    private void Card_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        Border card = (Border)sender;
        Pokemon pokemon = (Pokemon)card.Tag;

        if (_selectedPokemon.Contains(pokemon))
        {
            _selectedPokemon.Remove(pokemon);
            card.BorderBrush = Brushes.Gray;
        }
        else
        {
            if (_selectedPokemon.Count >= 6)
            {
                MessageBox.Show("Du kannst nur 6 Pokémon auswählen.");
                return;
            }

            _selectedPokemon.Add(pokemon);
            card.BorderBrush = Brushes.Gold;
        }

        SelectedText.Text = $"Ausgewählt: {_selectedPokemon.Count} / 6";

        StartButton.IsEnabled = _selectedPokemon.Count == 6;
    }
}