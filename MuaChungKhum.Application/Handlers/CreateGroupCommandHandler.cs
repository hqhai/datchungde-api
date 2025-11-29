using MediatR;
using MuaChungKhum.Application.Commands;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Domain.Entities;

namespace MuaChungKhum.Application.Handlers;

public class CreateGroupCommandHandler : IRequestHandler<CreateGroupCommand, GroupDto>
{
    private readonly IGroupRepository _groupRepository;
    private readonly IGroupMemberRepository _groupMemberRepository;

    public CreateGroupCommandHandler(IGroupRepository groupRepository, IGroupMemberRepository groupMemberRepository)
    {
        _groupRepository = groupRepository;
        _groupMemberRepository = groupMemberRepository;
    }

    public async Task<GroupDto> Handle(CreateGroupCommand request, CancellationToken cancellationToken)
    {
        var group = new Group
        {
            Name = request.Name,
            CreatorId = request.CreatorId,
            CreatedAt = DateTime.UtcNow
        };

        var createdGroup = await _groupRepository.CreateAsync(group);

        // Add creator as Admin member of the group
        var groupMember = new GroupMember
        {
            GroupId = createdGroup.Id,
            UserId = request.CreatorId,
            Role = "Admin",
            JoinedAt = DateTime.UtcNow
        };
        await _groupMemberRepository.CreateAsync(groupMember);

        return new GroupDto
        {
            Id = createdGroup.Id,
            Name = createdGroup.Name,
            CreatorId = createdGroup.CreatorId,
            CreatedAt = createdGroup.CreatedAt,
            UpdatedAt = createdGroup.UpdatedAt
        };
    }
}
