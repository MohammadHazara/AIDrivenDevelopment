using Bogus;
using Collectia.AIDD.Domain.Entities;
using Collectia.AIDD.Domain.ValueObjects;

namespace Collectia.AIDD.UnitTests.Helpers;

/// <summary>
/// Builder class for creating test data for User and RefreshToken entities
/// </summary>
public static class TestDataBuilder
{
    private static readonly Faker _faker = new();

    /// <summary>
    /// Creates a valid Email value object for testing
    /// </summary>
    public static Email CreateValidEmail(string? email = null)
    {
        var emailValue = email ?? _faker.Internet.Email();
        return Email.Create(emailValue).Value;
    }

    /// <summary>
    /// Creates a valid HashedPassword value object for testing
    /// </summary>
    public static HashedPassword CreateValidHashedPassword(string? hash = null)
    {
        var hashValue = hash ?? "hashed_password_" + _faker.Random.AlphaNumeric(32);
        return HashedPassword.Create(hashValue);
    }

    /// <summary>
    /// Creates a valid User entity for testing
    /// </summary>
    public static User CreateValidUser(
        Email? email = null,
        HashedPassword? passwordHash = null,
        string? firstName = null,
        string? lastName = null,
        UserRole? role = null)
    {
        var userEmail = email ?? CreateValidEmail();
        var userPasswordHash = passwordHash ?? CreateValidHashedPassword();
        var userFirstName = firstName ?? _faker.Name.FirstName();
        var userLastName = lastName ?? _faker.Name.LastName();
        var userRole = role ?? UserRole.User;

        return User.Create(userEmail, userPasswordHash, userFirstName, userLastName, userRole).Value;
    }

    /// <summary>
    /// Creates a valid RefreshToken entity for testing
    /// </summary>
    public static RefreshToken CreateValidRefreshToken(
        Guid? userId = null,
        string? token = null,
        DateTime? expiresAt = null)
    {
        var refreshUserId = userId ?? Guid.NewGuid();
        var refreshToken = token ?? _faker.Random.AlphaNumeric(64);
        var refreshExpiresAt = expiresAt ?? DateTime.UtcNow.AddDays(7);

        return RefreshToken.Create(refreshUserId, refreshToken, refreshExpiresAt).Value;
    }

    /// <summary>
    /// Creates an expired RefreshToken entity for testing
    /// </summary>
    public static RefreshToken CreateExpiredRefreshToken(
        Guid? userId = null,
        string? token = null)
    {
        var refreshUserId = userId ?? Guid.NewGuid();
        var refreshToken = token ?? _faker.Random.AlphaNumeric(64);
        var expiresAt = DateTime.UtcNow.AddDays(-1); // Already expired

        return RefreshToken.Create(refreshUserId, refreshToken, expiresAt).Value;
    }

    /// <summary>
    /// Generates a random valid first name
    /// </summary>
    public static string GenerateFirstName() => _faker.Name.FirstName();

    /// <summary>
    /// Generates a random valid last name
    /// </summary>
    public static string GenerateLastName() => _faker.Name.LastName();

    /// <summary>
    /// Generates a random valid email address
    /// </summary>
    public static string GenerateEmailString() => _faker.Internet.Email();

    /// <summary>
    /// Generates a random token string
    /// </summary>
    public static string GenerateToken(int length = 64) => _faker.Random.AlphaNumeric(length);
}
