namespace Sandbox.Email.Domain.Exceptions;

public sealed class DailyEmailLimitReachedException : Exception
{
    public DailyEmailLimitReachedException()
        : base("The daily e-mail limit has been reached.")
    {
    }
}
