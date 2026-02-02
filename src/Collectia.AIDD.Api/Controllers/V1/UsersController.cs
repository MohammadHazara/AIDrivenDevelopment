using Collectia.AIDD.Application.UseCases.Users.Commands;
using Collectia.AIDD.Application.UseCases.Users.Queries;
using Collectia.AIDD.Contracts.Requests.Users;
using Collectia.AIDD.Contracts.Responses;
using Collectia.AIDD.Contracts.Responses.Users;
using Collectia.AIDD.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Collectia.AIDD.Api.Controllers.V1;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class UsersController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Get current user profile (self-service)
    /// </summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCurrentUser(CancellationToken cancellationToken)
    {
        var query = new GetCurrentUserQuery();
        var result = await sender.Send(query, cancellationToken);

        if (result.IsFailure)
            return NotFound(new ErrorResponse(result.Error));

        var response = new UserResponse
        {
            Id = result.Value.Id,
            Email = result.Value.Email,
            FirstName = result.Value.FirstName,
            LastName = result.Value.LastName,
            Role = result.Value.Role.ToString(),
            IsActive = result.Value.IsActive,
            DeactivatedAt = result.Value.DeactivatedAt,
            CreatedAt = result.Value.CreatedAt,
            UpdatedAt = result.Value.UpdatedAt
        };

        return Ok(response);
    }

    /// <summary>
    /// Update current user profile (self-service)
    /// </summary>
    [HttpPut("me")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateProfile(
        [FromBody] UpdateUserProfileRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateUserProfileCommand(
            request.FirstName,
            request.LastName);

        var result = await sender.Send(command, cancellationToken);

        if (result.IsFailure)
            return BadRequest(new ErrorResponse(result.Error));

        var response = new UserResponse
        {
            Id = result.Value.Id,
            Email = result.Value.Email,
            FirstName = result.Value.FirstName,
            LastName = result.Value.LastName,
            Role = result.Value.Role.ToString(),
            IsActive = result.Value.IsActive,
            DeactivatedAt = result.Value.DeactivatedAt,
            CreatedAt = result.Value.CreatedAt,
            UpdatedAt = result.Value.UpdatedAt
        };

        return Ok(response);
    }

    /// <summary>
    /// Change current user password (self-service)
    /// </summary>
    [HttpPut("me/password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ChangePasswordCommand(
            request.CurrentPassword,
            request.NewPassword,
            request.ConfirmNewPassword);

        var result = await sender.Send(command, cancellationToken);

        if (result.IsFailure)
            return BadRequest(new ErrorResponse(result.Error));

        return NoContent();
    }

    /// <summary>
    /// Get all users with pagination (admin/manager)
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "RequireManagerOrAdmin")]
    [ProducesResponseType(typeof(PagedUsersResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllUsers(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllUsersQuery(pageNumber, pageSize, includeInactive);
        var result = await sender.Send(query, cancellationToken);

        if (result.IsFailure)
            return BadRequest(new ErrorResponse(result.Error));

        var response = new PagedUsersResponse
        {
            Items = result.Value.Items.Select(u => new UserResponse
            {
                Id = u.Id,
                Email = u.Email,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Role = u.Role.ToString(),
                IsActive = u.IsActive,
                DeactivatedAt = u.DeactivatedAt,
                CreatedAt = u.CreatedAt,
                UpdatedAt = u.UpdatedAt
            }).ToList(),
            TotalCount = result.Value.TotalCount,
            PageNumber = result.Value.PageNumber,
            PageSize = result.Value.PageSize,
            TotalPages = result.Value.TotalPages,
            HasPreviousPage = result.Value.HasPreviousPage,
            HasNextPage = result.Value.HasNextPage
        };

        return Ok(response);
    }

    /// <summary>
    /// Search users with filters (admin/manager)
    /// </summary>
    [HttpGet("search")]
    [Authorize(Policy = "RequireManagerOrAdmin")]
    [ProducesResponseType(typeof(PagedUsersResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchUsers(
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? role = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        UserRole? roleFilter = null;
        if (!string.IsNullOrWhiteSpace(role) && Enum.TryParse<UserRole>(role, true, out var parsedRole))
            roleFilter = parsedRole;

        var query = new SearchUsersQuery(searchTerm, roleFilter, isActive, pageNumber, pageSize);
        var result = await sender.Send(query, cancellationToken);

        if (result.IsFailure)
            return BadRequest(new ErrorResponse(result.Error));

        var response = new PagedUsersResponse
        {
            Items = result.Value.Items.Select(u => new UserResponse
            {
                Id = u.Id,
                Email = u.Email,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Role = u.Role.ToString(),
                IsActive = u.IsActive,
                DeactivatedAt = u.DeactivatedAt,
                CreatedAt = u.CreatedAt,
                UpdatedAt = u.UpdatedAt
            }).ToList(),
            TotalCount = result.Value.TotalCount,
            PageNumber = result.Value.PageNumber,
            PageSize = result.Value.PageSize,
            TotalPages = result.Value.TotalPages,
            HasPreviousPage = result.Value.HasPreviousPage,
            HasNextPage = result.Value.HasNextPage
        };

        return Ok(response);
    }

    /// <summary>
    /// Get user by ID (admin)
    /// </summary>
    [HttpGet("{id}")]
    [Authorize(Policy = "RequireAdmin")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUserById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var query = new GetUserByIdQuery(id);
        var result = await sender.Send(query, cancellationToken);

        if (result.IsFailure)
            return NotFound(new ErrorResponse(result.Error));

        var response = new UserResponse
        {
            Id = result.Value.Id,
            Email = result.Value.Email,
            FirstName = result.Value.FirstName,
            LastName = result.Value.LastName,
            Role = result.Value.Role.ToString(),
            IsActive = result.Value.IsActive,
            DeactivatedAt = result.Value.DeactivatedAt,
            CreatedAt = result.Value.CreatedAt,
            UpdatedAt = result.Value.UpdatedAt
        };

        return Ok(response);
    }

    /// <summary>
    /// Update user information (admin)
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Policy = "RequireAdmin")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateUser(
        Guid id,
        [FromBody] UpdateUserRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateUserCommand(
            id,
            request.FirstName,
            request.LastName);

        var result = await sender.Send(command, cancellationToken);

        if (result.IsFailure)
            return BadRequest(new ErrorResponse(result.Error));

        var response = new UserResponse
        {
            Id = result.Value.Id,
            Email = result.Value.Email,
            FirstName = result.Value.FirstName,
            LastName = result.Value.LastName,
            Role = result.Value.Role.ToString(),
            IsActive = result.Value.IsActive,
            DeactivatedAt = result.Value.DeactivatedAt,
            CreatedAt = result.Value.CreatedAt,
            UpdatedAt = result.Value.UpdatedAt
        };

        return Ok(response);
    }

    /// <summary>
    /// Change user role (admin)
    /// </summary>
    [HttpPut("{id}/role")]
    [Authorize(Policy = "RequireAdmin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangeUserRole(
        Guid id,
        [FromBody] ChangeRoleRequest request,
        CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<UserRole>(request.Role, true, out var role))
            return BadRequest(new ErrorResponse("Invalid role specified"));

        var command = new ChangeUserRoleCommand(id, role);
        var result = await sender.Send(command, cancellationToken);

        if (result.IsFailure)
            return BadRequest(new ErrorResponse(result.Error));

        return NoContent();
    }

    /// <summary>
    /// Deactivate user account (admin)
    /// </summary>
    [HttpPost("{id}/deactivate")]
    [Authorize(Policy = "RequireAdmin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeactivateUser(
        Guid id,
        [FromBody] DeactivateUserRequest request,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateUserCommand(id, request.Reason);
        var result = await sender.Send(command, cancellationToken);

        if (result.IsFailure)
            return BadRequest(new ErrorResponse(result.Error));

        return NoContent();
    }

    /// <summary>
    /// Activate user account (admin)
    /// </summary>
    [HttpPost("{id}/activate")]
    [Authorize(Policy = "RequireAdmin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ActivateUser(
        Guid id,
        CancellationToken cancellationToken)
    {
        var command = new ActivateUserCommand(id);
        var result = await sender.Send(command, cancellationToken);

        if (result.IsFailure)
            return BadRequest(new ErrorResponse(result.Error));

        return NoContent();
    }
}
