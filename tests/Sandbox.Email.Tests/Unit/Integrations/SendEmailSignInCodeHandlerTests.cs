using NSubstitute;
using Sandbox.Email.Integrations;
using Sandbox.Email.Services;
using Sandbox.Users.Contracts.Events;

namespace Sandbox.Email.Tests.Unit.Integrations;

public class SendEmailSignInCodeHandlerTests
{
    private readonly IEmailDispatcher _dispatcher;
    private readonly SendEmailSignInCodeHandler _handler;

    public SendEmailSignInCodeHandlerTests()
    {
        _dispatcher = Substitute.For<IEmailDispatcher>();
        _handler = new SendEmailSignInCodeHandler(_dispatcher);
    }

    [Fact]
    public async Task SendsTheCodeToTheRequestedAddress()
    {
        var notification = new EmailSignInStartedEvent("ana@example.com", "123456");

        await _handler.Handle(notification, TestContext.Current.CancellationToken);

        await _dispatcher.Received(1).SendAsync(
            Arg.Is<EmailMessage>(m => m.To == notification.Email && m.HtmlBody.Contains(notification.Code)),
            Arg.Any<CancellationToken>());
    }
}
