using System.Net;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Sandbox.Api.Tests.Subcutaneous.TestSupport;
using Sandbox.Api.Tests.TestSupport;
using Sandbox.Users.Features;
using Sandbox.Users.Services;
using Shouldly;

namespace Sandbox.Api.Tests.Subcutaneous;

[Collection(nameof(SubcutaneousCollectionFixture))]
public class NewUserTests(SandboxWebApplicationFactory factory)
{
    [Fact]
    public async Task SigningInANewUserAllowsCompletingOnboarding()
    {
        using var client = factory.CreateClient();
        var inbox = factory.Services.GetRequiredService<EmailInbox>();

        var email = $"{Guid.CreateVersion7()}@example.com";

        var startResponse = await client.PostAsJsonAsync(
            "/auth/sign-in/email/start",
            new StartEmailSignInRequest(email),
            TestContext.Current.CancellationToken);

        startResponse.StatusCode.ShouldBe(HttpStatusCode.Accepted);

        var completeResponse = await client.PostAsJsonAsync(
            "/auth/sign-in/email/complete",
            new CompleteEmailSignInRequest(email, inbox.CodeSentTo(email)),
            TestContext.Current.CancellationToken);

        completeResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

        var token = await completeResponse.Content.ReadFromJsonAsync<TokenDto>(TestContext.Current.CancellationToken);
        token.ShouldNotBeNull();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);

        var onboardingResponse = await client.PostAsJsonAsync(
            "/users/me/onboarding",
            new CompleteOnboardingRequest("Gabriel"),
            TestContext.Current.CancellationToken);

        onboardingResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var currentUser = await client.GetFromJsonAsync<CurrentUserDto>(
            "/users/me",
            TestContext.Current.CancellationToken);

        currentUser.ShouldNotBeNull();
        currentUser.Email.ShouldBe(email);
        currentUser.DisplayName.ShouldBe("Gabriel");
        currentUser.IsOnboarded.ShouldBeTrue();
    }
}
