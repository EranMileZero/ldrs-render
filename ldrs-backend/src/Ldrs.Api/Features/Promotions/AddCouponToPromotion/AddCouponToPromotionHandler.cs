using MediatR;
using Ldrs.Infrastructure.Data;
using Ldrs.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ldrs.Api.Features.Promotions.AddCouponToPromotion;

public class AddCouponToPromotionHandler : IRequestHandler<AddCouponToPromotionCommand, Promotion?>
{
    private readonly LdrsDbContext _context;

    public AddCouponToPromotionHandler(LdrsDbContext context)
    {
        _context = context;
    }

    public async Task<Promotion?> Handle(AddCouponToPromotionCommand request, CancellationToken cancellationToken)
    {
        var promotion = await _context.Promotions
            .Include(p => p.PromotionCoupons)
            .FirstOrDefaultAsync(p => p.Id == request.PromotionId && p.InfluencerId == request.UserId, cancellationToken);

        if (promotion == null)
        {
            return null;
        }

        var coupon = await _context.Coupons
            .FirstOrDefaultAsync(c => c.Id == request.CouponId && c.InfluencerId == request.UserId, cancellationToken);

        if (coupon == null)
        {
            return null;
        }

        if (promotion.PromotionCoupons.Any(pc => pc.CouponId == request.CouponId))
        {
            return promotion;
        }

        promotion.PromotionCoupons.Add(new PromotionCoupon
        {
            PromotionId = promotion.Id,
            CouponId = coupon.Id
        });

        promotion.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return promotion;
    }
}
