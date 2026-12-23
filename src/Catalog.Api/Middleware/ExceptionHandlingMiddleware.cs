using System.Net;
using System.Text.Json;
using Catalog.Application.Common;
using Catalog.Domain.Common;

namespace Catalog.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            await WriteErrorAsync(context, exception);
        }
    }

    private async Task WriteErrorAsync(HttpContext context, Exception exception)
    {
        var (status, title, errors) = exception switch
        {
            DomainException domain => (HttpStatusCode.BadRequest, domain.Message, (IReadOnlyList<string>?)null),
            ValidationAppException validation => (HttpStatusCode.BadRequest, "Dados inválidos.", validation.Errors),
            UnauthorizedAppException unauthorized => (HttpStatusCode.Unauthorized, unauthorized.Message, null),
            NotFoundException notFound => (HttpStatusCode.NotFound, notFound.Message, null),
            ConflictException conflict => (HttpStatusCode.Conflict, conflict.Message, null),
            _ => (HttpStatusCode.InternalServerError, "Ocorreu um erro inesperado.", null)
        };

        if (status == HttpStatusCode.InternalServerError)
        {
            _logger.LogError(exception, "Erro não tratado.");
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)status;

        var payload = new
        {
            status = (int)status,
            title,
            errors
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
}
