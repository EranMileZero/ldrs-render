using MediatR;
using Ldrs.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Ldrs.Core.Entities;

namespace Ldrs.Api.Features.Promotions.ListPromotions;

public class ListPromotionsHandler : IRequestHandler<ListPromotionsQuery, List<Promotion>>
{
    private readonly LdrsDbContext _context;

    public ListPromotionsHandler(LdrsDbContext context)
    {
        _context = context;
    }

    public async Task<List<Promotion>> Handle(ListPromotionsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Promotions
            .Where(p => p.InfluencerId == request.UserId)
            .Include(p => p.PromotionCoupons)
            .ToListAsync(cancellationToken);
    }
}
