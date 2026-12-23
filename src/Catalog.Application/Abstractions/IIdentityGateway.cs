namespace Catalog.Application.Abstractions;

public sealed record IdentityUserInfo(string Id, string Email, string FullName);

public interface IIdentityGateway
{
    Task<(bool Succeeded, IdentityUserInfo? User, IReadOnlyList<string> Errors)> RegisterAsync(
        string fullName,
        string email,
        string password,
        CancellationToken cancellationToken = default);

    Task<IdentityUserInfo?> ValidateCredentialsAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default);
}
