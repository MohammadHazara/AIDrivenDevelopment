namespace Collectia.AIDD.Domain.ValueObjects;

public sealed class HashedPassword : IEquatable<HashedPassword>
{
    public string Value { get; }

    private HashedPassword(string value)
    {
        Value = value;
    }

    public static HashedPassword Create(string hashedPassword)
    {
        if (string.IsNullOrWhiteSpace(hashedPassword))
            throw new ArgumentException("Hashed password cannot be empty", nameof(hashedPassword));

        return new HashedPassword(hashedPassword);
    }

    public bool Equals(HashedPassword? other)
    {
        if (other is null) return false;
        return Value == other.Value;
    }

    public override bool Equals(object? obj) => obj is HashedPassword password && Equals(password);

    public override int GetHashCode() => Value.GetHashCode();

    public override string ToString() => "[REDACTED]"; // Never expose the hash

    public static implicit operator string(HashedPassword password) => password.Value;
}
