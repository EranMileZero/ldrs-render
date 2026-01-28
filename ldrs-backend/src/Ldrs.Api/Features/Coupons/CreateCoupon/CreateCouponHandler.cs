using MediatR;
using Ldrs.Infrastructure.Data;
using Ldrs.Core.Entities;

namespace Ldrs.Api.Features.Coupons.CreateCoupon;

public class CreateCouponHandler : IRequestHandler<CreateCouponCommand, Coupon>
{
    private readonly LdrsDbContext _context;

    public CreateCouponHandler(LdrsDbContext context)
    {
        _context = context;
    }

    public async Task<Coupon> Handle(CreateCouponCommand request, CancellationToken cancellationToken)
    {
        var coupon = new Coupon
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            Code = request.Code,
            Discount = request.Discount,
            Brand = request.Brand,
            InfluencerId = request.InfluencerId,
            Expiry = request.Expiry,
            Category = request.Category,
            Image = request.Image,
            OriginalPrice = request.OriginalPrice,
            Price = request.Price,
            Location = request.Location,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Coupons.Add(coupon);
        await _context.SaveChangesAsync(cancellationToken);

        return coupon;
    }
}
