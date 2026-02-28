using Microsoft.AspNetCore.Identity;
using MonitoringTool.Models;

namespace MonitoringTool.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedData(IApplicationBuilder app)
        {
            using (var scope = app.ApplicationServices.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

                // ADMIN role create
                if (!await roleManager.RoleExistsAsync("Admin"))
                {
                    await roleManager.CreateAsync(new IdentityRole("Admin"));
                }

                // Default Admin user
                var admin = await userManager.FindByNameAsync("masteradmin");

                if (admin == null)
                {
                    admin = new ApplicationUser
                    {
                        UserName = "masteradmin",
                        Email = "admin@mtask.com"
                    };

                    await userManager.CreateAsync(admin, "Admin@123"); 
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }
        }
    }
}
