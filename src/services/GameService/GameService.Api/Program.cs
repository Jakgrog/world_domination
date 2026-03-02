using GameService.Api.Configuration;
using GameService.Api.Models;
using GameService.Api.Stores;
using GameService.Domain;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader()));
builder.Services.Configure<GameOptions>(builder.Configuration.GetSection(GameOptions.SectionName));
builder.Services.AddSingleton<IMatchStore, InMemoryMatchStore>();
builder.Services.AddSingleton<IDiceRoller, RandomDiceRoller>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();

app.MapGet("/", () => Results.Ok(new
{
    service = "GameService.Api",
    status = "running",
    description = "Starter API for territory conquest gameplay."
}));

app.MapHealthChecks("/health");

app.MapPost("/matches", (CreateMatchRequest request, IMatchStore matchStore, IOptions<GameOptions> gameOptions) =>
{
    if (string.IsNullOrWhiteSpace(request.HostPlayerId))
    {
        return Results.BadRequest("HostPlayerId is required.");
    }

    var tickSeconds = Math.Max(1, gameOptions.Value.IncomeTickSeconds);
    var match = matchStore.Create(request.HostPlayerId.Trim(), TimeSpan.FromSeconds(tickSeconds));

    return Results.Created($"/matches/{match.Id}", match.GetState(DateTimeOffset.UtcNow));
});

app.MapPost("/matches/{matchId:guid}/join", (Guid matchId, JoinMatchRequest request, IMatchStore matchStore) =>
{
    if (!matchStore.TryGet(matchId, out var match))
    {
        return Results.NotFound();
    }

    if (string.IsNullOrWhiteSpace(request.PlayerId))
    {
        return Results.BadRequest("PlayerId is required.");
    }

    try
    {
        lock (match)
        {
            match.AddPlayer(request.PlayerId.Trim());
            return Results.Ok(match.GetState(DateTimeOffset.UtcNow));
        }
    }
    catch (GameRuleViolationException ex)
    {
        return Results.BadRequest(ex.Message);
    }
});

app.MapGet("/matches/{matchId:guid}/state", (Guid matchId, IMatchStore matchStore) =>
{
    if (!matchStore.TryGet(matchId, out var match))
    {
        return Results.NotFound();
    }

    lock (match)
    {
        return Results.Ok(match.GetState(DateTimeOffset.UtcNow));
    }
});

app.MapPost("/matches/{matchId:guid}/attack", (Guid matchId, AttackRequest request, IMatchStore matchStore, IDiceRoller diceRoller) =>
{
    if (!matchStore.TryGet(matchId, out var match))
    {
        return Results.NotFound();
    }

    if (string.IsNullOrWhiteSpace(request.PlayerId))
    {
        return Results.BadRequest("PlayerId is required.");
    }

    try
    {
        lock (match)
        {
            var attackOutcome = match.Attack(
                request.PlayerId.Trim(),
                request.FromTerritoryId,
                request.ToTerritoryId,
                diceRoller,
                DateTimeOffset.UtcNow);

            return Results.Ok(new
            {
                attack = attackOutcome,
                match = match.GetState(DateTimeOffset.UtcNow)
            });
        }
    }
    catch (GameRuleViolationException ex)
    {
        return Results.BadRequest(ex.Message);
    }
});

app.Run();
