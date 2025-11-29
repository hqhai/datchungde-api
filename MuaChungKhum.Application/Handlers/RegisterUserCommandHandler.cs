using MediatR;
using Microsoft.AspNetCore.Identity;
using MuaChungKhum.Application.Commands;
using MuaChungKhum.Application.DTOs;
using MuaChungKhum.Application.Interfaces;
using MuaChungKhum.Domain.Entities;

namespace MuaChungKhum.Application.Handlers;

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, AuthResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IPasswordHasher<MongoUser> _passwordHasher;

    public RegisterUserCommandHandler(
        IUserRepository userRepository,
        IJwtTokenService jwtTokenService,
        IPasswordHasher<MongoUser> passwordHasher)
    {
        _userRepository = userRepository;
        _jwtTokenService = jwtTokenService;
        _passwordHasher = passwordHasher;
    }

    public async Task<AuthResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        // Check if email already exists
        if (await _userRepository.EmailExistsAsync(request.Email))
        {
            throw new InvalidOperationException("Email already registered");
        }

        // Create new user
        var user = new MongoUser
        {
            Email = request.Email,
            NormalizedEmail = request.Email.ToUpperInvariant(),
            UserName = request.Email,
            NormalizedUserName = request.Email.ToUpperInvariant(),
            DisplayName = request.DisplayName,
            EmailConfirmed = true, // Auto-confirm for development
            CreatedAt = DateTime.UtcNow,
            SecurityStamp = Guid.NewGuid().ToString()
        };

        // Hash password
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        // Save user to database
        var createdUser = await _userRepository.CreateAsync(user);

        // Generate JWT token
        var token = _jwtTokenService.GenerateToken(createdUser);
        var expiryMinutes = _jwtTokenService.GetTokenExpiryMinutes();

        return new AuthResponse
        {
            Token = token,
            UserId = createdUser.Id,
            Email = createdUser.Email,
            DisplayName = createdUser.DisplayName ?? string.Empty,
            ExpiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes)
        };
    }
}
