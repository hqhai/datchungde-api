using MediatR;
using MuaChungKhum.Application.Commands;
using MuaChungKhum.Application.Interfaces;

namespace MuaChungKhum.Application.Handlers;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
{
    private readonly IProductRepository _productRepository;
    private readonly IProductShareRepository _productShareRepository;

    public DeleteProductCommandHandler(
        IProductRepository productRepository,
        IProductShareRepository productShareRepository)
    {
        _productRepository = productRepository;
        _productShareRepository = productShareRepository;
    }

    public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.ProductId);

        if (product == null)
        {
            throw new InvalidOperationException($"Product with ID {request.ProductId} not found");
        }

        // Delete all product shares first (cascade delete)
        await _productShareRepository.DeleteByProductIdAsync(request.ProductId);

        // Then delete the product
        return await _productRepository.DeleteAsync(request.ProductId);
    }
}
