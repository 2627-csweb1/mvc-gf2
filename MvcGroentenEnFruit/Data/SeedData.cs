using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MvcGroentenEnFruit.Models;

namespace MvcGroentenEnFruit.Data
{
    public class SeedData
    {
        public static async Task EnsurePopulatedAsync(WebApplication app)
        {
            try
            {
                using (var scope = app.Services.CreateScope())
                {                
                    var context = scope.ServiceProvider.GetRequiredService<GFDbContext>();
                    if (!context.Database.CanConnect())
                    {
                        context.Database.Migrate();
                    }
                    if (!context.Artikels.Any())
                    {
                        var sla = new Artikel();
                        sla.ArtikelNaam = "Ijsberg sla";
                        context.Artikels.Add(sla);
                        var tomaat = new Artikel();
                        tomaat.ArtikelNaam = "Roma tomaat";
                        context.Artikels.Add(tomaat);
                        var wortel = new Artikel() ;
                        wortel.ArtikelNaam = "Wortel";
                        context.Artikels.Add(wortel);
                        context.SaveChanges();
                    }
                    await AddIdentityRoleAsync(scope);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        private static async Task AddIdentityRoleAsync(IServiceScope scope)
        {
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            var roleExists = await roleManager.RoleExistsAsync(RolesData.RoleAankoper);
            if (!roleExists)
            {
                var identityRole = new IdentityRole(RolesData.RoleAankoper);
                var result = await roleManager.CreateAsync(identityRole);
                if (result.Succeeded)
                {
                    await AddIdentityUserAsync(userManager);
                }
            }
        }
        private static async Task AddIdentityUserAsync(UserManager<IdentityUser> userManager)
        {
            var userName = RolesData.RoleAankoper;
            var email = "aankoop@pxl.be";
            var password = "8888";
            var user = new IdentityUser(userName);
            user.Email = email;
            var result = await userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                result = await userManager.AddToRoleAsync(user, RolesData.RoleAankoper);
            }

        }
    }
}
