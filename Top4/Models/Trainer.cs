namespace Top4.Models;

public class Trainer
{
    public string Name { get; set; } = "";

    public string Sprite { get; set; } = "";

    public List<Pokemon> Team { get; set; } = new();
}