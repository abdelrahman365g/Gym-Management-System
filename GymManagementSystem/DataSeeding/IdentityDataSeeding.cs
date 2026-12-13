using GymManagementSystem.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace GymManagementSystem.DataSeeding;

public static class IdentityDataSeeding
{
    public static async Task SeedIdentityAsync(RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager, ILogger logger)
    {
        if (!roleManager.Roles.Any())
        {
            await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        if (!userManager.Users.Any())
        {
            var superAdmin = new ApplicationUser
            {
                FirstName = "Gym",
                LastName = "Admin",
                UserName = "GymAdmin",
                Email = "admin@gym.com",
                EmailConfirmed = true,
                PhoneNumber = "01000000000"
            };
            var admin = new ApplicationUser
            {
                FirstName = "Front",
                LastName = "Desk",
                UserName = "FrontDest",
                Email = "dest@gym.com",
                EmailConfirmed = true,
                PhoneNumber = "01100000000"
            };
            var admin02 = new ApplicationUser
            {
                FirstName = "Abdelrahman",
                LastName = "Gaber",
                UserName = "abdelrahman365g",
                Email = "abdelrahman@gym.com",
                EmailConfirmed = true,
                PhoneNumber = "01500000000"
            };
            
            var result = await userManager.CreateAsync(superAdmin, superAdmin.UserName);
            if (result.Succeeded) await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
            
            result =  await userManager.CreateAsync(admin, admin.UserName);
            if (result.Succeeded) await userManager.AddToRoleAsync(admin, "Admin");
            
            result = await userManager.CreateAsync(admin02, admin02.UserName);
            if (result.Succeeded) await userManager.AddToRoleAsync(admin02, "Admin");
            
            logger.LogInformation("User created a new account with password.");
        }
    }
}