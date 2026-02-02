using Collectia.AIDD.Domain.Events;
using Collectia.AIDD.Domain.Interfaces;
using Collectia.AIDD.Domain.ValueObjects;
using Collectia.AIDD.Shared.Common;

namespace Collectia.AIDD.Domain.Entities;

public class User
{
    private const int MaxFailedLoginAttempts = 5;
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(30);

    public Guid Id { get; private set; }
    public Email Email { get; private set; }
    public HashedPassword PasswordHash { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public UserRole Role { get; private set; }
    public bool IsLocked { get; private set; }
    public DateTime? LockedUntil { get; private set; }
    public int FailedLoginAttempts { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime? DeactivatedAt { get; private set; }
    public string? DeactivationReason { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public bool IsCurrentlyLocked => IsLocked && LockedUntil.HasValue && DateTime.UtcNow < LockedUntil.Value;

    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    // EF Core constructor
    private User() 
    {
        Email = null!;
        PasswordHash = null!;
        FirstName = null!;
        LastName = null!;
    }

    private User(
        Guid id,
        Email email,
        HashedPassword passwordHash,
        string firstName,
        string lastName,
        UserRole role)
    {
        Id = id;
        Email = email;
        PasswordHash = passwordHash;
        FirstName = firstName;
        LastName = lastName;
        Role = role;
        IsLocked = false;
        FailedLoginAttempts = 0;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public static Result<User> Create(
        Email email,
        HashedPassword passwordHash,
        string firstName,
        string lastName,
        UserRole role = UserRole.User)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            return Result<User>.Failure("First name is required");

        if (string.IsNullOrWhiteSpace(lastName))
            return Result<User>.Failure("Last name is required");

        if (firstName.Length > 100)
            return Result<User>.Failure("First name cannot exceed 100 characters");

        if (lastName.Length > 100)
            return Result<User>.Failure("Last name cannot exceed 100 characters");

        var user = new User(
            Guid.NewGuid(),
            email,
            passwordHash,
            firstName.Trim(),
            lastName.Trim(),
            role);

        user._domainEvents.Add(new UserRegisteredEvent(user.Id, user.Email.Value));

        return Result<User>.Success(user);
    }

    public void RecordFailedLogin()
    {
        FailedLoginAttempts++;
        UpdatedAt = DateTime.UtcNow;

        if (FailedLoginAttempts >= MaxFailedLoginAttempts)
        {
            IsLocked = true;
            LockedUntil = DateTime.UtcNow.Add(LockoutDuration);
            _domainEvents.Add(new AccountLockedEvent(Id, LockedUntil.Value));
        }
    }

    public void ResetFailedLoginAttempts()
    {
        FailedLoginAttempts = 0;
        UpdatedAt = DateTime.UtcNow;
        _domainEvents.Add(new UserLoggedInEvent(Id));
    }

    public Result LockAccount()
    {
        if (IsLocked)
            return Result.Failure("Account is already locked");

        IsLocked = true;
        UpdatedAt = DateTime.UtcNow;
        return Result.Success();
    }

    public Result UnlockAccount()
    {
        if (!IsLocked)
            return Result.Failure("Account is not locked");

        IsLocked = false;
        LockedUntil = null;
        FailedLoginAttempts = 0;
        UpdatedAt = DateTime.UtcNow;
        return Result.Success();
    }

    public Result UpdateProfile(string firstName, string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            return Result.Failure("First name is required");

        if (string.IsNullOrWhiteSpace(lastName))
            return Result.Failure("Last name is required");

        if (firstName.Length > 100)
            return Result.Failure("First name cannot exceed 100 characters");

        if (lastName.Length > 100)
            return Result.Failure("Last name cannot exceed 100 characters");

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        UpdatedAt = DateTime.UtcNow;
_domainEvents.Add(new UserProfileUpdatedEvent(Id));
        return Result.Success();
    }

    public void UpdatePassword(HashedPassword newPasswordHash)
    {
        PasswordHash = newPasswordHash;
        UpdatedAt = DateTime.UtcNow;
    }

    public Result ChangeRole(UserRole newRole, Guid performedByUserId)
    {
        if (Role == newRole)
            return Result.Failure("User already has this role");

        var oldRole = Role;
        Role = newRole;
        UpdatedAt = DateTime.UtcNow;

        _domainEvents.Add(new UserRoleChangedEvent(Id, oldRole, newRole, performedByUserId));
        return Result.Success();
    }

    public Result Deactivate(string reason, bool isLastAdmin)
    {
        if (isLastAdmin && Role == UserRole.Admin)
            return Result.Failure("Cannot deactivate the last admin");

        if (!IsActive)
            return Result.Failure("User is already deactivated");

        if (string.IsNullOrWhiteSpace(reason))
            return Result.Failure("Deactivation reason is required");

        IsActive = false;
        DeactivatedAt = DateTime.UtcNow;
        DeactivationReason = reason.Trim();
        UpdatedAt = DateTime.UtcNow;

        _domainEvents.Add(new UserDeactivatedEvent(Id, reason));
        return Result.Success();
    }

    public Result Activate()
    {
        if (IsActive)
            return Result.Failure("User is already active");

        IsActive = true;
        DeactivatedAt = null;
        DeactivationReason = null;
        UpdatedAt = DateTime.UtcNow;

        _domainEvents.Add(new UserActivatedEvent(Id));
        return Result.Success()ash;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}
