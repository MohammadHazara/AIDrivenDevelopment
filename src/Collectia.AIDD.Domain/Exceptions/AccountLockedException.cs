namespace Collectia.AIDD.Domain.Exceptions;

public class AccountLockedException : Exception
{
    public AccountLockedException()
        : base("Account is locked due to multiple failed login attempts")
    {
    }

    public AccountLockedException(string message)
        : base(message)
    {
    }
}
