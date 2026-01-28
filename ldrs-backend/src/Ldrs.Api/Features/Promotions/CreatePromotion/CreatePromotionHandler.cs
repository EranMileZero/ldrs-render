using MediatR;
using Ldrs.Infrastructure.Data;
using Ldrs.Core.Entities;

namespace Ldrs.Api.Features.Promotions.CreatePromotion;

public class CreatePromotionHandler : IRequestHandler<CreatePromotionCommand, Promotion>
{
    private readonly LdrsDbContext _context;

    public CreatePromotionHandler(LdrsDbContext context)
    {
        _context = context;
    }

    public async Task<Promotion> Handle(CreatePromotionCommand request, CancellationToken cancellationToken)
    {
        var promotion = new Promotion
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Budget = request.Budget,
            Status = request.Status,
            Reach = request.Reach,
            InfluencerId = request.InfluencerId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        if (request.CouponIds != null && request.CouponIds.Any())
        {
             foreach (var couponId in request.CouponIds)
             {
                 promotion.PromotionCoupons.Add(new PromotionCoupon
                 {
                     PromotionId = promotion.Id,
                     CouponId = couponId
                 });
             }
        }

        _context.Promotions.Add(promotion);
        await _context.SaveChangesAsync(cancellationToken);

        return promotion;
    }
}
