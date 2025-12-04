using MediatR;
using TemporalWarehouse.Application.Abstractions;

namespace TemporalWarehouse.Application.Users.Commands;

public sealed record LoginUserCommand(
    string EmailOrUsername,
    string Password) : IRequest<LoginUserResult>;

public sealed record LoginUserResult(
    Guid UserId,
    string Email,
    string Username,
    string Token);

public sealed class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, LoginUserResult>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public LoginUserCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<LoginUserResult> Handle(LoginUserCommand command, CancellationToken cancellationToken)
    {
        // Try to find user by email or username
        var user = await _userRepository.GetByEmailAsync(command.EmailOrUsername, cancellationToken)            ?? await _userRepository.GetByUsernameAsync(command.EmailOrUsername, cancellationToken);

        if (user == null)
        {
            throw new UnauthorizedAccessException("Invalid email/username or password.");
        }

        // Verify password
        if (!_passwordHasher.VerifyPassword(command.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid email/username or password.");
        }

        // Generate token
        var token = _jwtTokenService.GenerateToken(user);

        return new LoginUserResult(
            user.Id,
            user.Email,
            user.Username,
            token);
    }
}

