using MediatR;

namespace Ldrs.Api.Features.Auth.Login;

public record LoginCommand(string Email, string Password) : IRequest<AuthResponse>;

public record AuthResponse(string Token, UserDto User);

public record UserDto(Guid Id, string Name, string Email, string Role);
