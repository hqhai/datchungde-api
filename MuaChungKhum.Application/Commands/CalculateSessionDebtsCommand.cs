using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Commands;

public record CalculateSessionDebtsCommand(string SessionId) : IRequest<List<DebtDto>>;
