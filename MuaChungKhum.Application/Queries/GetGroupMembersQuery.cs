using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Queries;

public record GetGroupMembersQuery(string GroupId) : IRequest<List<GroupMemberDto>>;
