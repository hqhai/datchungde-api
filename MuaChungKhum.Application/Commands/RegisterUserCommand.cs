using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Commands;

public record RegisterUserCommand(
    string Email,
    string Password,
    string DisplayName
) : IRequest<AuthResponse>;
