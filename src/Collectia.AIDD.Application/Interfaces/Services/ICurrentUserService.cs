namespace Collectia.AIDD.Application.Interfaces.Services;

/// <summary>
/// Service for accessing the current authenticated user context
/// </summary>
public interface ICurrentUserService
{
    /// <summary>
    /// Gets the ID of the currently authenticated user
    /// </summary>
    Guid UserId { get; }
    
    /// <summary>
    /// Gets the role of the currently authenticated user
    /// </summary>
    string Role { get; }
    
    /// <summary>
    /// Checks if the current user is authenticated
    /// </summary>
    bool IsAuthenticated { get; }
}
