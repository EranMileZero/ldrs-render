using MediatR;
using Ldrs.Core.Entities;

namespace Ldrs.Api.Features.Coupons.ListCoupons;

public record ListCouponsQuery(string? Category, string? Search, Guid? InfluencerId = null) : IRequest<List<Coupon>>;
