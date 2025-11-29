using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Queries;

public record GetSessionByIdQuery(string SessionId) : IRequest<SessionDto?>;
