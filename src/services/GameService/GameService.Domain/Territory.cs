namespace GameService.Domain;

public sealed class Territory
{
    private readonly HashSet<int> _neighborIds;

    public Territory(int id, string name, IEnumerable<int> neighborIds)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "Territory id must be positive.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Territory name is required.", nameof(name));
        }

        ArgumentNullException.ThrowIfNull(neighborIds);

        _neighborIds = neighborIds.ToHashSet();
        if (_neighborIds.Count == 0)
        {
            throw new ArgumentException("Territory must have at least one neighbor.", nameof(neighborIds));
        }

        if (_neighborIds.Contains(id))
        {
            throw new ArgumentException("Territory cannot be neighbor with itself.", nameof(neighborIds));
        }

        Id = id;
        Name = name.Trim();
    }

    public int Id { get; }

    public string Name { get; }

    public string? OwnerPlayerId { get; private set; }

    public int Units { get; private set; }

    public IReadOnlyCollection<int> NeighborIds => _neighborIds;

    public bool IsNeighbor(int territoryId) => _neighborIds.Contains(territoryId);

    public void Assign(string ownerPlayerId, int units)
    {
        if (string.IsNullOrWhiteSpace(ownerPlayerId))
        {
            throw new ArgumentException("Owner player id is required.", nameof(ownerPlayerId));
        }

        if (units < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(units), "Owned territory must have at least 1 unit.");
        }

        OwnerPlayerId = ownerPlayerId.Trim();
        Units = units;
    }

    public void AddUnits(int units)
    {
        if (units < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(units), "Units to add must be at least 1.");
        }

        if (OwnerPlayerId is null)
        {
            throw new GameRuleViolationException("Cannot add units to unowned territory.");
        }

        Units += units;
    }

    public void RemoveUnits(int units)
    {
        if (units < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(units), "Units to remove cannot be negative.");
        }

        if (units > Units)
        {
            throw new GameRuleViolationException("Cannot remove more units than currently available.");
        }

        Units -= units;
        if (Units == 0)
        {
            OwnerPlayerId = null;
        }
    }
}
