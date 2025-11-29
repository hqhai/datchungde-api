using MediatR;
using MuaChungKhum.Application.Commands;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Domain.Entities;

namespace MuaChungKhum.Application.Handlers;

public class CreateSessionCommandHandler : IRequestHandler<CreateSessionCommand, SessionDto>
{
    private readonly ISessionRepository _sessionRepository;

    public CreateSessionCommandHandler(ISessionRepository sessionRepository)
    {
        _sessionRepository = sessionRepository;
    }

    public async Task<SessionDto> Handle(CreateSessionCommand request, CancellationToken cancellationToken)
    {
        var session = new Session
        {
            GroupId = request.GroupId,
            Name = request.Name,
            BuyerId = request.BuyerId,
            Status = "Active",
            CreatedAt = DateTime.UtcNow
        };

        var createdSession = await _sessionRepository.CreateAsync(session);

        return new SessionDto
        {
            Id = createdSession.Id,
            GroupId = createdSession.GroupId,
            Name = createdSession.Name,
            BuyerId = createdSession.BuyerId,
            Status = createdSession.Status,
            CreatedAt = createdSession.CreatedAt,
            CompletedAt = createdSession.CompletedAt
        };
    }
}
