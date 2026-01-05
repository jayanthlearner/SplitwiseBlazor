using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SplitwiseBlazor.Models;

namespace SplitwiseBlazor.Data;

public static class DbSeeder
{
    public static void Seed(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        context.Database.Migrate();

        // ---- Seed Identity Users ----
        if (!userManager.Users.Any())
        {
            CreateUser(userManager, "jayanth@test.com", "Jayanth").Wait();
            CreateUser(userManager, "harish@test.com", "Harish").Wait();
            CreateUser(userManager, "ramesh@test.com", "Ramesh").Wait();
            CreateUser(userManager, "sudha@test.com", "Sudha").Wait();
        }

        // ---- Seed User Profiles ----
        if (!context.UserProfiles.Any())
        {
            var users = userManager.Users.ToList();

            foreach (var user in users)
            {
                context.UserProfiles.Add(new UserProfile
                {
                    IdentityUserId = user.Id,
                    Name = user.UserName!.Split('@')[0]
                });
            }

            context.SaveChanges();
        }

        // ---- Seed Group ----
        if (!context.Groups.Any())
        {
            var group = new Group { Name = "Goa Trip" };
            context.Groups.Add(group);
            context.SaveChanges();

            var profiles = context.UserProfiles.ToList();

            foreach (var profile in profiles)
            {
                context.GroupMembers.Add(new GroupMember
                {
                    GroupId = group.Id,
                    UserId = profile.Id
                });
            }

            context.SaveChanges();
        }
    }

    private static async Task CreateUser(
        UserManager<IdentityUser> userManager,
        string email,
        string name)
    {
        var user = new IdentityUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        await userManager.CreateAsync(user, "Test@123");
    }
}
