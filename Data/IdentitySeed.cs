using Microsoft.AspNetCore.Identity;
using NexusManagementSystem.Data;
using NexusManagementSystem.Models;

namespace NexusManagementSystem.Data;

public static class IdentitySeed
{
    private static readonly string[] Roles =
    [
        "SystemAdmin",
        "QAManager",
        "Inspector",
        "FloorManager"
    ];

    public static async Task InitializeAsync(
        IServiceProvider serviceProvider,
        IConfiguration configuration)
    {
        using var scope = serviceProvider.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<NexusDbContext>();

        await db.Database.EnsureCreatedAsync();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<NexusUser>>();

        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(
                    new IdentityRole(role));
            }
        }

        await CreateUser(
            userManager, configuration,
            "BootstrapAdmin", "SystemAdmin");

        await CreateUser(
            userManager, configuration,
            "BootstrapQa", "QAManager");

        await CreateUser(
            userManager, configuration,
            "BootstrapInspector", "Inspector");
    }

    private static async Task CreateUser(
        UserManager<NexusUser> manager,
        IConfiguration configuration,
        string section,
        string role)
    {
        var username = configuration[$"{section}:Username"];
        var email = configuration[$"{section}:Email"];
        var password = configuration[$"{section}:Password"];

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var user = await manager.FindByNameAsync(username);

        if (user == null)
        {
            user = new NexusUser
            {
                UserName = username,
                Email = email,
                DisplayName = username,
                EmailConfirmed = true
            };

            var result = await manager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ",
                        result.Errors.Select(e => e.Description)));
            }
        }

        if (!await manager.IsInRoleAsync(user, role))
        {
            await manager.AddToRoleAsync(user, role);
        }
    }
}