using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Commands;

public record CreateGroupCommand(
    string Name,
    string CreatorId
) : IRequest<GroupDto>;
