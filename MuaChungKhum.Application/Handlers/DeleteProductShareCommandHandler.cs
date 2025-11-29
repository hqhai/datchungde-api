using MediatR;
using MuaChungKhum.Application.Commands;
using MuaChungKhum.Application.Interfaces;

namespace MuaChungKhum.Application.Handlers;

public class DeleteProductShareCommandHandler : IRequestHandler<DeleteProductShareCommand, bool>
{
    private readonly IProductShareRepository _productShareRepository;

    public DeleteProductShareCommandHandler(IProductShareRepository productShareRepository)
    {
        _productShareRepository = productShareRepository;
    }

    public async Task<bool> Handle(DeleteProductShareCommand request, CancellationToken cancellationToken)
    {
        var share = await _productShareRepository.GetByIdAsync(request.ProductShareId);

        if (share == null)
        {
            throw new InvalidOperationException($"Product share with ID {request.ProductShareId} not found");
        }

        return await _productShareRepository.DeleteAsync(request.ProductShareId);
    }
}
