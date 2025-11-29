using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Commands;

public record UpdateGroupMemberRoleCommand(
    string GroupId,
    string UserId,
    string Role
) : IRequest<GroupMemberDto>;
