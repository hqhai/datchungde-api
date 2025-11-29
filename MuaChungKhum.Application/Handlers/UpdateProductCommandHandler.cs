using MediatR;
using MuaChungKhum.Application.Commands;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Interfaces;

namespace MuaChungKhum.Application.Handlers;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, ProductDto>
{
    private readonly IProductRepository _productRepository;

    public UpdateProductCommandHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.ProductId);

        if (product == null)
        {
            throw new InvalidOperationException($"Product with ID {request.ProductId} not found");
        }

        if (!string.IsNullOrEmpty(request.Name))
        {
            product.Name = request.Name;
        }

        if (request.Price.HasValue)
        {
            product.Price = request.Price.Value;
        }

        if (request.Quantity.HasValue)
        {
            product.Quantity = request.Quantity.Value;
        }

        var updatedProduct = await _productRepository.UpdateAsync(product);

        return new ProductDto
        {
            Id = updatedProduct.Id,
            SessionId = updatedProduct.SessionId,
            Name = updatedProduct.Name,
            Price = updatedProduct.Price,
            Quantity = updatedProduct.Quantity,
            CreatedAt = updatedProduct.CreatedAt
        };
    }
}
