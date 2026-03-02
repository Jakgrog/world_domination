using GameService.Domain;

namespace GameService.Domain.Tests;

internal sealed class FixedDiceRoller : IDiceRoller
{
    private readonly Queue<int> _rolls;

    public FixedDiceRoller(params int[] rolls)
    {
        _rolls = new Queue<int>(rolls);
    }

    public int Roll()
    {
        if (_rolls.Count == 0)
        {
            throw new InvalidOperationException("No more fixed dice rolls available.");
        }

        return _rolls.Dequeue();
    }
}
