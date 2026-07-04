using GymManagment.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.DAL.WebAppContexts
{
    public class IdentityDataSeeding
    {
        public static async Task SeedIdentityData(RoleManager<IdentityRole> roleManager,
                                              UserManager<ApplicationUser> userManager,
                                              ILogger logger,
                                              CancellationToken ct = default)
        {
            try
            {
                // check if users or roles exists or not
                bool HasUsers = await userManager.Users.AnyAsync(ct);
                bool HasRoles = await roleManager.Roles.AnyAsync(ct);

                if (HasUsers && HasRoles) return;

                // create roles
                var roles = new List<IdentityRole>()
            {
                new IdentityRole("SuperAdmin"),
                new IdentityRole("Admin")

            };

                foreach (var role in roles)
                {
                    if (!await roleManager.RoleExistsAsync(role.Name))
                    {
                        var roleResult = await roleManager.CreateAsync(role);
                        if (!roleResult.Succeeded)
                        {
                            logger.LogError($"Failed To Add Role {role.Name}");
                        }
                    }
                }

                // users
                if (!HasRoles)
                {
                    var mainAdmin = new ApplicationUser()
                    {
                        FirstName = "Myar",
                        LastName = "Mohamed",
                        Email = "myar@gmail.com",
                        UserName = "MyarMohamed",
                        PhoneNumber = "01276342416"
                    };
                    await userManager.CreateAsync(mainAdmin, "P@ssw0rd");
                    await userManager.AddToRoleAsync(mainAdmin, "SuperAdmin");

                    var Admin = new ApplicationUser()
                    {
                        FirstName = "Hagar",
                        LastName = "Mohamed",
                        Email = "Hagar@gmail.com",
                        UserName = "HagarMohamed",
                        PhoneNumber = "01276342420"
                    };
                    await userManager.CreateAsync(Admin, "P@ssw0rd");
                    await userManager.AddToRoleAsync(Admin, "Admin");

                    logger.LogInformation("Identity Seeded Sucessfully");
                }

            }

            catch (Exception ex)
            {
                logger.LogError(ex.Message);
                return;
            }
        }
    }
}
