using System.Windows;
using System.Windows.Controls;
using Top4.Data;
using Top4.Models;
using Top4.Services;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Threading.Tasks;

namespace Top4.Views;

public partial class BattlePage : Page
{
    private readonly List<Pokemon> playerTeam = new();
    private int currentPlayerIndex = 0;
    private Pokemon playerPokemon;

    private readonly List<Pokemon> enemyTeam = new();
    private int currentEnemyIndex = 0;
    private Pokemon enemyPokemon;

    private readonly Random random = new();
    private readonly BattleIntroManager battleIntroManager = new();

    private readonly TrainerManager trainerManager = new();
    private Trainer currentTrainer;

    public BattlePage()
    {
        InitializeComponent();

        playerTeam.Add(PokemonDatabase.Charizard);
        playerTeam.Add(PokemonDatabase.Blastoise);
        playerTeam.Add(PokemonDatabase.Venusaur);
        playerTeam.Add(PokemonDatabase.Gengar);
        playerTeam.Add(PokemonDatabase.Dragonite);
        playerTeam.Add(PokemonDatabase.Alakazam);

        playerPokemon = playerTeam[currentPlayerIndex];

        currentTrainer = trainerManager.CurrentTrainer;

        enemyTeam.AddRange(currentTrainer.Team);

        enemyPokemon = enemyTeam[currentEnemyIndex];

        LoadBattle();

        AddBattleLog("Lorelei fordert dich heraus!");
        _ = battleIntroManager.PlayIntro(
            EnemyTrainerSprite,
            EnemySprite,
            PlayerTrainerSprite,
            PlayerSprite,
            Move1,
            Move2,
            Move3,
            Move4);

    }

    private void AddBattleLog(string text)
    {
        BattleText.Text += Environment.NewLine + text;
        BattleLogScroll.ScrollToEnd();
    }

    private void AnimatePlayerAttack()
    {
        TranslateTransform transform = new TranslateTransform();
        PlayerSprite.RenderTransform = transform;

        DoubleAnimation animation = new DoubleAnimation
        {
            From = 0,
            To = 30,
            Duration = TimeSpan.FromMilliseconds(120),
            AutoReverse = true
        };

        transform.BeginAnimation(TranslateTransform.XProperty, animation);
    }

    private void AnimateEnemyHit()
    {
        TranslateTransform transform = new TranslateTransform();
        EnemySprite.RenderTransform = transform;

        DoubleAnimation animation = new DoubleAnimation
        {
            From = 0,
            To = -20,
            Duration = TimeSpan.FromMilliseconds(70),
            AutoReverse = true,
            RepeatBehavior = new RepeatBehavior(2)
        };

        transform.BeginAnimation(TranslateTransform.XProperty, animation);
    }
    private void AnimateEnemyFaint()
    {
        TranslateTransform transform = new TranslateTransform();
        EnemySprite.RenderTransform = transform;

        DoubleAnimation animation = new DoubleAnimation
        {
            From = 0,
            To = 80,
            Duration = TimeSpan.FromMilliseconds(500)
        };

        transform.BeginAnimation(TranslateTransform.YProperty, animation);
    }

    private void LoadBattle()
    {
        LoadPlayerPokemon();
        LoadEnemyPokemon();
    }


    private void LoadPlayerPokemon()
    {
        PlayerName.Text = $"{playerPokemon.Name} Lv.{playerPokemon.Level}";

        PlayerHP.Maximum = playerPokemon.MaxHP;
        PlayerHP.Value = playerPokemon.CurrentHP;

        Move1.Content = playerPokemon.Moves[0].Name;
        Move2.Content = playerPokemon.Moves[1].Name;
        Move3.Content = playerPokemon.Moves[2].Name;
        Move4.Content = playerPokemon.Moves[3].Name;

        if (!string.IsNullOrEmpty(playerPokemon.BackSprite))
        {
            PlayerSprite.Source = new System.Windows.Media.Imaging.BitmapImage(
        new Uri($"pack://application:,,,/{playerPokemon.BackSprite}", UriKind.Absolute));
        }
    }

    private void LoadEnemyPokemon()
    {
        EnemyName.Text = $"{enemyPokemon.Name} Lv.{enemyPokemon.Level}";

        EnemyHP.Maximum = enemyPokemon.MaxHP;
        EnemyHP.Value = enemyPokemon.CurrentHP;

        if (!string.IsNullOrEmpty(enemyPokemon.FrontSprite))
        {
            EnemySprite.Source = new System.Windows.Media.Imaging.BitmapImage(
                new Uri($"pack://application:,,,/{enemyPokemon.FrontSprite}", UriKind.Absolute));
        }

        if (!string.IsNullOrEmpty(currentTrainer.Sprite))
        {
            EnemyTrainerSprite.Source = new System.Windows.Media.Imaging.BitmapImage(
                new Uri($"pack://application:,,,/{currentTrainer.Sprite}", UriKind.Absolute));
        }
    }

    private void UsePlayerMove(int moveIndex)
    {
        AnimatePlayerAttack();

        BattleEngine engine = new BattleEngine(playerPokemon, enemyPokemon);

        Move move = playerPokemon.Moves[moveIndex];

        double effectiveness = engine.GetEffectiveness(move, enemyPokemon);

        int damage = engine.UseMove(move);

        EnemyHP.Value = enemyPokemon.CurrentHP;

        AddBattleLog($"{playerPokemon.Name} benutzt {move.Name} ({damage} Schaden)");

        if (effectiveness >= 2)
            AddBattleLog("Es ist sehr effektiv!");

        else if (effectiveness <= 0.5 && effectiveness > 0)
            AddBattleLog("Es ist nicht sehr effektiv...");

        else if (effectiveness == 0)
            AddBattleLog("Es hat keine Wirkung...");

        if (enemyPokemon.CurrentHP == 0)
        {
            AnimateEnemyFaint();

            AddBattleLog($"{enemyPokemon.Name} wurde besiegt!");

            currentEnemyIndex++;

            if (currentEnemyIndex >= enemyTeam.Count)
            {
                AddBattleLog($"{currentTrainer.Name} wurde besiegt!");

                if (!trainerManager.HasNextTrainer())
                {
                    AddBattleLog("Du hast alle Trainer besiegt!");
                    NavigationService?.Navigate(new HallOfFamePage(playerTeam));
                    return;
                }

                currentTrainer = trainerManager.NextTrainer();

                // Eigenes Team vollständig heilen
                foreach (Pokemon pokemon in playerTeam)
                {
                    pokemon.CurrentHP = pokemon.MaxHP;
                }

                // Erstes Pokémon wieder auswählen
                currentPlayerIndex = 0;
                playerPokemon = playerTeam[currentPlayerIndex];

                LoadPlayerPokemon();

                // Neues Gegnerteam laden
                enemyTeam.Clear();
                enemyTeam.AddRange(currentTrainer.Team);

                currentEnemyIndex = 0;
                enemyPokemon = enemyTeam[currentEnemyIndex];

                LoadEnemyPokemon();

                AddBattleLog("Dein Team wurde vollständig geheilt!");
                AddBattleLog($"{currentTrainer.Name} fordert dich heraus!");
                AddBattleLog($"{enemyPokemon.Name}, los!");

                return;
            }

            enemyPokemon = enemyTeam[currentEnemyIndex];

            LoadEnemyPokemon();

            AddBattleLog($"{currentTrainer.Name} schickt {enemyPokemon.Name} in den Kampf!");

            return;
        }

        EnemyAttack();
    }

    private void EnemyAttack()
    {
        int moveIndex = random.Next(enemyPokemon.Moves.Count);

        BattleEngine engine = new BattleEngine(enemyPokemon, playerPokemon);

        int damage = engine.UseMove(enemyPokemon.Moves[moveIndex]);

        PlayerHP.Value = playerPokemon.CurrentHP;

        AddBattleLog($"{enemyPokemon.Name} benutzt {enemyPokemon.Moves[moveIndex].Name} ({damage} Schaden)");

        if (playerPokemon.CurrentHP == 0)
        {
            AddBattleLog($"{playerPokemon.Name} wurde besiegt!");

            currentPlayerIndex++;

            if (currentPlayerIndex >= playerTeam.Count)
            {
                AddBattleLog("Alle deine Pokémon wurden besiegt!");

                MessageBox.Show("Alle deine Pokémon wurden besiegt!");

                Move1.IsEnabled = false;
                Move2.IsEnabled = false;
                Move3.IsEnabled = false;
                Move4.IsEnabled = false;

                return;
            }

            playerPokemon = playerTeam[currentPlayerIndex];

            LoadPlayerPokemon();

            AddBattleLog($"Los {playerPokemon.Name}!");
        }
    }

    private void Move1_Click(object sender, RoutedEventArgs e) => UsePlayerMove(0);
    private void Move2_Click(object sender, RoutedEventArgs e) => UsePlayerMove(1);
    private void Move3_Click(object sender, RoutedEventArgs e) => UsePlayerMove(2);
    private void Move4_Click(object sender, RoutedEventArgs e) => UsePlayerMove(3);

}