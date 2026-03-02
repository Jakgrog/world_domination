using System.Collections.Concurrent;
using GameService.Domain;

namespace GameService.Api.Stores;

public sealed class InMemoryMatchStore : IMatchStore
{
    private readonly ConcurrentDictionary<Guid, Match> _matches = new();

    public Match Create(string hostPlayerId, TimeSpan incomeTickInterval)
    {
        var match = new Match(
            Guid.NewGuid(),
            MapDefinition.CreateDefaultTerritories(),
            DateTimeOffset.UtcNow,
            incomeTickInterval);

        match.AddPlayer(hostPlayerId);
        _matches[match.Id] = match;
        return match;
    }

    public bool TryGet(Guid matchId, out Match match)
    {
        if (_matches.TryGetValue(matchId, out var existingMatch))
        {
            match = existingMatch;
            return true;
        }

        match = null!;
        return false;
    }
}
