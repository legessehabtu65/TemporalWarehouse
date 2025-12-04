using MediatR;
using TemporalWarehouse.Application.Abstractions;
using TemporalWarehouse.Application.Common.Exceptions;

namespace TemporalWarehouse.Application.Users.Commands;

public sealed record RegisterUserCommand(
    string Email,
    string Username,
    string Password,
    string FirstName,
    string LastName) : IRequest<RegisterUserResult>;

public sealed record RegisterUserResult(
    Guid UserId,
    string Email,
    string Username,
    string Token);

public sealed class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, RegisterUserResult>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public RegisterUserCommandHandler(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<RegisterUserResult> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        // Check if email already exists
        if (await _userRepository.ExistsByEmailAsync(command.Email, cancellationToken))
        {
            throw new DuplicateKeyException(
                "A user with this email already exists. Please use a different email.",
                "IX_users_email",
                "users");
        }

        // Check if username already exists
        if (await _userRepository.ExistsByUsernameAsync(command.Username, cancellationToken))
        {
            throw new DuplicateKeyException(
                "A user with this username already exists. Please use a different username.",
                "IX_users_username",
                "users");
        }

        // Hash password
        var passwordHash = _passwordHasher.HashPassword(command.Password);

        // Create user
        var user = new Domain.Users.User(
            command.Email,
            command.Username,
            passwordHash,
            command.FirstName,
            command.LastName);

        await _userRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Generate token
        var token = _jwtTokenService.GenerateToken(user);

        return new RegisterUserResult(
            user.Id,
            user.Email,
            user.Username,
            token);
    }
}

