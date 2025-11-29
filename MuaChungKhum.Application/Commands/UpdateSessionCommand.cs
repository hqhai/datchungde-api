using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Commands;

public record UpdateSessionCommand(
    string SessionId,
    string? Name,
    string? Status
) : IRequest<SessionDto>;
