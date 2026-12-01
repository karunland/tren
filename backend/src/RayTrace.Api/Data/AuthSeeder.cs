using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RayTrace.Domain.Entities;
using RayTrace.Infrastructure.Persistence;

namespace RayTrace.Api.Data;

public static class AuthSeeder
{
    public static async Task SeedAsync(RayTraceDbContext rayTraceDb)
    {
        await rayTraceDb.Database.MigrateAsync();

        if (await rayTraceDb.Users.AnyAsync())
            return;

        var hasher = new PasswordHasher<User>();

        var admin = new User { Username = "admin", Role = "Admin" };
        admin.PasswordHash = hasher.HashPassword(admin, "admin123");

        var user = new User { Username = "user", Role = "User" };
        user.PasswordHash = hasher.HashPassword(user, "user123");

        rayTraceDb.Users.AddRange(admin, user);
        await rayTraceDb.SaveChangesAsync();
    }
}
