using Top4.Models;

namespace Top4.Services;

public class BattleEngine
{
    public Pokemon PlayerPokemon { get; set; }

    public Pokemon EnemyPokemon { get; set; }

    public BattleEngine(Pokemon playerPokemon, Pokemon enemyPokemon)
    {
        PlayerPokemon = playerPokemon;
        EnemyPokemon = enemyPokemon;
    }

    public int CalculateDamage(Move move, Pokemon attacker, Pokemon defender)
    {
        int attack =
            move.Category == MoveCategory.Physical
            ? attacker.Attack
            : attacker.SpecialAttack;

        int defense =
            move.Category == MoveCategory.Physical
            ? defender.Defense
            : defender.SpecialDefense;

        if (defense <= 0)
            defense = 1;

        double damage =
            (((2.0 * attacker.Level / 5.0 + 2.0)
            * move.Power
            * attack
            / defense)
            / 50.0) + 2.0;

        // Typeneffektivität
        double multiplier =
            TypeEffectiveness.GetMultiplier(move.Type, defender.Type1);

        if (defender.Type2 != null)
        {
            multiplier *= TypeEffectiveness.GetMultiplier(
                move.Type,
                defender.Type2.Value);
        }

        damage *= multiplier;

        // Etwas Zufall wie in Pokémon
        Random random = new();
        damage *= random.Next(85, 101) / 100.0;

        if (damage < 1)
            damage = 1;

        return (int)damage;
    }

    public double GetEffectiveness(Move move, Pokemon defender)
    {
        double multiplier =
            TypeEffectiveness.GetMultiplier(move.Type, defender.Type1);

        if (defender.Type2 != null)
        {
            multiplier *= TypeEffectiveness.GetMultiplier(
                move.Type,
                defender.Type2.Value);
        }

        return multiplier;
    }

    public int UseMove(Move move)
    {
        int damage = CalculateDamage(move, PlayerPokemon, EnemyPokemon);

        EnemyPokemon.CurrentHP -= damage;

        if (EnemyPokemon.CurrentHP < 0)
            EnemyPokemon.CurrentHP = 0;

        return damage;
    }
}