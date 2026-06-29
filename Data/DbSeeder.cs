using Microsoft.AspNetCore.Identity;

namespace ClickSambo.API.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndUsersAsync(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            string[] roles = { "Admin", "ApiUser", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            var adminSettings = configuration.GetSection("AdminUser");
            var adminEmail = adminSettings["Email"] ?? "";
            var adminPassword = adminSettings["Password"] ?? "";

            if (!string.IsNullOrEmpty(adminEmail) && await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            var apiUserSettings = configuration.GetSection("ApiUser");
            var apiUserEmail = apiUserSettings["Email"] ?? "";
            var apiUserPassword = apiUserSettings["Password"] ?? "";

            if (!string.IsNullOrEmpty(apiUserEmail) && await userManager.FindByEmailAsync(apiUserEmail) == null)
            {
                var apiUser = new IdentityUser
                {
                    UserName = apiUserEmail,
                    Email = apiUserEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(apiUser, apiUserPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(apiUser, "ApiUser");
                }
            }
        }
    }
}