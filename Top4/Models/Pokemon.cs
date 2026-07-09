namespace Top4.Models;

public class Pokemon
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public int Level { get; set; } = 50;

    public PokemonType Type1 { get; set; }

    public PokemonType? Type2 { get; set; }

    public int MaxHP { get; set; }

    public int CurrentHP { get; set; }

    public int Attack { get; set; }

    public int Defense { get; set; }

    public int SpecialAttack { get; set; }

    public int SpecialDefense { get; set; }

    public int Speed { get; set; }

    public string FrontSprite { get; set; } = "";

    public string BackSprite { get; set; } = "";

    public List<Move> Moves { get; set; } = new();
}