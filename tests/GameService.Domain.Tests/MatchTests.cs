using GameService.Domain;

namespace GameService.Domain.Tests;

public sealed class MatchTests
{
    [Fact]
    public void AddPlayer_WhenTwoPlayersJoin_AssignsTerritoriesAndFirstTurn()
    {
        var match = CreateTwoTerritoryMatch();

        match.AddPlayer("player-1");
        match.AddPlayer("player-2");

        var state = match.GetState(DateTimeOffset.UtcNow);

        Assert.Equal("player-1", state.CurrentTurnPlayerId);
        Assert.All(state.Territories, territory => Assert.True(territory.Units >= 3));
    }

    [Fact]
    public void Attack_WhenDefenderFallsToZero_ConquersTerritoryAndCanEndMatch()
    {
        var createdAt = DateTimeOffset.UtcNow;
        var match = CreateTwoTerritoryMatch(createdAt);

        match.AddPlayer("player-1");
        match.AddPlayer("player-2");

        match.GetTerritory(1).Assign("player-1", 5);
        match.GetTerritory(2).Assign("player-2", 1);

        var attack = match.Attack(
            "player-1",
            fromTerritoryId: 1,
            toTerritoryId: 2,
            diceRoller: new FixedDiceRoller(6, 5, 4, 1),
            nowUtc: createdAt);

        Assert.True(attack.TerritoryConquered);
        Assert.True(attack.MatchCompleted);
        Assert.Equal("player-1", attack.WinnerPlayerId);
    }

    [Fact]
    public void ApplyPendingIncome_WhenTickPasses_AddsReinforcements()
    {
        var createdAt = DateTimeOffset.UtcNow;
        var match = CreateTwoTerritoryMatch(createdAt, TimeSpan.FromSeconds(60));
        match.AddPlayer("player-1");
        match.AddPlayer("player-2");

        var unitsBefore = match.GetTerritory(1).Units;
        match.ApplyPendingIncome(createdAt.AddSeconds(60));

        Assert.Equal(unitsBefore + 1, match.GetTerritory(1).Units);
    }

    private static Match CreateTwoTerritoryMatch(
        DateTimeOffset? createdAt = null,
        TimeSpan? incomeTick = null)
    {
        var territories = new[]
        {
            new Territory(1, "A", [2]),
            new Territory(2, "B", [1])
        };

        return new Match(
            Guid.NewGuid(),
            territories,
            createdAt ?? DateTimeOffset.UtcNow,
            incomeTick ?? TimeSpan.FromSeconds(60));
    }
}
