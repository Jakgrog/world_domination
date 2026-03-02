namespace GameService.Domain;

public sealed class Match
{
    private readonly Dictionary<int, Territory> _territoriesById;
    private readonly List<string> _players = [];
    private readonly AttackResolver _attackResolver;

    public Match(
        Guid id,
        IEnumerable<Territory> territories,
        DateTimeOffset createdAtUtc,
        TimeSpan incomeTickInterval,
        AttackResolver? attackResolver = null)
    {
        if (incomeTickInterval <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(incomeTickInterval), "Income tick interval must be positive.");
        }

        ArgumentNullException.ThrowIfNull(territories);

        _territoriesById = territories.ToDictionary(t => t.Id, t => t);
        if (_territoriesById.Count == 0)
        {
            throw new ArgumentException("A match must contain at least one territory.", nameof(territories));
        }

        Id = id;
        CreatedAtUtc = createdAtUtc;
        LastIncomeTickAtUtc = createdAtUtc;
        IncomeTickInterval = incomeTickInterval;
        _attackResolver = attackResolver ?? new AttackResolver();
    }

    public Guid Id { get; }

    public DateTimeOffset CreatedAtUtc { get; }

    public DateTimeOffset LastIncomeTickAtUtc { get; private set; }

    public TimeSpan IncomeTickInterval { get; }

    public string? CurrentTurnPlayerId { get; private set; }

    public bool IsCompleted { get; private set; }

    public string? WinnerPlayerId { get; private set; }

    public IReadOnlyList<string> Players => _players.AsReadOnly();

    public Territory GetTerritory(int territoryId)
    {
        if (!_territoriesById.TryGetValue(territoryId, out var territory))
        {
            throw new GameRuleViolationException($"Territory '{territoryId}' was not found in this match.");
        }

        return territory;
    }

    public void AddPlayer(string playerId)
    {
        if (IsCompleted)
        {
            throw new GameRuleViolationException("Cannot add players to a completed match.");
        }

        if (string.IsNullOrWhiteSpace(playerId))
        {
            throw new GameRuleViolationException("Player id is required.");
        }

        var normalizedPlayerId = playerId.Trim();
        if (_players.Any(p => string.Equals(p, normalizedPlayerId, StringComparison.OrdinalIgnoreCase)))
        {
            throw new GameRuleViolationException($"Player '{normalizedPlayerId}' is already in the match.");
        }

        if (_players.Count >= 2)
        {
            throw new GameRuleViolationException("Only 2 players are supported in this first project scope.");
        }

        _players.Add(normalizedPlayerId);

        if (_players.Count == 2)
        {
            AssignInitialTerritories();
        }
    }

    public AttackOutcome Attack(
        string playerId,
        int fromTerritoryId,
        int toTerritoryId,
        IDiceRoller diceRoller,
        DateTimeOffset nowUtc)
    {
        if (string.IsNullOrWhiteSpace(playerId))
        {
            throw new GameRuleViolationException("Player id is required.");
        }

        ArgumentNullException.ThrowIfNull(diceRoller);
        ApplyPendingIncome(nowUtc);

        if (_players.Count < 2)
        {
            throw new GameRuleViolationException("Match requires 2 players before attacks are allowed.");
        }

        if (IsCompleted)
        {
            throw new GameRuleViolationException("Match is already completed.");
        }

        var normalizedPlayerId = playerId.Trim();
        if (!string.Equals(CurrentTurnPlayerId, normalizedPlayerId, StringComparison.OrdinalIgnoreCase))
        {
            throw new GameRuleViolationException("It is not this player's turn.");
        }

        var from = GetTerritory(fromTerritoryId);
        var to = GetTerritory(toTerritoryId);

        if (!string.Equals(from.OwnerPlayerId, normalizedPlayerId, StringComparison.OrdinalIgnoreCase))
        {
            throw new GameRuleViolationException("Attack origin territory is not owned by the attacking player.");
        }

        if (string.Equals(to.OwnerPlayerId, normalizedPlayerId, StringComparison.OrdinalIgnoreCase))
        {
            throw new GameRuleViolationException("Cannot attack your own territory.");
        }

        if (!from.IsNeighbor(to.Id))
        {
            throw new GameRuleViolationException("Attack destination must be adjacent to the origin territory.");
        }

        if (from.Units < 2)
        {
            throw new GameRuleViolationException("Attack origin territory must have at least 2 units.");
        }

        if (to.Units < 1)
        {
            throw new GameRuleViolationException("Attack destination territory must have at least 1 unit.");
        }

        var resolution = _attackResolver.Resolve(from.Units, to.Units, diceRoller);

        from.RemoveUnits(resolution.AttackerLosses);
        to.RemoveUnits(resolution.DefenderLosses);

        var territoryConquered = false;
        if (to.Units == 0)
        {
            territoryConquered = true;
            var unitsToMove = Math.Min(3, from.Units - 1);
            if (unitsToMove < 1)
            {
                unitsToMove = 1;
            }

            from.RemoveUnits(unitsToMove);
            to.Assign(normalizedPlayerId, unitsToMove);
        }

        EvaluateGameCompletion(normalizedPlayerId);
        if (!IsCompleted)
        {
            SwitchTurn(normalizedPlayerId);
        }

        return new AttackOutcome(
            from.Id,
            to.Id,
            resolution,
            territoryConquered,
            IsCompleted,
            WinnerPlayerId);
    }

    public void ApplyPendingIncome(DateTimeOffset nowUtc)
    {
        if (_players.Count < 2 || IsCompleted || nowUtc <= LastIncomeTickAtUtc)
        {
            return;
        }

        var elapsed = nowUtc - LastIncomeTickAtUtc;
        var pendingTicks = (int)(elapsed.Ticks / IncomeTickInterval.Ticks);
        if (pendingTicks <= 0)
        {
            return;
        }

        for (var i = 0; i < pendingTicks; i++)
        {
            ApplyIncomeForAllPlayers();
        }

        LastIncomeTickAtUtc = LastIncomeTickAtUtc.AddTicks(IncomeTickInterval.Ticks * pendingTicks);
    }

    public MatchState GetState(DateTimeOffset nowUtc)
    {
        ApplyPendingIncome(nowUtc);

        var territories = _territoriesById
            .Values
            .OrderBy(t => t.Id)
            .Select(t => new TerritoryState(
                t.Id,
                t.Name,
                t.OwnerPlayerId,
                t.Units,
                t.NeighborIds.OrderBy(n => n).ToArray()))
            .ToArray();

        return new MatchState(
            Id,
            _players.ToArray(),
            CurrentTurnPlayerId,
            IsCompleted,
            WinnerPlayerId,
            CreatedAtUtc,
            LastIncomeTickAtUtc,
            IncomeTickInterval,
            territories);
    }

    private void AssignInitialTerritories()
    {
        var territories = _territoriesById.Values.OrderBy(t => t.Id).ToList();
        for (var i = 0; i < territories.Count; i++)
        {
            territories[i].Assign(_players[i % 2], 3);
        }

        CurrentTurnPlayerId = _players[0];
    }

    private void ApplyIncomeForAllPlayers()
    {
        foreach (var playerId in _players)
        {
            var ownedTerritories = _territoriesById
                .Values
                .Where(t => string.Equals(t.OwnerPlayerId, playerId, StringComparison.OrdinalIgnoreCase))
                .OrderBy(t => t.Id)
                .ToList();

            if (ownedTerritories.Count == 0)
            {
                continue;
            }

            var reinforcementUnits = Math.Max(1, ownedTerritories.Count / 3);
            for (var i = 0; i < reinforcementUnits; i++)
            {
                ownedTerritories[i % ownedTerritories.Count].AddUnits(1);
            }
        }
    }

    private void EvaluateGameCompletion(string candidateWinnerId)
    {
        var hasConqueredAllTerritories = _territoriesById.Values.All(
            territory => string.Equals(territory.OwnerPlayerId, candidateWinnerId, StringComparison.OrdinalIgnoreCase));

        if (hasConqueredAllTerritories)
        {
            IsCompleted = true;
            WinnerPlayerId = candidateWinnerId;
            CurrentTurnPlayerId = null;
        }
    }

    private void SwitchTurn(string currentPlayerId)
    {
        CurrentTurnPlayerId = _players
            .Single(playerId => !string.Equals(playerId, currentPlayerId, StringComparison.OrdinalIgnoreCase));
    }
}
