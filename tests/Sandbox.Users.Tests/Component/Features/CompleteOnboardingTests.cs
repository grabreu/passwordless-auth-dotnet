using Desfecho;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Sandbox.Users.Domain;
using Sandbox.Users.Features;
using Sandbox.Users.Tests.Component.TestSupport;
using Shouldly;

namespace Sandbox.Users.Tests.Component.Features;

[Collection(nameof(ComponentCollectionFixture))]
public class CompleteOnboardingTests(UsersModuleFixture fixture)
{
    [Fact]
    public async Task CompletingOnboardingSavesTheProfile()
    {
        using var scope = fixture.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<CompleteOnboardingHandler>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var email = $"{Guid.CreateVersion7()}@example.com";
        var user = new ApplicationUser { UserName = email, Email = email };
        await userManager.CreateAsync(user);

        var result = await handler.Handle(
            new CompleteOnboardingCommand(user.Id, "Gabriel"),
            TestContext.Current.CancellationToken);

        result.IsSuccess.ShouldBeTrue();

        user = await userManager.FindByEmailAsync(email);
        user.ShouldNotBeNull();
        user.DisplayName.ShouldBe("Gabriel");
        user.OnboardedAt.ShouldNotBeNull();
    }

    [Fact]
    public async Task CompletingOnboardingForAnAlreadyOnboardedUserIsRejected()
    {
        using var scope = fixture.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<CompleteOnboardingHandler>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var email = $"{Guid.CreateVersion7()}@example.com";
        var user = new ApplicationUser { UserName = email, Email = email, DisplayName = "Gabriel", OnboardedAt = DateTimeOffset.UtcNow };
        await userManager.CreateAsync(user);

        var result = await handler.Handle(
            new CompleteOnboardingCommand(user.Id, "Maria"),
            TestContext.Current.CancellationToken);

        result.IsError.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.Conflict);

        user = await userManager.FindByEmailAsync(email);
        user.ShouldNotBeNull();
        user.DisplayName.ShouldBe("Gabriel");
    }

    [Fact]
    public async Task CompletingOnboardingForAUserThatDoesNotExistIsRejected()
    {
        using var scope = fixture.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<CompleteOnboardingHandler>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var result = await handler.Handle(
            new CompleteOnboardingCommand(Guid.CreateVersion7(), "Gabriel"),
            TestContext.Current.CancellationToken);

        result.IsError.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.Unauthorized);
    }
}
