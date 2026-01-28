using MediatR;
using Ldrs.Infrastructure.Data;
using Ldrs.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ldrs.Api.Features.Coupons.UpdateCoupon;

public class UpdateCouponHandler : IRequestHandler<UpdateCouponCommand, Coupon?>
{
    private readonly LdrsDbContext _context;

    public UpdateCouponHandler(LdrsDbContext context)
    {
        _context = context;
    }

    public async Task<Coupon?> Handle(UpdateCouponCommand request, CancellationToken cancellationToken)
    {
        var coupon = await _context.Coupons.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (coupon == null)
        {
            return null;
        }

        coupon.Title = request.Title;
        coupon.Description = request.Description;
        coupon.Code = request.Code;
        coupon.Discount = request.Discount;
        coupon.Brand = request.Brand;
        coupon.Expiry = request.Expiry;
        coupon.Category = request.Category;
        coupon.Image = request.Image;
        coupon.OriginalPrice = request.OriginalPrice;
        coupon.Price = request.Price;
        coupon.Location = request.Location;
        coupon.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return coupon;
    }
}
