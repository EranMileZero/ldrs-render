using MediatR;
using Ldrs.Core.Entities;

namespace Ldrs.Api.Features.Promotions.AddCouponToPromotion;

public record AddCouponToPromotionCommand(Guid PromotionId, Guid CouponId, Guid UserId) : IRequest<Promotion?>;
