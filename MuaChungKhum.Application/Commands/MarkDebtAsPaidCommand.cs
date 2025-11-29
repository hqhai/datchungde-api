using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Commands;

public record MarkDebtAsPaidCommand(string DebtId) : IRequest<DebtDto>;
