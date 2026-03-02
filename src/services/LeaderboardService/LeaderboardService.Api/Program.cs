var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => Results.Ok(new
{
    service = "LeaderboardService.Api",
    status = "running",
    description = "Starter service. Event consumer + PostgreSQL endpoints are next."
}));

app.MapHealthChecks("/health");

app.Run();
