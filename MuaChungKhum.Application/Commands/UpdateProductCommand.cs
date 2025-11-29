using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Commands;

public record UpdateProductCommand(
    string ProductId,
    string? Name,
    decimal? Price,
    int? Quantity
) : IRequest<ProductDto>;
