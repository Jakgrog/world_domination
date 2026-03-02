namespace GameService.Domain;

public sealed record TerritoryState(
    int Id,
    string Name,
    string? OwnerPlayerId,
    int Units,
    IReadOnlyList<int> NeighborIds);

public sealed record MatchState(
    Guid MatchId,
    IReadOnlyList<string> Players,
    string? CurrentTurnPlayerId,
    bool IsCompleted,
    string? WinnerPlayerId,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset LastIncomeTickAtUtc,
    TimeSpan IncomeTickInterval,
    IReadOnlyList<TerritoryState> Territories);
