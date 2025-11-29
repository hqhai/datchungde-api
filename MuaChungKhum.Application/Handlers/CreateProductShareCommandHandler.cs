using MediatR;
using MuaChungKhum.Application.Commands;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Domain.Entities;

namespace MuaChungKhum.Application.Handlers;

public class CreateProductShareCommandHandler : IRequestHandler<CreateProductShareCommand, ProductShareDto>
{
    private readonly IProductShareRepository _productShareRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUserRepository _userRepository;

    public CreateProductShareCommandHandler(
        IProductShareRepository productShareRepository,
        IProductRepository productRepository,
        IUserRepository userRepository)
    {
        _productShareRepository = productShareRepository;
        _productRepository = productRepository;
        _userRepository = userRepository;
    }

    public async Task<ProductShareDto> Handle(CreateProductShareCommand request, CancellationToken cancellationToken)
    {
        // Validate product exists
        var product = await _productRepository.GetByIdAsync(request.ProductId);
        if (product == null)
        {
            throw new InvalidOperationException($"Product with ID {request.ProductId} not found");
        }

        // Validate user exists
        var user = await _userRepository.GetByIdAsync(request.UserId);
        if (user == null)
        {
            throw new InvalidOperationException($"User with ID {request.UserId} not found");
        }

        // Validate share amount doesn't exceed product total
        var existingShares = await _productShareRepository.GetByProductIdAsync(request.ProductId);
        var totalShared = existingShares.Sum(s => s.ShareAmount) + request.ShareAmount;

        if (totalShared > product.TotalPrice)
        {
            throw new InvalidOperationException($"Total shares ({totalShared}) exceed product total price ({product.TotalPrice})");
        }

        var productShare = new ProductShare
        {
            ProductId = request.ProductId,
            UserId = request.UserId,
            ShareAmount = request.ShareAmount,
            CreatedAt = DateTime.UtcNow
        };

        var createdShare = await _productShareRepository.CreateAsync(productShare);

        return new ProductShareDto
        {
            Id = createdShare.Id,
            ProductId = createdShare.ProductId,
            UserId = createdShare.UserId,
            ShareAmount = createdShare.ShareAmount,
            CreatedAt = createdShare.CreatedAt
        };
    }
}
