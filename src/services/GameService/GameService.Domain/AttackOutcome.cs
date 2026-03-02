namespace GameService.Domain;

public sealed record AttackOutcome(
    int FromTerritoryId,
    int ToTerritoryId,
    AttackResolution Resolution,
    bool TerritoryConquered,
    bool MatchCompleted,
    string? WinnerPlayerId);
