using DAL.UserModels;
using Microsoft.AspNetCore.Identity;

namespace UI.Services
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            // الخطوة 1: إنشاء كل الـ Roles
            foreach (var role in new[] { "Admin", "User", "Reviewer", "Operation", "OperationManager" })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // الخطوة 2: إنشاء user لكل Role من الـ Roles الجديدة
            foreach (var role in new[] { "Reviewer", "Operation", "OperationManager" })
            {
                var roleEmail = config[$"SeedUsers:{role}:Email"];
                var rolePassword = config[$"SeedUsers:{role}:Password"];

                if (string.IsNullOrWhiteSpace(roleEmail) || string.IsNullOrWhiteSpace(rolePassword))
                    continue;

                await SeedUserAsync(userManager, roleEmail, rolePassword, role);
            }

            // الـ Admin (زي ما كان)
            var email = config["SeedAdmin:Email"];
            var password = config["SeedAdmin:Password"];
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return;

            await SeedUserAsync(userManager, email, password, "Admin");
        }

        private static async Task SeedUserAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string password,
            string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                    throw new InvalidOperationException(
                        string.Join("; ", result.Errors.Select(e => e.Description)));
            }

            if (!await userManager.IsInRoleAsync(user, role))
                await userManager.AddToRoleAsync(user, role);
        }
    }
}