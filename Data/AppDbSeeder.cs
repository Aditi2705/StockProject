using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public static class AppDbSeeder
{
    public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
    {
        Console.WriteLine("Seeding roles..."); // ✅ Add this line here

        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        var roles = new List<IdentityRole>
        {
            new IdentityRole
            {
                Id = "1",
                Name = "Admin",
                NormalizedName = "ADMIN"
            },
            new IdentityRole
            {
                Id = "2",
                Name = "User",
                NormalizedName = "USER"
            }
        };

        foreach (var role in roles)
        {
            var exists = await roleManager.RoleExistsAsync(role.Name);
            if (!exists)
            {
                await roleManager.CreateAsync(role);
                Console.WriteLine($"Role '{role.Name}' created.");
            }
            else
            {
                Console.WriteLine($"Role '{role.Name}' already exists.");
            }
        }
    }
}
