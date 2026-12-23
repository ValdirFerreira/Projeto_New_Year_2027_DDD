using Catalog.Application.Abstractions;
using Microsoft.AspNetCore.Identity;

namespace Catalog.Infrastructure.Identity;

public sealed class IdentityGateway : IIdentityGateway
{
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityGateway(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<(bool Succeeded, IdentityUserInfo? User, IReadOnlyList<string> Errors)> RegisterAsync(
        string fullName,
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        var existing = await _userManager.FindByEmailAsync(email);
        if (existing is not null)
        {
            return (false, null, ["Já existe um usuário com este e-mail."]);
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = fullName,
            EmailConfirmed = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            return (false, null, result.Errors.Select(error => error.Description).ToList());
        }

        return (true, new IdentityUserInfo(user.Id, user.Email!, user.FullName), []);
    }

    public async Task<IdentityUserInfo?> ValidateCredentialsAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            return null;
        }

        var valid = await _userManager.CheckPasswordAsync(user, password);
        return valid ? new IdentityUserInfo(user.Id, user.Email!, user.FullName) : null;
    }
}
