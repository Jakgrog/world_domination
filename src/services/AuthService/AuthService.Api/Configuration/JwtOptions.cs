namespace AuthService.Api.Configuration;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = "super-secret-key-that-should-be-at-least-32-bytes!";
    public string Issuer { get; set; } = "AuthService";
    public int ExpirationMinutes { get; set; } = 60;
}
