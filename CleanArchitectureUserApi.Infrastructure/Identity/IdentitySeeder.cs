using CleanArchitectureUserApi.Application.Common.Constants;
using Microsoft.AspNetCore.Identity;

namespace CleanArchitectureUserApi.Infrastructure.Identity
{
    public static class IdentitySeeder
    {
        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roles =
            {
                Roles.IngAdmin,
                Roles.OwnAdmin,
                Roles.Secretaria,
                Roles.Usuario
            };

            foreach (var role in roles)
            {
                var exists = await roleManager.RoleExistsAsync(role);

                if (!exists)
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }
    }
}
