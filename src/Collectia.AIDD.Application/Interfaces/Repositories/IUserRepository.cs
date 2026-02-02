using Collectia.AIDD.Domain.Entities;
using Collectia.AIDD.Domain.ValueObjects;
using Collectia.AIDD.Shared.Common;

namespace Collectia.AIDD.Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task AddAsync(User user, CancellationToken cancellationToken = default);
    void Update(User user);
    
    // User Management methods
    Task<PagedResult<User>> GetAllAsync(
        int pageNumber, 
        int pageSize, 
        bool includeInactive = false,
        CancellationToken cancellationToken = default);
    
    Task<PagedResult<User>> SearchAsync(
        string? searchTerm,
        UserRole? role,
        bool? isActive,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
    
    Task<int> CountActiveAdminsAsync(CancellationToken cancellationToken = default);
    
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
