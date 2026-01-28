using MediatR;
using Ldrs.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Ldrs.Core.Entities;

namespace Ldrs.Api.Features.Chat.GetMessages;

public class GetMessagesHandler : IRequestHandler<GetMessagesQuery, List<Message>>
{
    private readonly LdrsDbContext _context;

    public GetMessagesHandler(LdrsDbContext context)
    {
        _context = context;
    }

    public async Task<List<Message>> Handle(GetMessagesQuery request, CancellationToken cancellationToken)
    {
        var chat = await _context.Chats
            .Include(c => c.Coupon)
            .FirstOrDefaultAsync(c => c.Id == request.ChatId, cancellationToken);

        if (chat == null) return new List<Message>();

        // Authorization check
        if (chat.ConsumerId != request.UserId && chat.Coupon?.InfluencerId != request.UserId)
        {
            // Unauthorized
            throw new UnauthorizedAccessException("User not part of this chat");
        }

        return await _context.Messages
            .Where(m => m.ChatId == request.ChatId)
            .OrderBy(m => m.SentAt)
            .ToListAsync(cancellationToken);
    }
}
