using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Commands;

public record CreateProductCommand(
    string SessionId,
    string Name,
    decimal Price,
    int Quantity
) : IRequest<ProductDto>;
