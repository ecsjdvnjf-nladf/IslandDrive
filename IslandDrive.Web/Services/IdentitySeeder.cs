using IslandDrive.Web.Models;
using Microsoft.AspNetCore.Identity;

namespace IslandDrive.Web.Services;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in new[] { "Admin", "Agent", "Customer" })
        {
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole(role));
        }

        await EnsureUserAsync(users, "admin@islanddrive.test", "Admin#2026!", "System Administrator", new DateTime(1980, 1, 1), "ADMIN-2026", "Admin");
        await EnsureUserAsync(users, "agent1@islanddrive.test", "Agent#2026!", "Rental Agent One", new DateTime(1990, 1, 1), "AGENT-1", "Agent");
        await EnsureUserAsync(users, "agent2@islanddrive.test", "Agent#2026!", "Rental Agent Two", new DateTime(1991, 1, 1), "AGENT-2", "Agent");
        await EnsureUserAsync(users, "customer@islanddrive.test", "Customer#2026!", "Test Customer", DateTime.Today.AddYears(-21), "CUSTOMER-2026", "Customer");
    }

    private static async Task EnsureUserAsync(UserManager<ApplicationUser> users, string email, string password,
        string name, DateTime dateOfBirth, string licenseNumber, string role)
    {
        var user = await users.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = name,
                DateOfBirth = dateOfBirth,
                LicenseNumber = licenseNumber
            };
            var result = await users.CreateAsync(user, password);
            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        if (!await users.IsInRoleAsync(user, role))
            await users.AddToRoleAsync(user, role);
    }
}
