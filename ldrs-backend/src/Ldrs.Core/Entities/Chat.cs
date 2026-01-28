namespace Ldrs.Core.Entities;

public class Chat
{
    public Guid Id { get; set; }
    public Guid CouponId { get; set; }
    public Coupon? Coupon { get; set; }
    public Guid ConsumerId { get; set; }
    public User? Consumer { get; set; }
    public List<Message> Messages { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
