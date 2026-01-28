using MediatR;
using Ldrs.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Ldrs.Core.Entities;

namespace Ldrs.Api.Features.Coupons.ListCoupons;

public class ListCouponsHandler : IRequestHandler<ListCouponsQuery, List<Coupon>>
{
    private readonly LdrsDbContext _context;

    public ListCouponsHandler(LdrsDbContext context)
    {
        _context = context;
    }

    public async Task<List<Coupon>> Handle(ListCouponsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Coupons.AsQueryable();

        if (!string.IsNullOrEmpty(request.Category))
        {
            query = query.Where(c => c.Category == request.Category);
        }

        if (!string.IsNullOrEmpty(request.Search))
        {
            query = query.Where(c => c.Title.Contains(request.Search) || c.Description.Contains(request.Search));
        }

        if (request.InfluencerId.HasValue)
        {
            query = query.Where(c => c.InfluencerId == request.InfluencerId.Value);
        }

        return await query.ToListAsync(cancellationToken);
    }
}
