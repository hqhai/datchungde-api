using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Queries;

public record GetUserGroupsQuery(string UserId) : IRequest<List<GroupDto>>;
