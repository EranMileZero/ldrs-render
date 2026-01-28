using Ldrs.Core.Entities;
using Ldrs.Infrastructure.Data;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Shared.Application.Abstractions;
using Shared.Core.Events;

namespace Ldrs.Api.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private readonly LdrsDbContext _context;
    private readonly IMessageBus _messageBus;

    public ChatHub(LdrsDbContext context, IMessageBus messageBus)
    {
        _context = context;
        _messageBus = messageBus;
    }

    public async Task JoinChat(string chatId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, chatId);
    }

    public async Task SendMessage(string chatId, string text)
    {
        if (!Guid.TryParse(chatId, out var chatGuid)) return;

        var userIdString = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdString == null || !Guid.TryParse(userIdString, out var userId)) 
        {
            // Should handle error
            return; 
        }

        var message = new Message
        {
            ChatId = chatGuid,
            SenderId = userId,
            Text = text,
            SentAt = DateTime.UtcNow
        };

        _context.Messages.Add(message);
        await _context.SaveChangesAsync();

        // Broadcast to group
        await Clients.Group(chatId).SendAsync("ReceiveMessage", message);

        await _messageBus.PublishAsync<MessageSent>(new MessageSentEvent
        {
            MessageId = message.Id,
            ChatId = message.ChatId,
            SenderId = message.SenderId,
            Text = message.Text,
            SentAt = message.SentAt
        });
    }

    private class MessageSentEvent : MessageSent
    {
        public Guid MessageId { get; set; }
        public Guid ChatId { get; set; }
        public Guid SenderId { get; set; }
        public string Text { get; set; } = string.Empty;
        public DateTime SentAt { get; set; }
    }
}
