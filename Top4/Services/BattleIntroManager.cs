using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Top4.Services;

public class BattleIntroManager
{
    public async Task PlayIntro(
        Image enemyTrainer,
        Image enemyPokemon,
        Image playerTrainer,
        Image playerPokemon,
        Button move1,
        Button move2,
        Button move3,
        Button move4)
    {
        // Beide Pokémon zunächst ausblenden
        enemyPokemon.Visibility = Visibility.Hidden;
        playerPokemon.Visibility = Visibility.Hidden;

        // Attacken deaktivieren
        move1.IsEnabled = false;
        move2.IsEnabled = false;
        move3.IsEnabled = false;
        move4.IsEnabled = false;

        // Trainer anzeigen
        enemyTrainer.Visibility = Visibility.Visible;
        playerTrainer.Visibility = Visibility.Visible;

        await Task.Delay(1000);

        // Pokémon erscheinen
        enemyPokemon.Visibility = Visibility.Visible;
        playerPokemon.Visibility = Visibility.Visible;

        await Task.Delay(800);

        // Trainer verschwinden
        enemyTrainer.Visibility = Visibility.Hidden;
        playerTrainer.Visibility = Visibility.Hidden;

        // Kampf freigeben
        move1.IsEnabled = true;
        move2.IsEnabled = true;
        move3.IsEnabled = true;
        move4.IsEnabled = true;
    }
}