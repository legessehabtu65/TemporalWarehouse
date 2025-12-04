using MediatR;
using Microsoft.AspNetCore.Mvc;
using TemporalWarehouse.Application.Users.Commands;

namespace TemporalWarehouse.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        var command = new RegisterUserCommand(
            request.Email,
            request.Username,
            request.Password,
            request.FirstName,
            request.LastName);

        var result = await _mediator.Send(command, cancellationToken);

        var response = new AuthResponse
        {
            UserId = result.UserId,
            Email = result.Email,
            Username = result.Username,
            Token = result.Token
        };

        return Ok(response);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var command = new LoginUserCommand(request.EmailOrUsername, request.Password);

        try
        {
            var result = await _mediator.Send(command, cancellationToken);

            var response = new AuthResponse
            {
                UserId = result.UserId,
                Email = result.Email,
                Username = result.Username,
                Token = result.Token
            };

            return Ok(response);
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { error = "Invalid email/username or password." });
        }
    }
}

public record RegisterRequest(
    string Email,
    string Username,
    string Password,
    string FirstName,
    string LastName);

public record LoginRequest(
    string EmailOrUsername,
    string Password);

public class AuthResponse
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
}

