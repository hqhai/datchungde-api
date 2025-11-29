using MediatR;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Application.Queries;

namespace MuaChungKhum.Application.Handlers;

public class GetUserDebtsQueryHandler : IRequestHandler<GetUserDebtsQuery, DebtSummaryDto>
{
    private readonly IDebtRepository _debtRepository;
    private readonly IUserRepository _userRepository;
    private readonly ISessionRepository _sessionRepository;

    public GetUserDebtsQueryHandler(
        IDebtRepository debtRepository,
        IUserRepository userRepository,
        ISessionRepository sessionRepository)
    {
        _debtRepository = debtRepository;
        _userRepository = userRepository;
        _sessionRepository = sessionRepository;
    }

    public async Task<DebtSummaryDto> Handle(GetUserDebtsQuery request, CancellationToken cancellationToken)
    {
        // Get all debts where user is debtor
        var debtsOwed = await _debtRepository.GetByDebtorIdAsync(request.UserId);

        // Get all debts where user is creditor
        var debtsOwedToUser = await _debtRepository.GetByCreditorIdAsync(request.UserId);

        // Calculate totals (only unpaid debts)
        var totalOwed = debtsOwed.Where(d => !d.IsPaid).Sum(d => d.Amount);
        var totalOwedTo = debtsOwedToUser.Where(d => !d.IsPaid).Sum(d => d.Amount);
        var netBalance = totalOwedTo - totalOwed;

        var debtsOwedDtos = new List<DebtDto>();
        foreach (var debt in debtsOwed)
        {
            var creditor = await _userRepository.GetByIdAsync(debt.CreditorId);
            var session = await _sessionRepository.GetByIdAsync(debt.SessionId);
            
            debtsOwedDtos.Add(new DebtDto
            {
                Id = debt.Id,
                SessionId = debt.SessionId,
                DebtorId = debt.DebtorId,
                CreditorId = debt.CreditorId,
                Amount = debt.Amount,
                IsPaid = debt.IsPaid,
                PaidAt = debt.PaidAt,
                CreatedAt = debt.CreatedAt,
                Creditor = creditor != null ? new UserDto 
                { 
                    Id = creditor.Id, 
                    Email = creditor.Email, 
                    DisplayName = creditor.DisplayName,
                    Avatar = creditor.Avatar
                } : null,
                Session = session != null ? new SessionDto
                {
                    Id = session.Id,
                    Name = session.Name
                } : null
            });
        }

        var debtsOwedToUserDtos = new List<DebtDto>();
        foreach (var debt in debtsOwedToUser)
        {
            var debtor = await _userRepository.GetByIdAsync(debt.DebtorId);
            var session = await _sessionRepository.GetByIdAsync(debt.SessionId);

            debtsOwedToUserDtos.Add(new DebtDto
            {
                Id = debt.Id,
                SessionId = debt.SessionId,
                DebtorId = debt.DebtorId,
                CreditorId = debt.CreditorId,
                Amount = debt.Amount,
                IsPaid = debt.IsPaid,
                PaidAt = debt.PaidAt,
                CreatedAt = debt.CreatedAt,
                Debtor = debtor != null ? new UserDto 
                { 
                    Id = debtor.Id, 
                    Email = debtor.Email, 
                    DisplayName = debtor.DisplayName,
                    Avatar = debtor.Avatar
                } : null,
                Session = session != null ? new SessionDto
                {
                    Id = session.Id,
                    Name = session.Name
                } : null
            });
        }

        return new DebtSummaryDto
        {
            UserId = request.UserId,
            TotalOwed = totalOwed,
            TotalOwedTo = totalOwedTo,
            NetBalance = netBalance,
            DebtsOwed = debtsOwedDtos,
            DebtsOwedToUser = debtsOwedToUserDtos
        };
    }
}
