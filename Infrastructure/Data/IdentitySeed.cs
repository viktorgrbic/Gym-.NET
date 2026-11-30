using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Data
{
    public static class IdentitySeed
    {
        public static readonly string[] Uloge = { "Admin", "Trener", "Clan" };

        public static async Task NapuniAsync(RoleManager<IdentityRole> roleManager,
            UserManager<IdentityUser> userManager, string lozinka)
        {
            foreach (var uloga in Uloge)
            {
                if (!await roleManager.RoleExistsAsync(uloga))
                    await roleManager.CreateAsync(new IdentityRole(uloga));
            }

            await NapraviNalogAsync(userManager, "admin@teretana.rs", lozinka, "Admin");
            await NapraviNalogAsync(userManager, "milan.stankovic@teretana.rs", lozinka, "Trener");
            await NapraviNalogAsync(userManager, "marko.jovanovic@example.com", lozinka, "Clan");
        }

        private static async Task NapraviNalogAsync(UserManager<IdentityUser> userManager,
            string email, string lozinka, string uloga)
        {
            if (await userManager.FindByEmailAsync(email) != null)
                return;

            var korisnik = new IdentityUser { UserName = email, Email = email };
            var rezultat = await userManager.CreateAsync(korisnik, lozinka);

            if (!rezultat.Succeeded)
                throw new InvalidOperationException(
                    "Početni nalog nije napravljen: " + string.Join(" ", rezultat.Errors.Select(e => e.Description)));

            await userManager.AddToRoleAsync(korisnik, uloga);
        }
    }
}