using Top4.Models;

namespace Top4.Data;

public static class MoveDatabase
{
    // Elektro
    public static readonly Move Thunderbolt = new()
    {
        Name = "Donnerblitz",
        Type = PokemonType.Elektro,
        Category = MoveCategory.Special,
        Power = 90,
        Accuracy = 100,
        PP = 15,
        Description = "Ein starker Elektroangriff."
    };

    // Feuer
    public static readonly Move Flamethrower = new()
    {
        Name = "Flammenwurf",
        Type = PokemonType.Feuer,
        Category = MoveCategory.Special,
        Power = 90,
        Accuracy = 100,
        PP = 15,
        Description = "Ein starker Feuerangriff."
    };

    public static readonly Move AirSlash = new()
    {
        Name = "Luftschnitt",
        Type = PokemonType.Flug,
        Category = MoveCategory.Special,
        Power = 75,
        Accuracy = 95,
        PP = 15,
        Description = "Ein schneller Flugangriff."
    };

    // Wasser
    public static readonly Move Surf = new()
    {
        Name = "Surfer",
        Type = PokemonType.Wasser,
        Category = MoveCategory.Special,
        Power = 90,
        Accuracy = 100,
        PP = 15,
        Description = "Ein starker Wasserangriff."
    };

    // Pflanze
    public static readonly Move SolarBeam = new()
    {
        Name = "Solarstrahl",
        Type = PokemonType.Pflanze,
        Category = MoveCategory.Special,
        Power = 120,
        Accuracy = 100,
        PP = 10,
        Description = "Ein mächtiger Pflanzenangriff."
    };

    public static readonly Move GigaDrain = new()
    {
        Name = "Gigasauger",
        Type = PokemonType.Pflanze,
        Category = MoveCategory.Special,
        Power = 75,
        Accuracy = 100,
        PP = 10,
        Description = "Saugt KP des Gegners auf."
    };

    // Geist
    public static readonly Move ShadowBall = new()
    {
        Name = "Spukball",
        Type = PokemonType.Geist,
        Category = MoveCategory.Special,
        Power = 80,
        Accuracy = 100,
        PP = 15,
        Description = "Ein unheimlicher Geistangriff."
    };

    // Psycho
    public static readonly Move Psychic = new()
    {
        Name = "Psychokinese",
        Type = PokemonType.Psycho,
        Category = MoveCategory.Special,
        Power = 90,
        Accuracy = 100,
        PP = 10,
        Description = "Ein starker Psychoangriff."
    };

    // Drache
    public static readonly Move DragonClaw = new()
    {
        Name = "Drachenklaue",
        Type = PokemonType.Drache,
        Category = MoveCategory.Physical,
        Power = 80,
        Accuracy = 100,
        PP = 15,
        Description = "Ein kräftiger Drachenangriff."
    };

    public static readonly Move Outrage = new()
    {
        Name = "Wutanfall",
        Type = PokemonType.Drache,
        Category = MoveCategory.Physical,
        Power = 120,
        Accuracy = 100,
        PP = 10,
        Description = "Ein wilder Drachenangriff."
    };

    // Boden
    public static readonly Move Earthquake = new()
    {
        Name = "Erdbeben",
        Type = PokemonType.Boden,
        Category = MoveCategory.Physical,
        Power = 100,
        Accuracy = 100,
        PP = 10,
        Description = "Ein starkes Erdbeben."
    };

    public static readonly Move RockSlide = new()
    {
        Name = "Steinhagel",
        Type = PokemonType.Gestein,
        Category = MoveCategory.Physical,
        Power = 75,
        Accuracy = 90,
        PP = 10,
        Description = "Große Felsen werden auf den Gegner geschleudert."
    };

    public static readonly Move IronTail = new()
    {
        Name = "Eisenschweif",
        Type = PokemonType.Stahl,
        Category = MoveCategory.Physical,
        Power = 100,
        Accuracy = 75,
        PP = 15,
        Description = "Ein harter Angriff mit einem stählernen Schweif."
    };

    public static readonly Move Sandstorm = new()
    {
        Name = "Sandsturm",
        Type = PokemonType.Gestein,
        Category = MoveCategory.Status,
        Power = 0,
        Accuracy = 100,
        PP = 10,
        Description = "Ein Sandsturm wütet über das Kampffeld."
    };

    // Eis
    public static readonly Move IceBeam = new()
    {
        Name = "Eisstrahl",
        Type = PokemonType.Eis,
        Category = MoveCategory.Special,
        Power = 90,
        Accuracy = 100,
        PP = 10,
        Description = "Ein starker Eisangriff."
    };

    public static readonly Move Blizzard = new()
    {
        Name = "Blizzard",
        Type = PokemonType.Eis,
        Category = MoveCategory.Special,
        Power = 110,
        Accuracy = 70,
        PP = 5,
        Description = "Ein extrem starker Eisangriff."
    };

    public static readonly Move HighJumpKick = new()
    {
        Name = "Turmkick",
        Type = PokemonType.Kampf,
        Category = MoveCategory.Physical,
        Power = 130,
        Accuracy = 90,
        PP = 10,
        Description = "Ein extrem starker Tritt."
    };

    public static readonly Move BrickBreak = new()
    {
        Name = "Durchbruch",
        Type = PokemonType.Kampf,
        Category = MoveCategory.Physical,
        Power = 75,
        Accuracy = 100,
        PP = 15,
        Description = "Ein kräftiger Kampfangriff."
    };

    public static readonly Move FirePunch = new()
    {
        Name = "Feuerschlag",
        Type = PokemonType.Feuer,
        Category = MoveCategory.Physical,
        Power = 75,
        Accuracy = 100,
        PP = 15,
        Description = "Ein feuriger Faustschlag."
    };

    public static readonly Move IcePunch = new()
    {
        Name = "Eishieb",
        Type = PokemonType.Eis,
        Category = MoveCategory.Physical,
        Power = 75,
        Accuracy = 100,
        PP = 15,
        Description = "Ein eiskalter Faustschlag."
    };

    public static readonly Move ThunderPunch = new()
    {
        Name = "Donnerschlag",
        Type = PokemonType.Elektro,
        Category = MoveCategory.Physical,
        Power = 75,
        Accuracy = 100,
        PP = 15,
        Description = "Ein elektrischer Faustschlag."
    };

    public static readonly Move AerialAce = new()
    {
        Name = "Aero-Ass",
        Type = PokemonType.Flug,
        Category = MoveCategory.Physical,
        Power = 60,
        Accuracy = 100,
        PP = 20,
        Description = "Ein schneller Flugangriff, der niemals verfehlt."
    };

    public static readonly Move CrossChop = new()
    {
        Name = "Kreuzhieb",
        Type = PokemonType.Kampf,
        Category = MoveCategory.Physical,
        Power = 100,
        Accuracy = 80,
        PP = 5,
        Description = "Ein mächtiger Kampfangriff mit hoher Volltrefferchance."
    };
    public static readonly Move PoisonJab = new()
    {
        Name = "Giftstreich",
        Type = PokemonType.Gift,
        Category = MoveCategory.Physical,
        Power = 80,
        Accuracy = 100,
        PP = 20,
        Description = "Ein vergifteter Stich."
    };
    public static readonly Move Bite = new()
    {
        Name = "Biss",
        Type = PokemonType.Unlicht,
        Category = MoveCategory.Physical,
        Power = 60,
        Accuracy = 100,
        PP = 25,
        Description = "Beißt den Gegner mit scharfen Zähnen."
    };
    public static readonly Move QuickAttack = new()
    {
        Name = "Ruckzuckhieb",
        Type = PokemonType.Normal,
        Category = MoveCategory.Physical,
        Power = 40,
        Accuracy = 100,
        PP = 30,
        Description = "Ein schneller Angriff."
    };
    public static readonly Move BodySlam = new()
    {
        Name = "Bodycheck",
        Type = PokemonType.Normal,
        Category = MoveCategory.Physical,
        Power = 85,
        Accuracy = 100,
        PP = 15,
        Description = "Ein heftiger Körpereinsatz."
    };

}