using GymManagementSystemDAL.Entities;
using Microsoft.AspNetCore.Identity;

namespace GymManagementSystemDAL.Data.DataSeed
{
    public class IdentityDbContextSeeding
    {
        public static bool SeedData(
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            try
            {
                var roles = new List<IdentityRole>
                {
                    new() { Name = "Admin" },
                    new() { Name = "SuperAdmin" },
                    new() { Name = "Trainer" },
                    new() { Name = "Member" },
                };

                foreach (var role in roles)
                {
                    if (!roleManager.RoleExistsAsync(role.Name!).Result)
                    {
                        roleManager.CreateAsync(role).Wait();
                    }
                }

                if (!userManager.Users.Any())
                {
                    var mainAdmin = new ApplicationUser
                    {
                        FirstName = "Mena",
                        LastName = "William",
                        UserName = "menawilliam9417@gmail.com",
                        Email = "menawilliam9417@gmail.com",
                        PhoneNumber = "01094373104",
                        EmailConfirmed = true
                    };

                    var mainAdminResult = userManager.CreateAsync(mainAdmin, "P@ssw0rd!").Result;

                    if (mainAdminResult.Succeeded)
                    {
                        userManager.AddToRoleAsync(mainAdmin, "SuperAdmin").Wait();
                    }

                    var admin = new ApplicationUser
                    {
                        FirstName = "Mohamed",
                        LastName = "Ahmed",
                        UserName = "Mohamed.Ahmed@gmail.com",
                        Email = "Mohamed.Ahmed@gmail.com",
                        PhoneNumber = "01094373108",
                        EmailConfirmed = true
                    };

                    var adminResult = userManager.CreateAsync(admin, "P@ssw0rd!").Result;

                    if (adminResult.Succeeded)
                    {
                        userManager.AddToRoleAsync(admin, "Admin").Wait();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seeding Failed : {ex}");
                return false;
            }
        }
    }
}