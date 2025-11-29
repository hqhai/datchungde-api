using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Queries;

public record GetUserDebtsQuery(string UserId) : IRequest<DebtSummaryDto>;
