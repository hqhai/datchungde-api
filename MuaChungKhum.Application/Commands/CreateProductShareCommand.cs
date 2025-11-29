using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Commands;

public record CreateProductShareCommand(
    string ProductId,
    string UserId,
    decimal ShareAmount
) : IRequest<ProductShareDto>;
