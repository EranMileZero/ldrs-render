using MediatR;
using Ldrs.Core.Entities;

namespace Ldrs.Api.Features.Promotions.ListPromotions;

public record ListPromotionsQuery(Guid UserId) : IRequest<List<Promotion>>;
