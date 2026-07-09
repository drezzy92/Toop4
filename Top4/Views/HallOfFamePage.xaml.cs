using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Top4.Models;

namespace Top4.Views
{
    public partial class HallOfFamePage : Page
    {
        public HallOfFamePage(List<Pokemon> team)
        {
            InitializeComponent();

            LoadTeam(team);
        }

        private void LoadTeam(List<Pokemon> team)
        {
            foreach (Pokemon pokemon in team)
            {
                StackPanel panel = new StackPanel
                {
                    Margin = new Thickness(15),
                    Width = 120
                };

                Image image = new Image
                {
                    Width = 100,
                    Height = 100,
                    Stretch = Stretch.Uniform,
                    Source = new BitmapImage(
                        new Uri($"pack://application:,,,/{pokemon.FrontSprite}", UriKind.Absolute))
                };

                TextBlock text = new TextBlock
                {
                    Text = pokemon.Name,
                    Foreground = Brushes.White,
                    FontSize = 18,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    TextAlignment = TextAlignment.Center,
                    Margin = new Thickness(0, 8, 0, 0)
                };

                panel.Children.Add(image);
                panel.Children.Add(text);

                PokemonPanel.Children.Add(panel);
            }
        }

        private void BackToMenu_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new MainMenuPage());
        }
    }
}