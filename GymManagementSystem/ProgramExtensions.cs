using GymManagementSystem.Context;
using GymManagementSystem.DataSeeding;
using GymManagementSystem.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem;
    
public static class ProgramExtensions
{
    public static async Task MigrateAndSeed(this WebApplication application)
    {
        using var scope = application.Services.CreateScope();   
        
        var context = scope.ServiceProvider.GetRequiredService<GymDbContext>();
        var logger =  scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        
        var pending = (await context.Database.GetPendingMigrationsAsync()).ToList();

        if (pending.Count > 0)
        {
            logger.LogInformation("Applying {Count} pending migrations: {Migrations}", pending.Count, string.Join(", ", pending));
            await context.Database.MigrateAsync();
        }
        
        var seedPath = Path.Combine(application.Environment.ContentRootPath, "wwwroot", "Files");
        await GymDataSeeding.SeedAsync(context, seedPath, logger);
        
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManger = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        await IdentityDataSeeding.SeedIdentityAsync(roleManager, userManger, logger);
    }
}