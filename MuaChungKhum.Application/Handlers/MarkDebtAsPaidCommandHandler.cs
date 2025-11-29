using MediatR;
using MuaChungKhum.Application.Commands;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Interfaces;

namespace MuaChungKhum.Application.Handlers;

public class MarkDebtAsPaidCommandHandler : IRequestHandler<MarkDebtAsPaidCommand, DebtDto>
{
    private readonly IDebtRepository _debtRepository;

    public MarkDebtAsPaidCommandHandler(IDebtRepository debtRepository)
    {
        _debtRepository = debtRepository;
    }

    public async Task<DebtDto> Handle(MarkDebtAsPaidCommand request, CancellationToken cancellationToken)
    {
        var debt = await _debtRepository.GetByIdAsync(request.DebtId);

        if (debt == null)
        {
            throw new InvalidOperationException($"Debt with ID {request.DebtId} not found");
        }

        debt.IsPaid = true;
        debt.PaidAt = DateTime.UtcNow;

        var updatedDebt = await _debtRepository.UpdateAsync(debt);

        return new DebtDto
        {
            Id = updatedDebt.Id,
            SessionId = updatedDebt.SessionId,
            DebtorId = updatedDebt.DebtorId,
            CreditorId = updatedDebt.CreditorId,
            Amount = updatedDebt.Amount,
            IsPaid = updatedDebt.IsPaid,
            PaidAt = updatedDebt.PaidAt,
            CreatedAt = updatedDebt.CreatedAt
        };
    }
}
