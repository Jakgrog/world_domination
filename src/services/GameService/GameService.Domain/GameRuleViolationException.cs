namespace GameService.Domain;

public sealed class GameRuleViolationException : InvalidOperationException
{
    public GameRuleViolationException(string message)
        : base(message)
    {
    }
}
