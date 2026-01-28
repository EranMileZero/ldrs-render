namespace Ldrs.Api.Features.Coupons.UpdateCoupon;

public record UpdateCouponRequest(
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
);
