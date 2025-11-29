using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Commands;

public record UpdateGroupCommand(
    string GroupId,
    string Name
) : IRequest<GroupDto>;
