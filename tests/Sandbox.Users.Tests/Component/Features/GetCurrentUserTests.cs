using Desfecho;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Sandbox.Users.Features;
using Sandbox.Users.Identity;
using Sandbox.Users.Tests.Component.TestSupport;
using Shouldly;

namespace Sandbox.Users.Tests.Component.Features;

[Collection(nameof(ComponentCollectionFixture))]
public class GetCurrentUserTests(UsersComponentFixture fixture)
{
    [Fact]
    public async Task GettingTheCurrentUserReturnsTheirDetails()
    {
        using var scope = fixture.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<GetCurrentUserHandler>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var email = $"{Guid.CreateVersion7()}@example.com";
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            DisplayName = "Gabriel",
            OnboardedAt = DateTimeOffset.UtcNow
        };
        await userManager.CreateAsync(user);

        var result = await handler.Handle(
            new GetCurrentUserQuery(user.Id),
            TestContext.Current.CancellationToken);

        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(new CurrentUserDto(user.Id, email, "Gabriel", true));
    }

    [Fact]
    public async Task GettingTheCurrentUserBeforeOnboardingReturnsThemAsNotOnboarded()
    {
        using var scope = fixture.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<GetCurrentUserHandler>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var email = $"{Guid.CreateVersion7()}@example.com";
        var user = new ApplicationUser { UserName = email, Email = email };
        await userManager.CreateAsync(user);

        var result = await handler.Handle(
            new GetCurrentUserQuery(user.Id),
            TestContext.Current.CancellationToken);

        result.IsSuccess.ShouldBeTrue();
        result.Value.ShouldBe(new CurrentUserDto(user.Id, email, null, false));
    }

    [Fact]
    public async Task GettingTheCurrentUserThatDoesNotExistIsRejected()
    {
        using var scope = fixture.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<GetCurrentUserHandler>();

        var result = await handler.Handle(
            new GetCurrentUserQuery(Guid.CreateVersion7()),
            TestContext.Current.CancellationToken);

        result.IsError.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.Unauthorized);
    }
}
