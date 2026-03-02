namespace Shared.Contracts.Events;

public sealed record GameFinishedEvent(
    Guid MatchId,
    string WinnerPlayerId,
    string LoserPlayerId,
    DateTimeOffset FinishedAtUtc);
