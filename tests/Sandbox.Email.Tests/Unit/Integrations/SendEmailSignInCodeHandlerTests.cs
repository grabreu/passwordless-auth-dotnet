using NSubstitute;
using Sandbox.Email;
using Sandbox.Email.Integrations;
using Sandbox.Users.Contracts.Events;

namespace Sandbox.Email.Tests.Unit.Integrations;

public class SendEmailSignInCodeHandlerTests
{
    private readonly IEmailSender _emailSender;
    private readonly SendEmailSignInCodeHandler _handler;

    public SendEmailSignInCodeHandlerTests()
    {
        _emailSender = Substitute.For<IEmailSender>();
        _handler = new SendEmailSignInCodeHandler(_emailSender);
    }

    [Fact]
    public async Task SendsTheCodeToTheRequestedAddress()
    {
        // Arrange
        var notification = new EmailSignInStartedEvent("ana@example.com", "123456");

        // Act
        await _handler.Handle(notification, TestContext.Current.CancellationToken);

        // Assert
        await _emailSender.Received(1).SendAsync(
            Arg.Is<EmailMessage>(m => m.To == notification.Email && m.HtmlBody.Contains(notification.Code)),
            Arg.Any<CancellationToken>());
    }
}
