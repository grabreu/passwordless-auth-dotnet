using Mediator;
using Sandbox.Users.Contracts.Events;

namespace Sandbox.Email.Integrations;

public sealed class SendEmailSignInCodeHandler(EmailDispatcher dispatcher) : INotificationHandler<EmailSignInStartedEvent>
{
    public async ValueTask Handle(EmailSignInStartedEvent notification, CancellationToken cancellationToken)
    {
        var message = EmailTemplates.SignInCode(notification.Email, notification.Code);
        await dispatcher.SendAsync(message, cancellationToken);
    }
}
