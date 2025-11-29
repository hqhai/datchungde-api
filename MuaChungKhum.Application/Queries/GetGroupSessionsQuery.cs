using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Queries;

public record GetGroupSessionsQuery(string GroupId) : IRequest<List<SessionDto>>;
