using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Commands;

public record CreateSessionCommand(
    string GroupId,
    string Name,
    string BuyerId
) : IRequest<SessionDto>;
