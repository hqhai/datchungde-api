using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Queries;

public record GetProductSharesQuery(string ProductId) : IRequest<List<ProductShareDto>>;
