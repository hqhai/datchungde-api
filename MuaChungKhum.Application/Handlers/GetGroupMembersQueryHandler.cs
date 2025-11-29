using MediatR;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Application.Queries;

namespace MuaChungKhum.Application.Handlers;

public class GetGroupMembersQueryHandler : IRequestHandler<GetGroupMembersQuery, List<GroupMemberDto>>
{
    private readonly IGroupMemberRepository _groupMemberRepository;

    public GetGroupMembersQueryHandler(IGroupMemberRepository groupMemberRepository)
    {
        _groupMemberRepository = groupMemberRepository;
    }

    public async Task<List<GroupMemberDto>> Handle(GetGroupMembersQuery request, CancellationToken cancellationToken)
    {
        var members = await _groupMemberRepository.GetByGroupIdAsync(request.GroupId);

        return members.Select(member => new GroupMemberDto
        {
            Id = member.Id,
            GroupId = member.GroupId,
            UserId = member.UserId,
            Role = member.Role,
            JoinedAt = member.JoinedAt
        }).ToList();
    }
}
