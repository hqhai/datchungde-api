using MediatR;
using MuaChungKhum.Application.Commands;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Interfaces;

namespace MuaChungKhum.Application.Handlers;

public class CompleteSessionCommandHandler : IRequestHandler<CompleteSessionCommand, SessionDto>
{
    private readonly ISessionRepository _sessionRepository;

    public CompleteSessionCommandHandler(ISessionRepository sessionRepository)
    {
        _sessionRepository = sessionRepository;
    }

    public async Task<SessionDto> Handle(CompleteSessionCommand request, CancellationToken cancellationToken)
    {
        var session = await _sessionRepository.GetByIdAsync(request.SessionId);

        if (session == null)
        {
            throw new InvalidOperationException($"Session with ID {request.SessionId} not found");
        }

        session.Status = "Completed";
        session.CompletedAt = DateTime.UtcNow;

        var updatedSession = await _sessionRepository.UpdateAsync(session);

        return new SessionDto
        {
            Id = updatedSession.Id,
            GroupId = updatedSession.GroupId,
            Name = updatedSession.Name,
            BuyerId = updatedSession.BuyerId,
            Status = updatedSession.Status,
            CreatedAt = updatedSession.CreatedAt,
            CompletedAt = updatedSession.CompletedAt
        };
    }
}
