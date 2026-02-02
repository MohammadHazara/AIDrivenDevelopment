using Collectia.AIDD.Domain.ValueObjects;
using Collectia.AIDD.Shared.Common;

namespace Collectia.AIDD.Domain.Entities;

public class RefreshToken
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Token { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }

    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    public bool IsRevoked => RevokedAt.HasValue;
    public bool IsValid => !IsExpired && !IsRevoked;

    // EF Core constructor
    private RefreshToken() 
    {
        Token = null!;
    }

    private RefreshToken(
        Guid id,
        Guid userId,
        string token,
        DateTime expiresAt)
    {
        Id = id;
        UserId = userId;
        Token = token;
        ExpiresAt = expiresAt;
        CreatedAt = DateTime.UtcNow;
    }

    public static Result<RefreshToken> Create(
        Guid userId,
        string token,
        DateTime expiresAt)
    {
        if (userId == Guid.Empty)
            return Result<RefreshToken>.Failure("User ID is required");

        if (string.IsNullOrWhiteSpace(token))
            return Result<RefreshToken>.Failure("Token is required");

        if (expiresAt <= DateTime.UtcNow)
            return Result<RefreshToken>.Failure("Expiration date must be in the future");

        var refreshToken = new RefreshToken(
            Guid.NewGuid(),
            userId,
            token,
            expiresAt);

        return Result<RefreshToken>.Success(refreshToken);
    }

    public Result Revoke()
    {
        if (IsRevoked)
            return Result.Failure("Token is already revoked");

        if (IsExpired)
            return Result.Failure("Token is already expired");

        RevokedAt = DateTime.UtcNow;
        return Result.Success();
    }
}
