using Mediator;
using Sandbox.Users.Contracts.Events;

namespace Sandbox.Email.Integrations;

public sealed class SendEmailSignInCodeHandler(IEmailSender emailSender) : INotificationHandler<EmailSignInStartedEvent>
{
    public async ValueTask Handle(EmailSignInStartedEvent notification, CancellationToken cancellationToken)
    {
        var message = new EmailMessage(
            notification.Email,
            "Your sign-in code",
            $"<p>Your sign-in code is <strong>{notification.Code}</strong>.</p>");

        await emailSender.SendAsync(message, cancellationToken);
    }
}
