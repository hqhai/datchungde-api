using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Commands;

public record AddGroupMemberCommand(
    string GroupId,
    string UserId,
    string Role = "Member"
) : IRequest<GroupMemberDto>;
