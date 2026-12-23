namespace Catalog.Application.Abstractions;

public sealed record JwtToken(string AccessToken, DateTime ExpiresAtUtc);

public interface IJwtTokenGenerator
{
    JwtToken Generate(IdentityUserInfo user);
}
