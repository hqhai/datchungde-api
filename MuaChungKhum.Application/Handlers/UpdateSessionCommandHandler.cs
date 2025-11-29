using MediatR;
using MuaChungKhum.Application.Commands;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Interfaces;

namespace MuaChungKhum.Application.Handlers;

public class UpdateSessionCommandHandler : IRequestHandler<UpdateSessionCommand, SessionDto>
{
    private readonly ISessionRepository _sessionRepository;

    public UpdateSessionCommandHandler(ISessionRepository sessionRepository)
    {
        _sessionRepository = sessionRepository;
    }

    public async Task<SessionDto> Handle(UpdateSessionCommand request, CancellationToken cancellationToken)
    {
        var session = await _sessionRepository.GetByIdAsync(request.SessionId);

        if (session == null)
        {
            throw new InvalidOperationException($"Session with ID {request.SessionId} not found");
        }

        if (!string.IsNullOrEmpty(request.Name))
        {
            session.Name = request.Name;
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            session.Status = request.Status;
        }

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
