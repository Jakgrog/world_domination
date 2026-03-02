namespace GameService.Domain;

public sealed class AttackResolver
{
    public AttackResolution Resolve(int attackerUnits, int defenderUnits, IDiceRoller diceRoller)
    {
        ArgumentNullException.ThrowIfNull(diceRoller);

        if (attackerUnits < 2)
        {
            throw new GameRuleViolationException("Attacker needs at least 2 units to attack.");
        }

        if (defenderUnits < 1)
        {
            throw new GameRuleViolationException("Defender territory must have at least 1 unit.");
        }

        var attackerDiceCount = Math.Min(3, attackerUnits - 1);
        var defenderDiceCount = Math.Min(2, defenderUnits);

        var attackerRolls = RollDiceDescending(attackerDiceCount, diceRoller);
        var defenderRolls = RollDiceDescending(defenderDiceCount, diceRoller);

        var comparisons = Math.Min(attackerRolls.Length, defenderRolls.Length);
        var attackerLosses = 0;
        var defenderLosses = 0;

        for (var i = 0; i < comparisons; i++)
        {
            if (attackerRolls[i] > defenderRolls[i])
            {
                defenderLosses++;
            }
            else
            {
                attackerLosses++;
            }
        }

        return new AttackResolution(
            attackerRolls,
            defenderRolls,
            attackerLosses,
            defenderLosses);
    }

    private static int[] RollDiceDescending(int count, IDiceRoller diceRoller)
    {
        var rolls = new int[count];
        for (var i = 0; i < count; i++)
        {
            var roll = diceRoller.Roll();
            if (roll < 1 || roll > 6)
            {
                throw new GameRuleViolationException("Dice roll must be between 1 and 6.");
            }

            rolls[i] = roll;
        }

        Array.Sort(rolls);
        Array.Reverse(rolls);
        return rolls;
    }
}
