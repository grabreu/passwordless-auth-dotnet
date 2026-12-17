using Mediator;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Sandbox.ComponentTests.TestSupport;
using Sandbox.Users.Contracts.Events;
using Sandbox.Users.Domain;
using Sandbox.Users.Features;
using Shouldly;

namespace Sandbox.ComponentTests.Users;

[Collection(nameof(ComponentCollectionFixture))]
public class StartEmailSignInTests(UsersModuleFixture fixture)
{
    [Fact]
    public async Task StartingSignInPublishesTheEmailSignInStartedEvent()
    {
        using var scope = fixture.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var published = scope.ServiceProvider.GetRequiredService<PublishedEvents>();

        var command = new StartEmailSignInCommand($"{Guid.CreateVersion7()}@example.com");
        var result = await sender.Send(command, TestContext.Current.CancellationToken);
        result.IsSuccess.ShouldBeTrue();

        var user = await userManager.FindByEmailAsync(command.Email);
        user.ShouldNotBeNull();
        user.EmailConfirmed.ShouldBeFalse();

        var @event = published.Of<EmailSignInStartedEvent>().ShouldHaveSingleItem();
        @event.Email.ShouldBe(command.Email);
        @event.Code.ShouldNotBeNull();
    }
}
