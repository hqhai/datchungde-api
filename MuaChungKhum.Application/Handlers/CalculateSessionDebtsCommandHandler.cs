using MediatR;
using MuaChungKhum.Application.Commands;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Interfaces;

namespace MuaChungKhum.Application.Handlers;

public class CalculateSessionDebtsCommandHandler : IRequestHandler<CalculateSessionDebtsCommand, List<DebtDto>>
{
    private readonly IDebtCalculationService _debtCalculationService;
    private readonly IUserRepository _userRepository;

    public CalculateSessionDebtsCommandHandler(
        IDebtCalculationService debtCalculationService,
        IUserRepository userRepository)
    {
        _debtCalculationService = debtCalculationService;
        _userRepository = userRepository;
    }

    public async Task<List<DebtDto>> Handle(CalculateSessionDebtsCommand request, CancellationToken cancellationToken)
    {
        var debts = await _debtCalculationService.CalculateSessionDebtsAsync(request.SessionId);
        var debtDtos = new List<DebtDto>();

        foreach (var debt in debts)
        {
            var debtor = await _userRepository.GetByIdAsync(debt.DebtorId);
            var creditor = await _userRepository.GetByIdAsync(debt.CreditorId);

            debtDtos.Add(new DebtDto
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
                Creditor = creditor != null ? new UserDto 
                { 
                    Id = creditor.Id, 
                    Email = creditor.Email, 
                    DisplayName = creditor.DisplayName,
                    Avatar = creditor.Avatar
                } : null
            });
        }

        return debtDtos;
    }
}
