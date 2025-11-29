using MediatR;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Application.Queries;

namespace MuaChungKhum.Application.Handlers;

public class GetProductSharesQueryHandler : IRequestHandler<GetProductSharesQuery, List<ProductShareDto>>
{
    private readonly IProductShareRepository _productShareRepository;

    public GetProductSharesQueryHandler(IProductShareRepository productShareRepository)
    {
        _productShareRepository = productShareRepository;
    }

    public async Task<List<ProductShareDto>> Handle(GetProductSharesQuery request, CancellationToken cancellationToken)
    {
        var shares = await _productShareRepository.GetByProductIdAsync(request.ProductId);

        return shares.Select(share => new ProductShareDto
        {
            Id = share.Id,
            ProductId = share.ProductId,
            UserId = share.UserId,
            ShareAmount = share.ShareAmount,
            CreatedAt = share.CreatedAt
        }).ToList();
    }
}
