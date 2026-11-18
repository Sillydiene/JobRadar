using Microsoft.AspNetCore.Identity;

namespace JobRadar.Data
{
    public static class IdentitySeeder
    {
        public static readonly string[] Roles = { "Administrateur", "Utilisateur" };

        public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

            // 1. Créer les rôles s'ils n'existent pas
            foreach (var role in Roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Lire le compte administrateur dans les secrets
            var email = config["AdminAccount:Email"];
            var password = config["AdminAccount:Password"];
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return; // pas de secrets sur cet ordinateur : on n'en crée pas
            }

            // 3. Créer l'administrateur s'il n'existe pas
            var admin = await userManager.FindByEmailAsync(email);
            if (admin == null)
            {
                admin = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                var result = await userManager.CreateAsync(admin, password);
                if (!result.Succeeded)
                {
                    return;
                }
            }

            // 4. Lui donner le rôle Administrateur
            if (!await userManager.IsInRoleAsync(admin, "Administrateur"))
            {
                await userManager.AddToRoleAsync(admin, "Administrateur");
            }
        }
    }
}