namespace GameService.Api.Models;

public sealed record CreateMatchRequest(string HostPlayerId);

public sealed record JoinMatchRequest(string PlayerId);

public sealed record AttackRequest(string PlayerId, int FromTerritoryId, int ToTerritoryId);
