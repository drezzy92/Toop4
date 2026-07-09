using Top4.Models;

namespace Top4.Services;

public static class TypeEffectiveness
{
    public static double GetMultiplier(PokemonType attackType, PokemonType defenseType)
    {
        return (attackType, defenseType) switch
        {
            (PokemonType.Feuer, PokemonType.Pflanze) => 2.0,
            (PokemonType.Wasser, PokemonType.Feuer) => 2.0,
            (PokemonType.Pflanze, PokemonType.Wasser) => 2.0,
            (PokemonType.Elektro, PokemonType.Wasser) => 2.0,

            (PokemonType.Feuer, PokemonType.Wasser) => 0.5,
            (PokemonType.Wasser, PokemonType.Pflanze) => 0.5,
            (PokemonType.Pflanze, PokemonType.Feuer) => 0.5,
            (PokemonType.Elektro, PokemonType.Pflanze) => 0.5,

            _ => 1.0
        };
    }
}