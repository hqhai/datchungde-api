using MediatR;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Application.Queries;

namespace MuaChungKhum.Application.Handlers;

public class GetSessionDebtsQueryHandler : IRequestHandler<GetSessionDebtsQuery, List<DebtDto>>
{
    private readonly IDebtRepository _debtRepository;

    public GetSessionDebtsQueryHandler(IDebtRepository debtRepository)
    {
        _debtRepository = debtRepository;
    }

    public async Task<List<DebtDto>> Handle(GetSessionDebtsQuery request, CancellationToken cancellationToken)
    {
        var debts = await _debtRepository.GetBySessionIdAsync(request.SessionId);

        return debts.Select(debt => new DebtDto
        {
            Id = debt.Id,
            SessionId = debt.SessionId,
            DebtorId = debt.DebtorId,
            CreditorId = debt.CreditorId,
            Amount = debt.Amount,
            IsPaid = debt.IsPaid,
            PaidAt = debt.PaidAt,
            CreatedAt = debt.CreatedAt
        }).ToList();
    }
}
