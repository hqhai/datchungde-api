using MediatR;
using MuaChungKhum.Application.Commands;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Domain.Entities;

namespace MuaChungKhum.Application.Handlers;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly IProductRepository _productRepository;
    private readonly ISessionRepository _sessionRepository;

    public CreateProductCommandHandler(
        IProductRepository productRepository,
        ISessionRepository sessionRepository)
    {
        _productRepository = productRepository;
        _sessionRepository = sessionRepository;
    }

    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // Validate session exists
        var session = await _sessionRepository.GetByIdAsync(request.SessionId);
        if (session == null)
        {
            throw new InvalidOperationException($"Session with ID {request.SessionId} not found");
        }

        var product = new Product
        {
            SessionId = request.SessionId,
            Name = request.Name,
            Price = request.Price,
            Quantity = request.Quantity,
            CreatedAt = DateTime.UtcNow
        };

        var createdProduct = await _productRepository.CreateAsync(product);

        return new ProductDto
        {
            Id = createdProduct.Id,
            SessionId = createdProduct.SessionId,
            Name = createdProduct.Name,
            Price = createdProduct.Price,
            Quantity = createdProduct.Quantity,
            CreatedAt = createdProduct.CreatedAt
        };
    }
}
