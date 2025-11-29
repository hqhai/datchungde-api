using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Queries;

public record GetSessionDebtsQuery(string SessionId) : IRequest<List<DebtDto>>;
