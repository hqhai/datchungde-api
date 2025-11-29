using MediatR;
using MuaChungKhum.Application.Commands;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Interfaces;

namespace MuaChungKhum.Application.Handlers;

public class UpdateGroupCommandHandler : IRequestHandler<UpdateGroupCommand, GroupDto>
{
    private readonly IGroupRepository _groupRepository;

    public UpdateGroupCommandHandler(IGroupRepository groupRepository)
    {
        _groupRepository = groupRepository;
    }

    public async Task<GroupDto> Handle(UpdateGroupCommand request, CancellationToken cancellationToken)
    {
        var group = await _groupRepository.GetByIdAsync(request.GroupId);

        if (group == null)
        {
            throw new InvalidOperationException($"Group with ID {request.GroupId} not found");
        }

        group.Name = request.Name;
        group.UpdatedAt = DateTime.UtcNow;

        var updatedGroup = await _groupRepository.UpdateAsync(group);

        if (updatedGroup == null)
        {
            throw new InvalidOperationException("Failed to update group");
        }

        return new GroupDto
        {
            Id = updatedGroup.Id,
            Name = updatedGroup.Name,
            CreatorId = updatedGroup.CreatorId,
            CreatedAt = updatedGroup.CreatedAt,
            UpdatedAt = updatedGroup.UpdatedAt
        };
    }
}
