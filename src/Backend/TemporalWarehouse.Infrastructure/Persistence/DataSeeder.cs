using Microsoft.EntityFrameworkCore;
using TemporalWarehouse.Application.Abstractions;
using TemporalWarehouse.Domain.Users;

namespace TemporalWarehouse.Infrastructure.Persistence;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext context, IPasswordHasher passwordHasher)
    {
        // Check if admin user already exists
        var adminExists = await context.Users
            .AnyAsync(u => u.Username == "admin" || u.Email == "admin@temporalwarehouse.com");

        if (!adminExists)
        {
            var adminUser = new User(
                email: "admin@temporalwarehouse.com",
                username: "admin",
                passwordHash: passwordHasher.HashPassword("admin123"),
                firstName: "Admin",
                lastName: "User");

            await context.Users.AddAsync(adminUser);
            await context.SaveChangesAsync();
        }

        // Seed sample products if database is empty
        if (!await context.Products.AnyAsync())
        {
            var products = new[]
            {
                new Domain.Products.Product("Wireless Mouse", "ELEC-MOUSE-001", 29.99m, 150),
                new Domain.Products.Product("Mechanical Keyboard", "ELEC-KB-002", 89.99m, 75),
                new Domain.Products.Product("USB-C Cable", "ELEC-CABLE-003", 12.50m, 500),
                new Domain.Products.Product("A4 Copy Paper", "OFF-PAPER-001", 8.99m, 200),
                new Domain.Products.Product("Blue Ballpoint Pen", "OFF-PEN-002", 1.25m, 1000),
                new Domain.Products.Product("Office Chair", "FURN-CHAIR-001", 199.99m, 25),
                new Domain.Products.Product("Desk Lamp", "FURN-LAMP-002", 45.00m, 60)
            };

            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();
        }
    }
}

