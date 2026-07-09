using Top4.Models;

namespace Top4.Data;

public static class PokemonDatabase
{
    public static readonly Pokemon Charizard = new()
    {
        Id = 6,
        Name = "Glurak",
        Level = 50,

        Type1 = PokemonType.Feuer,
        Type2 = PokemonType.Flug,

        MaxHP = 153,
        CurrentHP = 153,

        Attack = 104,
        Defense = 98,
        SpecialAttack = 129,
        SpecialDefense = 105,
        Speed = 120,

        FrontSprite = "Assets/Pokemon/Front/006.png",
        BackSprite = "Assets/Pokemon/Back/006.png",

        Moves = new()
        {
            MoveDatabase.Flamethrower,
            MoveDatabase.AirSlash,
            MoveDatabase.DragonClaw,
            MoveDatabase.Earthquake
        }
    };

    public static readonly Pokemon Blastoise = new()
    {
        Id = 9,
        Name = "Turtok",
        Level = 50,

        Type1 = PokemonType.Wasser,

        MaxHP = 154,
        CurrentHP = 154,

        Attack = 103,
        Defense = 120,
        SpecialAttack = 105,
        SpecialDefense = 125,
        Speed = 98,

        FrontSprite = "Assets/Pokemon/Front/009.png",
        BackSprite = "Assets/Pokemon/Back/009.png",

        Moves = new()
        {
            MoveDatabase.Surf,
            MoveDatabase.IceBeam,
            MoveDatabase.Earthquake,
            MoveDatabase.Flamethrower
        }
    };

    public static readonly Pokemon Venusaur = new()
    {
        Id = 3,
        Name = "Bisaflor",
        Level = 50,

        Type1 = PokemonType.Pflanze,
        Type2 = PokemonType.Gift,

        MaxHP = 155,
        CurrentHP = 155,

        Attack = 102,
        Defense = 103,
        SpecialAttack = 122,
        SpecialDefense = 120,
        Speed = 100,

        FrontSprite = "Assets/Pokemon/Front/003.png",
        BackSprite = "Assets/Pokemon/Back/003.png",

        Moves = new()
        {
            MoveDatabase.GigaDrain,
            MoveDatabase.SolarBeam,
            MoveDatabase.Earthquake,
            MoveDatabase.Flamethrower
        }
    };

    public static readonly Pokemon Gengar = new()
        {
            Id = 94,
            Name = "Gengar",
            Level = 50,

            Type1 = PokemonType.Geist,
            Type2 = PokemonType.Gift,

            MaxHP = 135,
            CurrentHP = 135,

            Attack = 85,
            Defense = 80,
            SpecialAttack = 130,
            SpecialDefense = 95,
            Speed = 120,

            FrontSprite = "Assets/Pokemon/Front/094.png",
            BackSprite = "Assets/Pokemon/Back/094.png",

            Moves = new()
        {
            MoveDatabase.ShadowBall,
            MoveDatabase.Psychic,
            MoveDatabase.Thunderbolt,
            MoveDatabase.GigaDrain
        }
        };

    public static readonly Pokemon Dragonite = new()
    {
        Id = 149,
        Name = "Dragoran",
        Level = 50,

        Type1 = PokemonType.Drache,
        Type2 = PokemonType.Flug,

        MaxHP = 166,
        CurrentHP = 166,

        Attack = 134,
        Defense = 100,
        SpecialAttack = 100,
        SpecialDefense = 100,
        Speed = 100,

        FrontSprite = "Assets/Pokemon/Front/149.png",
        BackSprite = "Assets/Pokemon/Back/149.png",

        Moves = new()
        {
            MoveDatabase.Outrage,
            MoveDatabase.DragonClaw,
            MoveDatabase.Earthquake,
            MoveDatabase.Thunderbolt
        }
    };

    public static readonly Pokemon Alakazam = new()
    {
        Id = 65,
        Name = "Simsala",
        Level = 50,

        Type1 = PokemonType.Psycho,

        MaxHP = 130,
        CurrentHP = 130,

        Attack = 60,
        Defense = 65,
        SpecialAttack = 135,
        SpecialDefense = 95,
        Speed = 120,

        FrontSprite = "Assets/Pokemon/Front/065.png",
        BackSprite = "Assets/Pokemon/Back/065.png",

        Moves = new()
        {
            MoveDatabase.Psychic,
            MoveDatabase.ShadowBall,
            MoveDatabase.Thunderbolt,
            MoveDatabase.GigaDrain
        }
    };

    public static readonly Pokemon Lapras = new()
    {
        Id = 131,
        Name = "Lapras",
        Level = 50,

        Type1 = PokemonType.Wasser,
        Type2 = PokemonType.Eis,

        MaxHP = 160,
        CurrentHP = 160,

        Attack = 90,
        Defense = 95,
        SpecialAttack = 95,
        SpecialDefense = 105,
        Speed = 70,

        FrontSprite = "Assets/Pokemon/Front/131.png",
        BackSprite = "Assets/Pokemon/Back/131.png",

        Moves = new()
        {
        MoveDatabase.Surf,
        MoveDatabase.IceBeam,
        MoveDatabase.Blizzard,
        MoveDatabase.Thunderbolt
        }
    };
    public static readonly Pokemon Dewgong = new()
    {
        Id = 87,
        Name = "Jugong",
        Level = 50,

        Type1 = PokemonType.Wasser,
        Type2 = PokemonType.Eis,

        MaxHP = 150,
        CurrentHP = 150,

        Attack = 80,
        Defense = 80,
        SpecialAttack = 95,
        SpecialDefense = 95,
        Speed = 70,

        FrontSprite = "Assets/Pokemon/Front/087.png",
        BackSprite = "Assets/Pokemon/Back/087.png",

        Moves = new()
        {
        MoveDatabase.Surf,
        MoveDatabase.IceBeam,
        MoveDatabase.Blizzard,
        MoveDatabase.Thunderbolt
        }
    };

    public static readonly Pokemon Cloyster = new()
    {
        Id = 91,
        Name = "Austos",
        Level = 50,

        Type1 = PokemonType.Wasser,
        Type2 = PokemonType.Eis,

        MaxHP = 145,
        CurrentHP = 145,

        Attack = 95,
        Defense = 180,
        SpecialAttack = 85,
        SpecialDefense = 60,
        Speed = 70,

        FrontSprite = "Assets/Pokemon/Front/091.png",
        BackSprite = "Assets/Pokemon/Back/091.png",

        Moves = new()
        {
        MoveDatabase.Surf,
        MoveDatabase.Blizzard,
        MoveDatabase.IceBeam,
        MoveDatabase.Thunderbolt,
        }
    };

    public static readonly Pokemon Jynx = new()
    {
        Id = 124,
        Name = "Rossana",
        Level = 50,

        Type1 = PokemonType.Eis,
        Type2 = PokemonType.Psycho,

        MaxHP = 140,
        CurrentHP = 140,

        Attack = 70,
        Defense = 65,
        SpecialAttack = 115,
        SpecialDefense = 95,
        Speed = 95,

        FrontSprite = "Assets/Pokemon/Front/124.png",
        BackSprite = "Assets/Pokemon/Back/124.png",

        Moves = new()
    {
        MoveDatabase.Psychic,
        MoveDatabase.IceBeam,
        MoveDatabase.Blizzard,
        MoveDatabase.Thunderbolt
        }
    };

    public static readonly Pokemon Slowbro = new()
    {
        Id = 80,
        Name = "Lahmus",
        Level = 50,

        Type1 = PokemonType.Wasser,
        Type2 = PokemonType.Psycho,

        MaxHP = 165,
        CurrentHP = 165,

        Attack = 75,
        Defense = 110,
        SpecialAttack = 100,
        SpecialDefense = 80,
        Speed = 40,

        FrontSprite = "Assets/Pokemon/Front/080.png",
        BackSprite = "Assets/Pokemon/Back/080.png",

        Moves = new()
        {
        MoveDatabase.Surf,
        MoveDatabase.Psychic,
        MoveDatabase.IceBeam,
        MoveDatabase.Blizzard
        }
    };

    public static List<Pokemon> GetAllPokemon()
    {
        return new List<Pokemon>
        {
            Charizard,
            Blastoise,
            Venusaur,
            Gengar,
            Dragonite,
            Alakazam
        };
    }
    public static readonly Pokemon Onix = new()
    {
        Id = 95,
        Name = "Onix",
        Level = 50,

        Type1 = PokemonType.Gestein,
        Type2 = PokemonType.Boden,

        MaxHP = 130,
        CurrentHP = 130,

        Attack = 70,
        Defense = 160,
        SpecialAttack = 40,
        SpecialDefense = 65,
        Speed = 70,

        FrontSprite = "Assets/Pokemon/Front/095.png",
        BackSprite = "Assets/Pokemon/Back/095.png",

        Moves = new()
    {
        MoveDatabase.Earthquake,
        MoveDatabase.RockSlide,
        MoveDatabase.IronTail,
        MoveDatabase.Sandstorm
    }
    };

    public static readonly Pokemon Hitmonlee = new()
    {
        Id = 106,
        Name = "Kicklee",
        Level = 50,

        Type1 = PokemonType.Kampf,

        MaxHP = 130,
        CurrentHP = 130,

        Attack = 120,
        Defense = 70,
        SpecialAttack = 35,
        SpecialDefense = 110,
        Speed = 95,

        FrontSprite = "Assets/Pokemon/Front/106.png",
        BackSprite = "Assets/Pokemon/Back/106.png",

        Moves = new()
    {
        MoveDatabase.HighJumpKick,
        MoveDatabase.BrickBreak,
        MoveDatabase.Earthquake,
        MoveDatabase.RockSlide
    }
    };
    public static readonly Pokemon Hitmonchan = new()
    {
        Id = 107,
        Name = "Nockchan",
        Level = 50,

        Type1 = PokemonType.Kampf,

        MaxHP = 135,
        CurrentHP = 135,

        Attack = 105,
        Defense = 85,
        SpecialAttack = 35,
        SpecialDefense = 110,
        Speed = 80,

        FrontSprite = "Assets/Pokemon/Front/107.png",
        BackSprite = "Assets/Pokemon/Back/107.png",

        Moves = new()
    {
        MoveDatabase.FirePunch,
        MoveDatabase.IcePunch,
        MoveDatabase.ThunderPunch,
        MoveDatabase.BrickBreak
    }
    };
    public static readonly Pokemon Aerodactyl = new()
    {
        Id = 142,
        Name = "Aerodactyl",
        Level = 50,

        Type1 = PokemonType.Gestein,
        Type2 = PokemonType.Flug,

        MaxHP = 145,
        CurrentHP = 145,

        Attack = 120,
        Defense = 85,
        SpecialAttack = 60,
        SpecialDefense = 75,
        Speed = 130,

        FrontSprite = "Assets/Pokemon/Front/142.png",
        BackSprite = "Assets/Pokemon/Back/142.png",

        Moves = new()
    {
        MoveDatabase.RockSlide,
        MoveDatabase.IronTail,
        MoveDatabase.Earthquake,
        MoveDatabase.AerialAce
    }
    };
    public static readonly Pokemon Machamp = new()
    {
        Id = 68,
        Name = "Machomei",
        Level = 50,

        Type1 = PokemonType.Kampf,

        MaxHP = 165,
        CurrentHP = 165,

        Attack = 135,
        Defense = 95,
        SpecialAttack = 65,
        SpecialDefense = 90,
        Speed = 70,

        FrontSprite = "Assets/Pokemon/Front/068.png",
        BackSprite = "Assets/Pokemon/Back/068.png",

        Moves = new()
    {
        MoveDatabase.CrossChop,
        MoveDatabase.Earthquake,
        MoveDatabase.RockSlide,
        MoveDatabase.BrickBreak
    }
    };

    public static readonly Pokemon Golbat = new()
    {
        Id = 42,
        Name = "Golbat",
        Level = 50,

        Type1 = PokemonType.Gift,
        Type2 = PokemonType.Flug,

        MaxHP = 145,
        CurrentHP = 145,

        Attack = 90,
        Defense = 75,
        SpecialAttack = 65,
        SpecialDefense = 75,
        Speed = 120,

        FrontSprite = "Assets/Pokemon/Front/042.png",
        BackSprite = "Assets/Pokemon/Back/042.png",

        Moves = new()
    {
        MoveDatabase.AirSlash,
        MoveDatabase.PoisonJab,
        MoveDatabase.Bite,
        MoveDatabase.Psychic
    }
    };
    public static readonly Pokemon Arbok = new()
    {
        Id = 24,
        Name = "Arbok",
        Level = 50,

        Type1 = PokemonType.Gift,

        MaxHP = 150,
        CurrentHP = 150,

        Attack = 105,
        Defense = 85,
        SpecialAttack = 70,
        SpecialDefense = 80,
        Speed = 90,

        FrontSprite = "Assets/Pokemon/Front/024.png",
        BackSprite = "Assets/Pokemon/Back/024.png",

        Moves = new()
    {
        MoveDatabase.PoisonJab,
        MoveDatabase.Bite,
        MoveDatabase.Earthquake,
        MoveDatabase.GigaDrain
    }
    };
    public static readonly Pokemon Haunter = new()
    {
        Id = 93,
        Name = "Alpollo",
        Level = 50,

        Type1 = PokemonType.Geist,
        Type2 = PokemonType.Gift,

        MaxHP = 125,
        CurrentHP = 125,

        Attack = 55,
        Defense = 50,
        SpecialAttack = 125,
        SpecialDefense = 85,
        Speed = 115,

        FrontSprite = "Assets/Pokemon/Front/093.png",
        BackSprite = "Assets/Pokemon/Back/093.png",

        Moves = new()
    {
        MoveDatabase.ShadowBall,
        MoveDatabase.Psychic,
        MoveDatabase.GigaDrain,
        MoveDatabase.Thunderbolt
    }
    };
    public static readonly Pokemon Gyarados = new()
    {
        Id = 130,
        Name = "Garados",
        Level = 50,

        Type1 = PokemonType.Wasser,
        Type2 = PokemonType.Flug,

        MaxHP = 165,
        CurrentHP = 165,

        Attack = 125,
        Defense = 90,
        SpecialAttack = 70,
        SpecialDefense = 100,
        Speed = 85,

        FrontSprite = "Assets/Pokemon/Front/130.png",
        BackSprite = "Assets/Pokemon/Back/130.png",

        Moves = new()
    {
        MoveDatabase.Surf,
        MoveDatabase.IceBeam,
        MoveDatabase.Earthquake,
        MoveDatabase.Bite
    }
    };
    public static readonly Pokemon Kingdra = new()
    {
        Id = 230,
        Name = "Seedraking",
        Level = 50,

        Type1 = PokemonType.Wasser,
        Type2 = PokemonType.Drache,

        MaxHP = 160,
        CurrentHP = 160,

        Attack = 95,
        Defense = 95,
        SpecialAttack = 105,
        SpecialDefense = 105,
        Speed = 85,

        FrontSprite = "Assets/Pokemon/Front/230.png",
        BackSprite = "Assets/Pokemon/Back/230.png",

        Moves = new()
    {
        MoveDatabase.Surf,
        MoveDatabase.IceBeam,
        MoveDatabase.DragonClaw,
        MoveDatabase.Blizzard
    }
    };
    public static readonly Pokemon Pikachu = new()
    {
        Id = 25,
        Name = "Pikachu",
        Level = 50,

        Type1 = PokemonType.Elektro,

        MaxHP = 120,
        CurrentHP = 120,

        Attack = 95,
        Defense = 60,
        SpecialAttack = 95,
        SpecialDefense = 70,
        Speed = 130,

        FrontSprite = "Assets/Pokemon/Front/025.png",
        BackSprite = "Assets/Pokemon/Back/025.png",

        Moves = new()
    {
        MoveDatabase.Thunderbolt,
        MoveDatabase.ThunderPunch,
        MoveDatabase.IronTail,
        MoveDatabase.QuickAttack
    }
    };
    public static readonly Pokemon Snorlax = new()
    {
        Id = 143,
        Name = "Relaxo",
        Level = 50,

        Type1 = PokemonType.Normal,

        MaxHP = 220,
        CurrentHP = 220,

        Attack = 120,
        Defense = 85,
        SpecialAttack = 70,
        SpecialDefense = 110,
        Speed = 35,

        FrontSprite = "Assets/Pokemon/Front/143.png",
        BackSprite = "Assets/Pokemon/Back/143.png",

        Moves = new()
    {
        MoveDatabase.BodySlam,
        MoveDatabase.Earthquake,
        MoveDatabase.BrickBreak,
        MoveDatabase.Bite
    }
    }; public static readonly Pokemon Umbreon = new()
    {
        Id = 197,
        Name = "Nachtara",
        Level = 50,

        Type1 = PokemonType.Unlicht,

        MaxHP = 160,
        CurrentHP = 160,

        Attack = 85,
        Defense = 115,
        SpecialAttack = 70,
        SpecialDefense = 130,
        Speed = 80,

        FrontSprite = "Assets/Pokemon/Front/197.png",
        BackSprite = "Assets/Pokemon/Back/197.png",

        Moves = new()
    {
        MoveDatabase.Bite,
        MoveDatabase.ShadowBall,
        MoveDatabase.Psychic,
        MoveDatabase.BrickBreak
    }
    };
    public static readonly Pokemon Gengar2 = new()
    {
        Id = 94,
        Name = "Gengar",
        Level = 50,

        Type1 = PokemonType.Geist,
        Type2 = PokemonType.Gift,

        MaxHP = 135,
        CurrentHP = 135,

        Attack = 85,
        Defense = 80,
        SpecialAttack = 130,
        SpecialDefense = 95,
        Speed = 120,

        FrontSprite = "Assets/Pokemon/Front/094.png",
        BackSprite = "Assets/Pokemon/Back/094.png",

        Moves = new()
    {
        MoveDatabase.ShadowBall,
        MoveDatabase.Psychic,
        MoveDatabase.Thunderbolt,
        MoveDatabase.GigaDrain
    }
    };
}