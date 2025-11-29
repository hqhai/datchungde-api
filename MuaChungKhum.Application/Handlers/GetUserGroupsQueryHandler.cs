using MediatR;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Application.Queries;

namespace MuaChungKhum.Application.Handlers;

public class GetUserGroupsQueryHandler : IRequestHandler<GetUserGroupsQuery, List<GroupDto>>
{
    private readonly IGroupMemberRepository _groupMemberRepository;
    private readonly IGroupRepository _groupRepository;
    private readonly IUserRepository _userRepository;

    public GetUserGroupsQueryHandler(
        IGroupMemberRepository groupMemberRepository,
        IGroupRepository groupRepository,
        IUserRepository userRepository)
    {
        _groupMemberRepository = groupMemberRepository;
        _groupRepository = groupRepository;
        _userRepository = userRepository;
    }

    public async Task<List<GroupDto>> Handle(GetUserGroupsQuery request, CancellationToken cancellationToken)
    {
        // Get all group memberships for the user
        var groupMemberships = await _groupMemberRepository.GetByUserIdAsync(request.UserId);

        var groupDtos = new List<GroupDto>();

        // Fetch group details for each membership
        foreach (var membership in groupMemberships)
        {
            var group = await _groupRepository.GetByIdAsync(membership.GroupId);

            if (group != null)
            {
                // Get all members of this group
                var allMembers = await _groupMemberRepository.GetByGroupIdAsync(group.Id);
                var memberDtos = new List<GroupMemberDto>();

                foreach (var member in allMembers)
                {
                    var user = await _userRepository.GetByIdAsync(member.UserId);
                    memberDtos.Add(new GroupMemberDto
                    {
                        Id = member.Id,
                        GroupId = member.GroupId,
                        UserId = member.UserId,
                        Role = member.Role,
                        JoinedAt = member.JoinedAt,
                        User = user != null ? new UserDto
                        {
                            Id = user.Id,
                            Email = user.Email ?? string.Empty,
                            DisplayName = user.DisplayName ?? string.Empty,
                            Avatar = user.Avatar,
                            CreatedAt = user.CreatedAt
                        } : null
                    });
                }

                groupDtos.Add(new GroupDto
                {
                    Id = group.Id,
                    Name = group.Name,
                    CreatorId = group.CreatorId,
                    CreatedAt = group.CreatedAt,
                    UpdatedAt = group.UpdatedAt,
                    Members = memberDtos
                });
            }
        }

        return groupDtos;
    }
}
