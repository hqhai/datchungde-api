using MediatR;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Application.Queries;

namespace MuaChungKhum.Application.Handlers;

public class GetSessionByIdQueryHandler : IRequestHandler<GetSessionByIdQuery, SessionDto?>
{
    private readonly ISessionRepository _sessionRepository;
    private readonly IProductRepository _productRepository;
    private readonly IProductShareRepository _productShareRepository;
    private readonly IGroupRepository _groupRepository;
    private readonly IGroupMemberRepository _groupMemberRepository;
    private readonly IUserRepository _userRepository;

    public GetSessionByIdQueryHandler(
        ISessionRepository sessionRepository,
        IProductRepository productRepository,
        IProductShareRepository productShareRepository,
        IGroupRepository groupRepository,
        IGroupMemberRepository groupMemberRepository,
        IUserRepository userRepository)
    {
        _sessionRepository = sessionRepository;
        _productRepository = productRepository;
        _productShareRepository = productShareRepository;
        _groupRepository = groupRepository;
        _groupMemberRepository = groupMemberRepository;
        _userRepository = userRepository;
    }

    public async Task<SessionDto?> Handle(GetSessionByIdQuery request, CancellationToken cancellationToken)
    {
        var session = await _sessionRepository.GetByIdAsync(request.SessionId);

        if (session == null)
        {
            return null;
        }

        var group = await _groupRepository.GetByIdAsync(session.GroupId);
        var buyer = await _userRepository.GetByIdAsync(session.BuyerId);
        
        // Get group members for user lookup in frontend
        var members = await _groupMemberRepository.GetByGroupIdAsync(session.GroupId);
        var memberDtos = new List<GroupMemberDto>();
        foreach (var member in members)
        {
            var user = await _userRepository.GetByIdAsync(member.UserId);
            memberDtos.Add(new GroupMemberDto
            {
                Id = member.Id,
                GroupId = member.GroupId,
                UserId = member.UserId,
                Role = member.Role,
                JoinedAt = member.JoinedAt,
                User = user != null ? new UserDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    DisplayName = user.DisplayName,
                    Avatar = user.Avatar,
                    CreatedAt = user.CreatedAt
                } : null
            });
        }

        var products = await _productRepository.GetBySessionIdAsync(request.SessionId);
        var productDtos = new List<ProductDto>();

        foreach (var product in products)
        {
            var shares = await _productShareRepository.GetByProductIdAsync(product.Id);
            var shareDtos = shares.Select(s => new ProductShareDto
            {
                Id = s.Id,
                ProductId = s.ProductId,
                UserId = s.UserId,
                ShareAmount = s.ShareAmount,
                CreatedAt = s.CreatedAt
            }).ToList();

            productDtos.Add(new ProductDto
            {
                Id = product.Id,
                SessionId = product.SessionId,
                Name = product.Name,
                Price = product.Price,
                Quantity = product.Quantity,
                CreatedAt = product.CreatedAt,
                Shares = shareDtos
            });
        }

        return new SessionDto
        {
            Id = session.Id,
            GroupId = session.GroupId,
            Name = session.Name,
            BuyerId = session.BuyerId,
            Status = session.Status,
            CreatedAt = session.CreatedAt,
            CompletedAt = session.CompletedAt,
            Products = productDtos,
            TotalAmount = productDtos.Sum(p => p.TotalPrice),
            Group = group != null ? new GroupDto 
            { 
                Id = group.Id, 
                Name = group.Name,
                CreatorId = group.CreatorId,
                CreatedAt = group.CreatedAt,
                Members = memberDtos
            } : null,
            Buyer = buyer != null ? new UserDto
            {
                Id = buyer.Id,
                Email = buyer.Email,
                DisplayName = buyer.DisplayName,
                Avatar = buyer.Avatar,
                CreatedAt = buyer.CreatedAt
            } : null
        };
    }
}
