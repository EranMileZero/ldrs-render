using MediatR;
using Ldrs.Core.Entities;

namespace Ldrs.Api.Features.Chat.ListChats;

public record ListChatsQuery(Guid UserId) : IRequest<List<Ldrs.Core.Entities.Chat>>;
