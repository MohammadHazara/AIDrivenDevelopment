namespace Collectia.AIDD.Domain.Exceptions;

public class CannotDeactivateLastAdminException : Exception
{
    public CannotDeactivateLastAdminException()
        : base("Cannot deactivate the last administrator in the system")
    {
    }

    public CannotDeactivateLastAdminException(string message)
        : base(message)
    {
    }

    public CannotDeactivateLastAdminException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
