using MediatR;
using MuaChungKhum.Application.DTOs;

namespace MuaChungKhum.Application.Queries;

public record GetGroupByIdQuery(string GroupId) : IRequest<GroupDto?>;
