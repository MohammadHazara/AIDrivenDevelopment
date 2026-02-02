using Collectia.AIDD.Shared.Common;
using System.Text.RegularExpressions;

namespace Collectia.AIDD.Domain.ValueObjects;

public sealed class Email : IEquatable<Email>
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public string Value { get; }

    private Email(string value)
    {
        Value = value;
    }

    public static Result<Email> Create(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return Result<Email>.Failure("Email cannot be empty");

        email = email.Trim().ToLowerInvariant();

        if (email.Length > 255)
            return Result<Email>.Failure("Email cannot exceed 255 characters");

        if (!EmailRegex.IsMatch(email))
            return Result<Email>.Failure("Email format is invalid");

        return Result<Email>.Success(new Email(email));
    }

    public bool Equals(Email? other)
    {
        if (other is null) return false;
        return Value == other.Value;
    }

    public override bool Equals(object? obj) => obj is Email email && Equals(email);

    public override int GetHashCode() => Value.GetHashCode();

    public override string ToString() => Value;

    public static implicit operator string(Email email) => email.Value;
}

