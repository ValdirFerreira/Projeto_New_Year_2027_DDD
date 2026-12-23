using Catalog.Domain.Products;
using Catalog.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Catalog.Infrastructure.Persistence;

public static class DatabaseSeeder
{
    public const string DemoEmail = "admin@catalog.local";
    public const string DemoPassword = "Admin@123";

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseSeeder");
        var dbContext = provider.GetRequiredService<AppDbContext>();
        var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();

        await dbContext.Database.EnsureCreatedAsync();

        var admin = await userManager.FindByEmailAsync(DemoEmail);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = DemoEmail,
                Email = DemoEmail,
                FullName = "Administrador Catalog",
                EmailConfirmed = true,
                CreatedAtUtc = DateTime.UtcNow
            };

            var created = await userManager.CreateAsync(admin, DemoPassword);
            if (!created.Succeeded)
            {
                throw new InvalidOperationException(
                    "Falha ao criar usuário demo: " + string.Join(", ", created.Errors.Select(error => error.Description)));
            }

            logger.LogInformation("Usuário demo criado: {Email}", DemoEmail);
        }

        if (!await dbContext.Products.AnyAsync())
        {
            dbContext.Products.AddRange(
                Product.Create("Notebook Ultra 14", "Notebook para desenvolvimento e estudos.", 4599.90m, 12, admin.Id),
                Product.Create("Mouse Sem Fio", "Mouse ergonômico com conexão Bluetooth.", 129.90m, 40, admin.Id),
                Product.Create("Teclado Mecânico", "Teclado ABNT2 com switches táteis.", 349.00m, 18, admin.Id));

            await dbContext.SaveChangesAsync();
            logger.LogInformation("Produtos de demonstração cadastrados.");
        }
    }
}
