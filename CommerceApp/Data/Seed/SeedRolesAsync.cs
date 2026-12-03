
using Microsoft.AspNetCore.Identity;

namespace CommerceApp.Data.Seed
{
    public static class RoleSeeder
    {
        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { "Customer", "Admin" };

            foreach(var role in roles)
            {
                if(!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync( new IdentityRole(role));
                }
            }
        }
    }
}