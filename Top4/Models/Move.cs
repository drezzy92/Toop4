namespace Top4.Models;

public class Move
{
    public string Name { get; set; } = "";

    public PokemonType Type { get; set; }

    public MoveCategory Category { get; set; }

    public int Power { get; set; }

    public int Accuracy { get; set; }

    public int PP { get; set; }

    public string Description { get; set; } = "";
}