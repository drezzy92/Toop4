using Top4.Models;

namespace Top4.Data;

public static class TrainerDatabase
{
    public static readonly Trainer Lorelei = new()
    {
        Name = "Lorelei",
        Sprite = "Assets/Trainers/lorelei.png",
        Team = new()
        {
        PokemonDatabase.Dewgong,
        PokemonDatabase.Cloyster,
        PokemonDatabase.Slowbro,
        PokemonDatabase.Jynx,
        PokemonDatabase.Lapras
        }
    };

    public static readonly Trainer Bruno = new()
    {
        Name = "Bruno",
        Sprite = "Assets/Trainers/bruno.png",
        Team = new()
        {
        PokemonDatabase.Onix,
        PokemonDatabase.Hitmonlee,
        PokemonDatabase.Hitmonchan,
        PokemonDatabase.Aerodactyl,
        PokemonDatabase.Machamp
        }
    };

    public static readonly Trainer Agathe = new()
    {
        Name = "Agathe",
        Sprite = "Assets/Trainers/agatha.png",

        Team = new()
{
    PokemonDatabase.Gengar,
    PokemonDatabase.Golbat,
    PokemonDatabase.Arbok,
    PokemonDatabase.Haunter,
    PokemonDatabase.Gengar2
}
    };
    public static readonly Trainer Siegfried = new()
    {
        Name = "Siegfried",
        Sprite = "Assets/Trainers/lance.png",

        Team = new()
    {
        PokemonDatabase.Gyarados,
        PokemonDatabase.Dragonite,
        PokemonDatabase.Aerodactyl,
        PokemonDatabase.Kingdra,
        PokemonDatabase.Dragonite
    }
    };
    public static readonly Trainer Rot = new()
    {
        Name = "Rot",
        Sprite = "Assets/Trainers/red.png",

        Team = new()
    {
        PokemonDatabase.Pikachu,
        PokemonDatabase.Venusaur,
        PokemonDatabase.Charizard,
        PokemonDatabase.Blastoise,
        PokemonDatabase.Snorlax,
        PokemonDatabase.Umbreon
    }
    };
}

