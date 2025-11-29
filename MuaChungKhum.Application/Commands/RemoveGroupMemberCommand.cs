using MediatR;

namespace MuaChungKhum.Application.Commands;

public record RemoveGroupMemberCommand(
    string GroupId,
    string UserId
) : IRequest<bool>;
