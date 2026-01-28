namespace Ldrs.Core.Entities;

public class PromotionCoupon
{
    public Guid PromotionId { get; set; }
    public Promotion? Promotion { get; set; }
    public Guid CouponId { get; set; }
    public Coupon? Coupon { get; set; }
}
