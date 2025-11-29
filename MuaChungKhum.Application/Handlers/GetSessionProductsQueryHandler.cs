using MediatR;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Application.Queries;

namespace MuaChungKhum.Application.Handlers;

public class GetSessionProductsQueryHandler : IRequestHandler<GetSessionProductsQuery, List<ProductDto>>
{
    private readonly IProductRepository _productRepository;

    public GetSessionProductsQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<List<ProductDto>> Handle(GetSessionProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetBySessionIdAsync(request.SessionId);

        return products.Select(product => new ProductDto
        {
            Id = product.Id,
            SessionId = product.SessionId,
            Name = product.Name,
            Price = product.Price,
            Quantity = product.Quantity,
            CreatedAt = product.CreatedAt
        }).ToList();
    }
}
