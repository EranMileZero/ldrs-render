using MediatR;
using Ldrs.Core.Entities;

namespace Ldrs.Api.Features.Coupons.CreateCoupon;

public record CreateCouponCommand(
    string Title, 
    string Description,
    string Code, 
    string Discount, 
    string Brand, 
    Guid InfluencerId, 
    DateTime Expiry, 
    string Category, 
    string Image, 
    decimal? OriginalPrice,
    decimal? Price,
    string? Location
) : IRequest<Coupon>;
