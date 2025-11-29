using MediatR;

namespace MuaChungKhum.Application.Commands;

public record DeleteProductShareCommand(string ProductShareId) : IRequest<bool>;
