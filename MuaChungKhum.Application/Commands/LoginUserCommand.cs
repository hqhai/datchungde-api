using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Commands;

public record LoginUserCommand(
    string Email,
    string Password
) : IRequest<AuthResponse>;
