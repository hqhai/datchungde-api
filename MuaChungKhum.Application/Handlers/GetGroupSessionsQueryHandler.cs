using MediatR;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Application.Queries;

namespace MuaChungKhum.Application.Handlers;

public class GetGroupSessionsQueryHandler : IRequestHandler<GetGroupSessionsQuery, List<SessionDto>>
{
    private readonly ISessionRepository _sessionRepository;
    private readonly IGroupRepository _groupRepository;
    private readonly IUserRepository _userRepository;

    public GetGroupSessionsQueryHandler(
        ISessionRepository sessionRepository,
        IGroupRepository groupRepository,
        IUserRepository userRepository)
    {
        _sessionRepository = sessionRepository;
        _groupRepository = groupRepository;
        _userRepository = userRepository;
    }

    public async Task<List<SessionDto>> Handle(GetGroupSessionsQuery request, CancellationToken cancellationToken)
    {
        var sessions = await _sessionRepository.GetByGroupIdAsync(request.GroupId);
        var group = await _groupRepository.GetByIdAsync(request.GroupId);
        
        var sessionDtos = new List<SessionDto>();

        foreach (var session in sessions)
        {
            var buyer = await _userRepository.GetByIdAsync(session.BuyerId);
            
            sessionDtos.Add(new SessionDto
            {
                Id = session.Id,
                GroupId = session.GroupId,
                Name = session.Name,
                BuyerId = session.BuyerId,
                Status = session.Status,
                CreatedAt = session.CreatedAt,
                CompletedAt = session.CompletedAt,
                Group = group != null ? new GroupDto 
                { 
                    Id = group.Id, 
                    Name = group.Name,
                    CreatorId = group.CreatorId,
                    CreatedAt = group.CreatedAt 
                } : null,
                Buyer = buyer != null ? new UserDto
                {
                    Id = buyer.Id,
                    Email = buyer.Email,
                    DisplayName = buyer.DisplayName,
                    Avatar = buyer.Avatar,
                    CreatedAt = buyer.CreatedAt
                } : null
            });
        }

        return sessionDtos;
    }
}
