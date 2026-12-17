using Mediator;

namespace Sandbox.Users.Contracts.Events;

public sealed record EmailSignInStartedEvent(string Email, string Code) : INotification;
