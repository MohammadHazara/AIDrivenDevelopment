using Collectia.AIDD.Infrastructure.Services;
using FluentAssertions;

namespace Collectia.AIDD.UnitTests.Infrastructure.Services;

/// <summary>
/// Unit tests for PasswordHasherService
/// Tests cover password hashing and verification using BCrypt
/// </summary>
public class PasswordHasherServiceTests
{
    private readonly PasswordHasherService _passwordHasher;

    public PasswordHasherServiceTests()
    {
        _passwordHasher = new PasswordHasherService();
    }

    [Fact]
    public void HashPassword_ShouldCreateHash()
    {
        // Arrange
        var password = "Password123!";

        // Act
        var hash = _passwordHasher.Hash(password);

        // Assert
        hash.Should().NotBeNullOrEmpty();
        hash.Should().NotBe(password);
        hash.Should().StartWith("$2a$"); // BCrypt hash format
    }

    [Fact]
    public void HashPassword_WithSamePassword_ShouldCreateDifferentHashes()
    {
        // Arrange
        var password = "Password123!";

        // Act
        var hash1 = _passwordHasher.Hash(password);
        var hash2 = _passwordHasher.Hash(password);

        // Assert
        hash1.Should().NotBe(hash2); // BCrypt uses different salts
    }

    [Fact]
    public void VerifyPassword_WithCorrectPassword_ShouldReturnTrue()
    {
        // Arrange
        var password = "Password123!";
        var hash = _passwordHasher.Hash(password);

        // Act
        var result = _passwordHasher.Verify(password, hash);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void VerifyPassword_WithIncorrectPassword_ShouldReturnFalse()
    {
        // Arrange
        var password = "Password123!";
        var wrongPassword = "WrongPassword123!";
        var hash = _passwordHasher.Hash(password);

        // Act
        var result = _passwordHasher.Verify(wrongPassword, hash);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void VerifyPassword_WithCaseSensitivePassword_ShouldReturnFalse()
    {
        // Arrange
        var password = "Password123!";
        var wrongCasePassword = "password123!";
        var hash = _passwordHasher.Hash(password);

        // Act
        var result = _passwordHasher.Verify(wrongCasePassword, hash);

        // Assert
        result.Should().BeFalse();
    }

    [Theory]
    [InlineData("SimplePass123!")]
    [InlineData("C0mpl3x$P@ssw0rd")]
    [InlineData("Test123!@#")]
    [InlineData("aB3$efgh")]
    public void HashAndVerify_WithVariousPasswords_ShouldWork(string password)
    {
        // Act
        var hash = _passwordHasher.Hash(password);
        var result = _passwordHasher.Verify(password, hash);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void HashPassword_ShouldHandleSpecialCharacters()
    {
        // Arrange
        var password = "P@ssw0rd!#$%^&*()_+-=[]{}|;:',.<>?/~`";

        // Act
        var hash = _passwordHasher.Hash(password);
        var result = _passwordHasher.Verify(password, hash);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void HashPassword_ShouldHandleUnicodeCharacters()
    {
        // Arrange
        var password = "Pässwörd123!";

        // Act
        var hash = _passwordHasher.Hash(password);
        var result = _passwordHasher.Verify(password, hash);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void HashPassword_ShouldHandleLongPasswords()
    {
        // Arrange
        var password = new string('a', 200) + "A1!";

        // Act
        var hash = _passwordHasher.Hash(password);
        var result = _passwordHasher.Verify(password, hash);

        // Assert
        result.Should().BeTrue();
    }
}
