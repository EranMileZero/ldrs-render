using Ldrs.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ldrs.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(LdrsDbContext context)
    {
        if (await context.Users.AnyAsync())
        {
            return; // Already seeded
        }

        // Users
        var admin = new User
        {
            Id = Guid.NewGuid(),
            Name = "Admin User",
            Email = "admin@ldrs.com",
            PasswordHash = "admin123", // Insecure, matching current implementation
            Role = "admin",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var influencer1 = new User
        {
            Id = Guid.NewGuid(),
            Name = "Influencer One",
            Email = "influencer1@ldrs.com",
            PasswordHash = "pass123",
            Role = "influencer",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var influencer2 = new User
        {
            Id = Guid.NewGuid(),
            Name = "Influencer Two",
            Email = "influencer2@ldrs.com",
            PasswordHash = "pass123",
            Role = "influencer",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var customer = new User
        {
            Id = Guid.NewGuid(),
            Name = "Customer User",
            Email = "customer@ldrs.com",
            PasswordHash = "pass123",
            Role = "consumer", // Assuming 'consumer' is the customer role based on earlier file reads
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Users.AddRange(admin, influencer1, influencer2, customer);

        // Coupons
        var coupon1 = new Coupon
        {
            Id = Guid.NewGuid(),
            Title = "Summer Sale",
            Description = "Get 20% off on all summer wear",
            Code = "SUMMER20",
            Discount = "20%",
            Brand = "Nike",
            InfluencerId = influencer1.Id,
            Expiry = DateTime.UtcNow.AddMonths(1),
            Category = "Fashion",
            Image = "https://example.com/summer.jpg",
            OriginalPrice = 100,
            Price = 80,
            Rating = 4.5m,
            Reviews = 10,
            Location = "Online",
            SoldCount = 5,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var coupon2 = new Coupon
        {
            Id = Guid.NewGuid(),
            Title = "Tech Deal",
            Description = "Latest gadgets at 10% discount",
            Code = "TECH10",
            Discount = "10%",
            Brand = "Samsung",
            InfluencerId = influencer2.Id,
            Expiry = DateTime.UtcNow.AddMonths(2),
            Category = "Electronics",
            Image = "https://example.com/tech.jpg",
            OriginalPrice = 500,
            Price = 450,
            Rating = 4.8m,
            Reviews = 25,
            Location = "Online",
            SoldCount = 15,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Coupons.AddRange(coupon1, coupon2);

        await context.SaveChangesAsync();
    }
}
