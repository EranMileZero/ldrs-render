using MediatR;
using Ldrs.Core.Entities;

namespace Ldrs.Api.Features.Chat.GetMessages;

public record GetMessagesQuery(Guid ChatId, Guid UserId) : IRequest<List<Message>>;
