using MediatR;
using Ldrs.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Ldrs.Core.Entities;

namespace Ldrs.Api.Features.Chat.ListChats;

public class ListChatsHandler : IRequestHandler<ListChatsQuery, List<Ldrs.Core.Entities.Chat>>
{
    private readonly LdrsDbContext _context;

    public ListChatsHandler(LdrsDbContext context)
    {
        _context = context;
    }

    public async Task<List<Ldrs.Core.Entities.Chat>> Handle(ListChatsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Chats
            .Include(c => c.Coupon)
            .Include(c => c.Consumer)
            .Where(c => c.ConsumerId == request.UserId || c.Coupon.InfluencerId == request.UserId)
            .OrderByDescending(c => c.UpdatedAt)
            .ToListAsync(cancellationToken);
    }
}
