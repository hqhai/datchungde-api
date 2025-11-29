using MediatR;

namespace MuaChungKhum.Application.Commands;

public record DeleteProductCommand(string ProductId) : IRequest<bool>;
