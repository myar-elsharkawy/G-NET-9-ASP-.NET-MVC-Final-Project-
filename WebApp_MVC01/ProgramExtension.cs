using GymManagment.DAL.Models;
using GymManagment.DAL.WebAppContexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApp_MVC01.WebAppContexts;

namespace WebApp_MVC01
{
    public static class ProgramExtension
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app) {

            // Seeding
            // Scope ->  unmanaged
            using var scope = app.Services.CreateScope();

            // GymDbContext
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            // Logger
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            // Check if there is any binding migration or not
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            var pendingMigration = await dbContext.Database.GetPendingMigrationsAsync();


            if (pendingMigration.Any())
            {
                await dbContext.Database.MigrateAsync(); // apply update database
            }

            // folder Path
            var seedFolderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GymDataSeeding.SeedAsync(dbContext, seedFolderPath, logger);
            await IdentityDataSeeding.SeedIdentityData(roleManager, userManager, logger );
        }
    }
}
