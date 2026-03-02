using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AuthService.Api.Configuration;
using AuthService.Api.Data;
using AuthService.Api.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// --- Service registration (same pattern as GameService) ---

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader()));

// Bind the "Jwt" section from appsettings.json to the JwtOptions class.
// Same pattern as GameOptions — builder reads JSON, maps it onto the C# class.
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));

// Register the database context.
// AddDbContext tells the DI container: "when someone asks for AuthDbContext,
// create one connected to PostgreSQL using the 'AuthDb' connection string."
// Unlike AddSingleton (one instance forever), this is AddDbContext which is
// scoped — each HTTP request gets its own DbContext, then it's disposed.
builder.Services.AddDbContext<AuthDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("AuthDb")));

// Set up JWT authentication.
// This tells the framework: "when you see an Authorization header with a Bearer token,
// validate it using these rules."
var jwtKey = builder.Configuration.GetSection("Jwt:Key").Value
    ?? "super-secret-key-that-should-be-at-least-32-bytes!";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration.GetSection("Jwt:Issuer").Value ?? "AuthService",
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// --- Auto-migrate database on startup (development convenience) ---
// This applies any pending migrations so you don't have to run a manual command.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
    db.Database.Migrate();
}

// --- Middleware pipeline ---
// Order matters here! Authentication must come before authorization.

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

// --- Endpoints ---

app.MapGet("/", () => Results.Ok(new
{
    service = "AuthService.Api",
    status = "running",
    description = "Authentication service with JWT and PostgreSQL."
}));

app.MapHealthChecks("/health");

// POST /register — create a new user account
app.MapPost("/register", async (RegisterRequest request, AuthDbContext db) =>
{
    // Validate input
    if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
    {
        return Results.BadRequest("Username and password are required.");
    }

    if (request.Password.Length < 6)
    {
        return Results.BadRequest("Password must be at least 6 characters.");
    }

    // Check if username already exists
    var exists = await db.Users.AnyAsync(u => u.Username == request.Username.Trim());
    if (exists)
    {
        return Results.Conflict("Username is already taken.");
    }

    // Hash the password — BCrypt generates a random salt and hashes in one step.
    // The result looks like "$2a$11$K3GX..." — it includes the salt, so you
    // don't need to store the salt separately.
    var user = new User
    {
        Id = Guid.NewGuid(),
        Username = request.Username.Trim(),
        PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
        CreatedAtUtc = DateTime.UtcNow,
    };

    db.Users.Add(user);
    await db.SaveChangesAsync();

    return Results.Created($"/me", new { user.Id, user.Username });
});

// POST /login — verify credentials and return a JWT token
app.MapPost("/login", async (LoginRequest request, AuthDbContext db, IOptions<JwtOptions> jwtOptions) =>
{
    if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
    {
        return Results.BadRequest("Username and password are required.");
    }

    // Look up user by username
    var user = await db.Users.FirstOrDefaultAsync(u => u.Username == request.Username.Trim());
    if (user is null)
    {
        return Results.Unauthorized();
    }

    // Verify the password against the stored hash.
    // BCrypt.Verify hashes the provided password with the same salt that was
    // used originally, and checks if the result matches the stored hash.
    if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
    {
        return Results.Unauthorized();
    }

    // Password is correct — create a JWT token.
    var opts = jwtOptions.Value;
    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(opts.Key));
    var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    // Claims are key-value pairs stored inside the token.
    // Any service that verifies the token can read these.
    var claims = new[]
    {
        new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
        new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
    };

    var token = new JwtSecurityToken(
        issuer: opts.Issuer,
        claims: claims,
        expires: DateTime.UtcNow.AddMinutes(opts.ExpirationMinutes),
        signingCredentials: credentials);

    var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

    return Results.Ok(new AuthResponse(tokenString));
});

// GET /me — protected endpoint, requires a valid JWT token
app.MapGet("/me", async (ClaimsPrincipal user, AuthDbContext db) =>
{
    // The authentication middleware already validated the token and extracted
    // the claims. ClaimsPrincipal is automatically injected by the framework
    // and contains whatever we put in the token (Sub, UniqueName, etc.)
    var userIdClaim = user.FindFirst(JwtRegisteredClaimNames.Sub)
        ?? user.FindFirst(ClaimTypes.NameIdentifier);

    if (userIdClaim is null || !Guid.TryParse(userIdClaim.Value, out var userId))
    {
        return Results.Unauthorized();
    }

    var dbUser = await db.Users.FindAsync(userId);
    if (dbUser is null)
    {
        return Results.NotFound();
    }

    return Results.Ok(new
    {
        dbUser.Id,
        dbUser.Username,
        dbUser.CreatedAtUtc,
    });
}).RequireAuthorization();

app.Run();
