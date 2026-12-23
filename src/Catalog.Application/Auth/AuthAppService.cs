using Catalog.Application.Abstractions;
using Catalog.Application.Common;

namespace Catalog.Application.Auth;

public sealed class AuthAppService : IAuthAppService
{
    private readonly IIdentityGateway _identityGateway;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthAppService(IIdentityGateway identityGateway, IJwtTokenGenerator jwtTokenGenerator)
    {
        _identityGateway = identityGateway;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        ValidateCredentials(request.Email, request.Password);

        if (string.IsNullOrWhiteSpace(request.FullName) || request.FullName.Trim().Length < 3)
        {
            throw new ValidationAppException(["O nome completo deve ter pelo menos 3 caracteres."]);
        }

        var result = await _identityGateway.RegisterAsync(
            request.FullName.Trim(),
            request.Email.Trim(),
            request.Password,
            cancellationToken);

        if (!result.Succeeded || result.User is null)
        {
            var errors = result.Errors.Count > 0 ? result.Errors : ["Não foi possível cadastrar o usuário."];

            if (errors.Any(error => error.Contains("already", StringComparison.OrdinalIgnoreCase)
                                    || error.Contains("já", StringComparison.OrdinalIgnoreCase)
                                    || error.Contains("Duplicate", StringComparison.OrdinalIgnoreCase)))
            {
                throw new ConflictException("Já existe um usuário com este e-mail.");
            }

            throw new ValidationAppException(errors);
        }

        return BuildAuthResponse(result.User);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        ValidateCredentials(request.Email, request.Password);

        var user = await _identityGateway.ValidateCredentialsAsync(
            request.Email.Trim(),
            request.Password,
            cancellationToken);

        if (user is null)
        {
            throw new UnauthorizedAppException("E-mail ou senha inválidos.");
        }

        return BuildAuthResponse(user);
    }

    private AuthResponse BuildAuthResponse(IdentityUserInfo user)
    {
        var token = _jwtTokenGenerator.Generate(user);
        return new AuthResponse(token.AccessToken, token.ExpiresAtUtc, user.Id, user.Email, user.FullName);
    }

    private static void ValidateCredentials(string email, string password)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            errors.Add("Informe um e-mail válido.");
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            errors.Add("Informe a senha.");
        }

        if (errors.Count > 0)
        {
            throw new ValidationAppException(errors);
        }
    }
}
