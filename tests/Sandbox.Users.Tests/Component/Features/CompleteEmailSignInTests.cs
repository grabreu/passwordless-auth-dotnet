using Desfecho;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Sandbox.Users.Domain;
using Sandbox.Users.Features;
using Sandbox.Users.Tests.Component.TestSupport;
using Shouldly;

namespace Sandbox.Users.Tests.Component.Features;

[Collection(nameof(ComponentCollectionFixture))]
public class CompleteEmailSignInTests(UsersModuleFixture fixture)
{
    [Fact]
    public async Task CompletingASignInReturnsAnAccessToken()
    {
        using var scope = fixture.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<CompleteEmailSignInHandler>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var email = $"{Guid.CreateVersion7()}@example.com";
        var user = new ApplicationUser { UserName = email, Email = email };
        await userManager.CreateAsync(user);

        var code = await userManager.GenerateUserTokenAsync(
            user,
            TokenOptions.DefaultEmailProvider,
            StartEmailSignInHandler.Purpose);

        var result = await handler.Handle(
            new CompleteEmailSignInCommand(email, code),
            TestContext.Current.CancellationToken);

        result.IsSuccess.ShouldBeTrue();
        result.Value.AccessToken.ShouldNotBeNullOrWhiteSpace();

        var isEmailConfirmed = await userManager.IsEmailConfirmedAsync(user);
        isEmailConfirmed.ShouldBeTrue();
    }

    [Fact]
    public async Task CompletingASignInAfterAMistypedCodeSucceeds()
    {
        using var scope = fixture.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<CompleteEmailSignInHandler>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var email = $"{Guid.CreateVersion7()}@example.com";
        var user = new ApplicationUser { UserName = email, Email = email };
        await userManager.CreateAsync(user);

        var code = await userManager.GenerateUserTokenAsync(
            user,
            TokenOptions.DefaultEmailProvider,
            StartEmailSignInHandler.Purpose);

        var wrongCode = code == "000000" ? "111111" : "000000";

        var wrongResult = await handler.Handle(
            new CompleteEmailSignInCommand(email, wrongCode),
            TestContext.Current.CancellationToken);

        var result = await handler.Handle(
            new CompleteEmailSignInCommand(email, code),
            TestContext.Current.CancellationToken);

        wrongResult.IsError.ShouldBeTrue();
        result.IsSuccess.ShouldBeTrue();

        var accessFailedCount = await userManager.GetAccessFailedCountAsync(user);
        accessFailedCount.ShouldBe(0);
    }

    [Fact]
    public async Task CompletingASignInForAnUnknownEmailIsRejected()
    {
        using var scope = fixture.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<CompleteEmailSignInHandler>();

        var result = await handler.Handle(
            new CompleteEmailSignInCommand($"{Guid.CreateVersion7()}@example.com", "123456"),
            TestContext.Current.CancellationToken);

        result.IsError.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.Unauthorized);
    }

    [Fact]
    public async Task CompletingASignInWithACodeAlreadyUsedIsRejected()
    {
        using var scope = fixture.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<CompleteEmailSignInHandler>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var email = $"{Guid.CreateVersion7()}@example.com";
        var user = new ApplicationUser { UserName = email, Email = email };
        await userManager.CreateAsync(user);

        var code = await userManager.GenerateUserTokenAsync(
            user,
            TokenOptions.DefaultEmailProvider,
            StartEmailSignInHandler.Purpose);

        var firstResult = await handler.Handle(
            new CompleteEmailSignInCommand(email, code),
            TestContext.Current.CancellationToken);

        var secondResult = await handler.Handle(
            new CompleteEmailSignInCommand(email, code),
            TestContext.Current.CancellationToken);

        firstResult.IsSuccess.ShouldBeTrue();
        secondResult.IsError.ShouldBeTrue();
        secondResult.Error.Type.ShouldBe(ErrorType.Unauthorized);
    }

    [Fact]
    public async Task CompletingASignInAfterTooManyWrongCodesIsRejected()
    {
        using var scope = fixture.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<CompleteEmailSignInHandler>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var email = $"{Guid.CreateVersion7()}@example.com";
        var user = new ApplicationUser { UserName = email, Email = email };
        await userManager.CreateAsync(user);

        var code = await userManager.GenerateUserTokenAsync(
            user,
            TokenOptions.DefaultEmailProvider,
            StartEmailSignInHandler.Purpose);

        var wrongCode = code == "000000" ? "111111" : "000000";

        for (var attempt = 0; attempt < userManager.Options.Lockout.MaxFailedAccessAttempts; attempt++)
        {
            await handler.Handle(
                new CompleteEmailSignInCommand(email, wrongCode),
                TestContext.Current.CancellationToken);
        }

        var isLockedOut = await userManager.IsLockedOutAsync(user);

        var result = await handler.Handle(
            new CompleteEmailSignInCommand(email, code),
            TestContext.Current.CancellationToken);

        isLockedOut.ShouldBeTrue();
        result.IsError.ShouldBeTrue();
        result.Error.Type.ShouldBe(ErrorType.Unauthorized);
    }
}
