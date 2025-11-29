using MediatR;

namespace MuaChungKhum.Application.Commands;

public record DeleteGroupCommand(string GroupId) : IRequest<bool>;
