namespace Top4.Models;

public class GameState
{
    private static readonly GameState _current = new();

    public static GameState Current => _current;

    private GameState()
    {
    }

    public string TrainerName { get; set; } = "";

    public List<Pokemon> PlayerTeam { get; set; } = new();

    public int CurrentBattle { get; set; } = 0;
}