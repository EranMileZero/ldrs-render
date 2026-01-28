using Ldrs.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ldrs.Infrastructure.Data;

public class LdrsDbContext : DbContext
{
    public LdrsDbContext(DbContextOptions<LdrsDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Coupon> Coupons { get; set; }
    public DbSet<Promotion> Promotions { get; set; }
    public DbSet<PromotionCoupon> PromotionCoupons { get; set; }
    public DbSet<Chat> Chats { get; set; }
    public DbSet<Message> Messages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure UUID extension
        modelBuilder.HasPostgresExtension("uuid-ossp");

        // Users
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
        
        // Coupons
        modelBuilder.Entity<Coupon>()
            .Property(c => c.Price)
            .HasPrecision(10, 2);
        
        modelBuilder.Entity<Coupon>()
            .Property(c => c.OriginalPrice)
            .HasPrecision(10, 2);
        
        modelBuilder.Entity<Coupon>()
            .Property(c => c.Rating)
            .HasPrecision(3, 2);

        // Promotions
        modelBuilder.Entity<Promotion>()
            .Property(p => p.Revenue)
            .HasPrecision(10, 2);

        // PromotionCoupons (Many-to-Many)
        modelBuilder.Entity<PromotionCoupon>()
            .HasKey(pc => new { pc.PromotionId, pc.CouponId });

        modelBuilder.Entity<PromotionCoupon>()
            .HasOne(pc => pc.Promotion)
            .WithMany(p => p.PromotionCoupons)
            .HasForeignKey(pc => pc.PromotionId);

        modelBuilder.Entity<PromotionCoupon>()
            .HasOne(pc => pc.Coupon)
            .WithMany()
            .HasForeignKey(pc => pc.CouponId);

        // Chats
        modelBuilder.Entity<Chat>()
            .HasOne(c => c.Coupon)
            .WithMany()
            .HasForeignKey(c => c.CouponId);

        modelBuilder.Entity<Chat>()
            .HasOne(c => c.Consumer)
            .WithMany()
            .HasForeignKey(c => c.ConsumerId);

        // Messages
        modelBuilder.Entity<Message>()
            .HasOne(m => m.Chat)
            .WithMany(c => c.Messages)
            .HasForeignKey(m => m.ChatId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Message>()
            .HasOne(m => m.Sender)
            .WithMany()
            .HasForeignKey(m => m.SenderId);
    }
}
