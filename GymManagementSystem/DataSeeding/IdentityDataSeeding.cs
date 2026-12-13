using GymManagementSystem.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace GymManagementSystem.DataSeeding
{
    public static class IdentityDataSeeding
    {
        public static async Task SeedIdentityAsync(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager, ILogger logger)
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
                    PhoneNumber = "01100000000"
                };

                var admin = new ApplicationUser
                {
                    FirstName = "Front",
                    LastName = "Desk",
                    UserName = "FrontDesk",
                    Email = "desk@gym.com",
                    PhoneNumber = "01100000000"
                };

                var admin02 = new ApplicationUser
                {
                    FirstName = "Aliaa",
                    LastName = "Tarek",
                    UserName = "AliaaTarek",
                    Email = "aliaatarek@gym.com",
                    PhoneNumber = "01100000000"
                };

                var result = await userManager.CreateAsync(superAdmin, "P@ssw0rd");

                if (result.Succeeded) await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");

                 result = await userManager.CreateAsync(admin, "P@ssw0rd");

                if (result.Succeeded) await userManager.AddToRoleAsync(admin, "Admin");

                 result = await userManager.CreateAsync(admin02, "P@ssw0rd");

                if (result.Succeeded) await userManager.AddToRoleAsync(admin02, "Admin");

                logger.LogInformation("Seed Identity Users.");
            }
        }
    }
}
