using MediatR;
using Ldrs.Core.Entities;

namespace Ldrs.Api.Features.Coupons.UpdateCoupon;

public record UpdateCouponCommand(
    Guid Id,
    string Title, 
    string Description,
    string Code, 
    string Discount, 
    string Brand, 
    DateTime Expiry, 
    string Category, 
    string Image, 
    decimal? OriginalPrice,
    decimal? Price,
    string? Location
) : IRequest<Coupon?>;
