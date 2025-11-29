using MediatR;
using MuaChungKhum.Application.Commands;
using MuaChungKhum.Application.Interfaces;

namespace MuaChungKhum.Application.Handlers;

public class RemoveGroupMemberCommandHandler : IRequestHandler<RemoveGroupMemberCommand, bool>
{
    private readonly IGroupMemberRepository _groupMemberRepository;

    public RemoveGroupMemberCommandHandler(IGroupMemberRepository groupMemberRepository)
    {
        _groupMemberRepository = groupMemberRepository;
    }

    public async Task<bool> Handle(RemoveGroupMemberCommand request, CancellationToken cancellationToken)
    {
        var member = await _groupMemberRepository.GetByGroupAndUserAsync(request.GroupId, request.UserId);

        if (member == null)
        {
            throw new InvalidOperationException("Group member not found");
        }

        return await _groupMemberRepository.DeleteByGroupAndUserAsync(request.GroupId, request.UserId);
    }
}
