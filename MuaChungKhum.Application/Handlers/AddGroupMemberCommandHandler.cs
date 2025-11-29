using MediatR;
using MuaChungKhum.Application.Commands;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Domain.Entities;

namespace MuaChungKhum.Application.Handlers;

public class AddGroupMemberCommandHandler : IRequestHandler<AddGroupMemberCommand, GroupMemberDto>
{
    private readonly IGroupMemberRepository _groupMemberRepository;
    private readonly IGroupRepository _groupRepository;
    private readonly IUserRepository _userRepository;

    public AddGroupMemberCommandHandler(
        IGroupMemberRepository groupMemberRepository,
        IGroupRepository groupRepository,
        IUserRepository userRepository)
    {
        _groupMemberRepository = groupMemberRepository;
        _groupRepository = groupRepository;
        _userRepository = userRepository;
    }

    public async Task<GroupMemberDto> Handle(AddGroupMemberCommand request, CancellationToken cancellationToken)
    {
        // Validate group exists
        var group = await _groupRepository.GetByIdAsync(request.GroupId);
        if (group == null)
        {
            throw new InvalidOperationException($"Group with ID {request.GroupId} not found");
        }

        // Validate user exists
        var user = await _userRepository.GetByIdAsync(request.UserId);
        if (user == null)
        {
            throw new InvalidOperationException($"User with ID {request.UserId} not found");
        }

        // Check if membership already exists
        if (await _groupMemberRepository.ExistsAsync(request.GroupId, request.UserId))
        {
            throw new InvalidOperationException("User is already a member of this group");
        }

        var groupMember = new GroupMember
        {
            GroupId = request.GroupId,
            UserId = request.UserId,
            Role = request.Role,
            JoinedAt = DateTime.UtcNow
        };

        var createdMember = await _groupMemberRepository.CreateAsync(groupMember);

        return new GroupMemberDto
        {
            Id = createdMember.Id,
            GroupId = createdMember.GroupId,
            UserId = createdMember.UserId,
            Role = createdMember.Role,
            JoinedAt = createdMember.JoinedAt
        };
    }
}
