namespace Ldrs.Core.Entities;

public class Coupon
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Discount { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public Guid InfluencerId { get; set; }
    public User? Influencer { get; set; }
    public DateTime Expiry { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public decimal? OriginalPrice { get; set; }
    public decimal? Price { get; set; }
    public decimal Rating { get; set; }
    public int Reviews { get; set; }
    public string? Location { get; set; }
    public int SoldCount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
