using GameService.Domain;

namespace GameService.Api.Stores;

public interface IMatchStore
{
    Match Create(string hostPlayerId, TimeSpan incomeTickInterval);

    bool TryGet(Guid matchId, out Match match);
}
