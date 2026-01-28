namespace Ldrs.Api.Features.Promotions.CreatePromotion;

public record CreatePromotionRequest(
    string Name,
    decimal Budget,
    string Status,
    int Reach,
    List<Guid> Coupons
);
