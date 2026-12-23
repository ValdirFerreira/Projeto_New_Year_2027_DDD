using Catalog.Application.Auth;
using Catalog.Application.Products;
using Microsoft.Extensions.DependencyInjection;

namespace Catalog.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthAppService, AuthAppService>();
        services.AddScoped<IProductAppService, ProductAppService>();
        return services;
    }
}
