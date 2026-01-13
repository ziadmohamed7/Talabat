using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Talabat.Core.Entities;
using Talabat.Repository.Data;
using Talabat.Repository.Identity;

namespace Talabat.Extensions;

public static class DatabaseMigrationExtensions
{
    public static async Task<WebApplication> ApplyMigrationsAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var services = scope.ServiceProvider;
        var logger = services
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("DatabaseMigration");

        try
        {
            var dbContext = services.GetRequiredService<StoreContext>();
            var IdentityDbContext = services.GetRequiredService<AppIdentityDbContext>();

            await dbContext.Database.MigrateAsync();
            await StoreDataSeeding.SeedAsc(dbContext);

            var userManager = services.GetRequiredService<UserManager<AppUSer>>();
            await AppIdentityDbContextSeed.UsersSeedAsync(userManager);
            // interseptor => talk about soft delete and hard delete 
            await IdentityDbContext.Database.MigrateAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while applying database migrations.");
        }

        return app;
    }
}