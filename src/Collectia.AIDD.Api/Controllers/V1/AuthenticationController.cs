using Collectia.AIDD.Application.UseCases.Authentication.Commands;
using Collectia.AIDD.Application.UseCases.Authentication.Queries;
using Collectia.AIDD.Contracts.Requests.Authentication;
using Collectia.AIDD.Contracts.Responses.Authentication;
using Collectia.AIDD.Contracts.Responses.Common;
using Collectia.AIDD.Api.Extensions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Collectia.AIDD.Api.Controllers.V1;

[ApiController]
[Route("api/v1/auth")]
public class AuthenticationController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthenticationController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Register a new user
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthenticationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var command = new RegisterUserCommand
        {
            Email = request.Email,
            Password = request.Password,
            FirstName = request.FirstName,
            LastName = request.LastName
        };

        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return BadRequest(new ErrorResponse
            {
                Message = result.Error,
                Path = Request.Path
            });

        var response = new AuthenticationResponse
        {
            AccessToken = result.Value.AccessToken,
            RefreshToken = result.Value.RefreshToken,
            ExpiresIn = result.Value.ExpiresIn,
            User = new UserResponse
            {
                Id = result.Value.User.Id,
                Email = result.Value.User.Email,
                FirstName = result.Value.User.FirstName,
                LastName = result.Value.User.LastName,
                Role = result.Value.User.Role.ToString()
            }
        };

        return CreatedAtAction(nameof(GetCurrentUser), null, response);
    }

    /// <summary>
    /// Login with email and password
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthenticationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var command = new LoginCommand
        {
            Email = request.Email,
            Password = request.Password
        };

        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return Unauthorized(new ErrorResponse
            {
                Message = result.Error,
                Path = Request.Path
            });

        var response = new AuthenticationResponse
        {
            AccessToken = result.Value.AccessToken,
            RefreshToken = result.Value.RefreshToken,
            ExpiresIn = result.Value.ExpiresIn,
            User = new UserResponse
            {
                Id = result.Value.User.Id,
                Email = result.Value.User.Email,
                FirstName = result.Value.User.FirstName,
                LastName = result.Value.User.LastName,
                Role = result.Value.User.Role.ToString()
            }
        };

        return Ok(response);
    }

    /// <summary>
    /// Refresh access token using refresh token
    /// </summary>
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AuthenticationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        var command = new RefreshTokenCommand
        {
            RefreshToken = request.RefreshToken
        };

        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return Unauthorized(new ErrorResponse
            {
                Message = result.Error,
                Path = Request.Path
            });

        var response = new AuthenticationResponse
        {
            AccessToken = result.Value.AccessToken,
            RefreshToken = result.Value.RefreshToken,
            ExpiresIn = result.Value.ExpiresIn,
            User = new UserResponse
            {
                Id = result.Value.User.Id,
                Email = result.Value.User.Email,
                FirstName = result.Value.User.FirstName,
                LastName = result.Value.User.LastName,
                Role = result.Value.User.Role.ToString()
            }
        };

        return Ok(response);
    }

    /// <summary>
    /// Logout (revoke refresh token)
    /// </summary>
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Logout([FromBody] RefreshTokenRequest request)
    {
        var command = new LogoutCommand
        {
            RefreshToken = request.RefreshToken
        };

        var result = await _mediator.Send(command);

        if (result.IsFailure)
            return BadRequest(new ErrorResponse
            {
                Message = result.Error,
                Path = Request.Path
            });

        return NoContent();
    }

    /// <summary>
    /// Get current user profile
    /// </summary>
    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = User.GetUserId();

        var query = new GetCurrentUserQuery
        {
            UserId = userId
        };

        var result = await _mediator.Send(query);

        if (result.IsFailure)
            return NotFound(new ErrorResponse
            {
                Message = result.Error,
                Path = Request.Path
            });

        var response = new UserResponse
        {
            Id = result.Value.Id,
            Email = result.Value.Email,
            FirstName = result.Value.FirstName,
            LastName = result.Value.LastName,
            Role = result.Value.Role.ToString()
        };

        return Ok(response);
    }
}
