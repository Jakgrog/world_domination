namespace GameService.Api.Configuration;

public sealed class GameOptions
{
    public const string SectionName = "Game";

    public int IncomeTickSeconds { get; set; } = 60;
}
