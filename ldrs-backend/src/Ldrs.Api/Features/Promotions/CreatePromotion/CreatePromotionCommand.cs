using MediatR;
using Ldrs.Core.Entities;

namespace Ldrs.Api.Features.Promotions.CreatePromotion;

public record CreatePromotionCommand(
    string Name,
    decimal Budget,
    string Status,
    int Reach,
    List<Guid> CouponIds,
    Guid InfluencerId
) : IRequest<Promotion>;
