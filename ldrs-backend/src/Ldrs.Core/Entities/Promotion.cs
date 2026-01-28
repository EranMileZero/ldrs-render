namespace Ldrs.Core.Entities;

public class Promotion
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public int Reach { get; set; }
    public decimal Budget { get; set; }
    public int Conversions { get; set; }
    public decimal Revenue { get; set; }
    public Guid InfluencerId { get; set; }
    public User? Influencer { get; set; }
    public List<PromotionCoupon> PromotionCoupons { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
