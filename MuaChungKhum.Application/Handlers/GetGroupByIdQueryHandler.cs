using MediatR;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Application.Queries;

namespace MuaChungKhum.Application.Handlers;

public class GetGroupByIdQueryHandler : IRequestHandler<GetGroupByIdQuery, GroupDto?>
{
    private readonly IGroupRepository _groupRepository;
    private readonly IGroupMemberRepository _groupMemberRepository;
    private readonly IUserRepository _userRepository;

    public GetGroupByIdQueryHandler(
        IGroupRepository groupRepository,
        IGroupMemberRepository groupMemberRepository,
        IUserRepository userRepository)
    {
        _groupRepository = groupRepository;
        _groupMemberRepository = groupMemberRepository;
        _userRepository = userRepository;
    }

    public async Task<GroupDto?> Handle(GetGroupByIdQuery request, CancellationToken cancellationToken)
    {
        var group = await _groupRepository.GetByIdAsync(request.GroupId);

        if (group == null)
            return null;

        var members = await _groupMemberRepository.GetByGroupIdAsync(request.GroupId);
        var memberDtos = new List<GroupMemberDto>();

        foreach (var member in members)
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
                    Email = user.Email,
                    DisplayName = user.DisplayName,
                    Avatar = user.Avatar,
                    CreatedAt = user.CreatedAt
                } : null
            });
        }

        return new GroupDto
        {
            Id = group.Id,
            Name = group.Name,
            CreatorId = group.CreatorId,
            CreatedAt = group.CreatedAt,
            UpdatedAt = group.UpdatedAt,
            Members = memberDtos
        };
    }
}
