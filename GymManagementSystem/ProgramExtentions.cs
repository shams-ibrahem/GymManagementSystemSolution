using GymManagementSystem.Context;
using GymManagementSystem.DataSeeding;
using GymManagementSystem.Entities.Identity;
using GymManagementSystem.Migrations;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem
{
    public static class ProgramExtentions
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var pending = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();

            if(pending.Count > 0)
            {
                logger.LogInformation("Applyinf {count} pending migrations...", pending.Count);
                await dbContext.Database.MigrateAsync();
            }

            var speedPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GymDataSeeding.SeedAsync(dbContext, speedPath, logger);

            var roLeManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            await IdentityDataSeeding.SeedIdentityAsync(roLeManager, userManager, logger);
        }
    }
}
