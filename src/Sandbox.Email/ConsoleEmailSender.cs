using Microsoft.Extensions.Logging;

namespace Sandbox.Email;

internal sealed partial class ConsoleEmailSender(ILogger<ConsoleEmailSender> logger) : IEmailSender
{
    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        LogEmail(message.To, message.Subject, message.HtmlBody);
        return Task.CompletedTask;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Email to {To} | {Subject}\n{Body}")]
    private partial void LogEmail(string to, string subject, string body);
}
