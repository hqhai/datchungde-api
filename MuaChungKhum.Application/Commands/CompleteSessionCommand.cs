using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Commands;

public record CompleteSessionCommand(string SessionId) : IRequest<SessionDto>;
