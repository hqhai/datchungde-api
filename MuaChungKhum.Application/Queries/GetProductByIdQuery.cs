using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Queries;

public record GetProductByIdQuery(string ProductId) : IRequest<ProductDto?>;
