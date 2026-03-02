using GameService.Domain;

namespace GameService.Domain.Tests;

public sealed class AttackResolverTests
{
    [Fact]
    public void Resolve_WhenAttackerRollsHigher_DefenderLosesUnits()
    {
        var resolver = new AttackResolver();
        var diceRoller = new FixedDiceRoller(6, 5, 1, 4, 3);

        var result = resolver.Resolve(attackerUnits: 5, defenderUnits: 2, diceRoller);

        Assert.Equal(new[] { 6, 5, 1 }, result.AttackerRolls);
        Assert.Equal(new[] { 4, 3 }, result.DefenderRolls);
        Assert.Equal(0, result.AttackerLosses);
        Assert.Equal(2, result.DefenderLosses);
    }

    [Fact]
    public void Resolve_WhenDiceTie_AttackerLoses()
    {
        var resolver = new AttackResolver();
        var diceRoller = new FixedDiceRoller(4, 3, 1, 4, 2);

        var result = resolver.Resolve(attackerUnits: 4, defenderUnits: 2, diceRoller);

        Assert.Equal(1, result.AttackerLosses);
        Assert.Equal(1, result.DefenderLosses);
    }
}
