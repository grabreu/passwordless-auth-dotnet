using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Sandbox.Email.Domain;
using Sandbox.Email.Domain.Exceptions;
using Sandbox.Email.Persistence;

namespace Sandbox.Email.Services;

public interface IEmailDispatcher
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken);
}

public sealed partial class EmailDispatcher(
    IEmailSender sender,
    EmailDbContext context,
    IOptions<EmailOptions> options,
    TimeProvider timeProvider,
    ILogger<EmailDispatcher> logger) : IEmailDispatcher
{
    private readonly EmailOptions _options = options.Value;

    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var startOfDay = new DateTimeOffset(now.UtcDateTime.Date, TimeSpan.Zero);

        var sentToday = await context.SentEmails.CountAsync(x => x.SentAt >= startOfDay, cancellationToken);

        if (sentToday >= _options.DailyLimit)
        {
            LogDailyLimitReached(_options.DailyLimit);
            throw new DailyEmailLimitReachedException();
        }

        await sender.SendAsync(message, cancellationToken);

        context.SentEmails.Add(new SentEmail(message.To.ToLowerInvariant(), now));
        await context.SaveChangesAsync(cancellationToken);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Daily e-mail limit of {DailyLimit} reached")]
    private partial void LogDailyLimitReached(int dailyLimit);
}
