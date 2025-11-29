using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Queries;

public record GetSessionProductsQuery(string SessionId) : IRequest<List<ProductDto>>;
