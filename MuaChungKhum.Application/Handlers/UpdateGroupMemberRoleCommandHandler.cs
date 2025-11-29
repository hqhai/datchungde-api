using MediatR;
using MuaChungKhum.Application.Commands;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Interfaces;

namespace MuaChungKhum.Application.Handlers;

public class UpdateGroupMemberRoleCommandHandler : IRequestHandler<UpdateGroupMemberRoleCommand, GroupMemberDto>
{
    private readonly IGroupMemberRepository _groupMemberRepository;

    public UpdateGroupMemberRoleCommandHandler(IGroupMemberRepository groupMemberRepository)
    {
        _groupMemberRepository = groupMemberRepository;
    }

    public async Task<GroupMemberDto> Handle(UpdateGroupMemberRoleCommand request, CancellationToken cancellationToken)
    {
        var member = await _groupMemberRepository.GetByGroupAndUserAsync(request.GroupId, request.UserId);

        if (member == null)
        {
            throw new InvalidOperationException("Group member not found");
        }

        member.Role = request.Role;

        var updatedMember = await _groupMemberRepository.UpdateAsync(member);

        return new GroupMemberDto
        {
            Id = updatedMember.Id,
            GroupId = updatedMember.GroupId,
            UserId = updatedMember.UserId,
            Role = updatedMember.Role,
            JoinedAt = updatedMember.JoinedAt
        };
    }
}
