using MediatR;
using Ldrs.Api.Features.Auth.Login;

namespace Ldrs.Api.Features.Auth.Register;

public record RegisterCommand(string Name, string Email, string Password, string Role) : IRequest<AuthResponse>;
