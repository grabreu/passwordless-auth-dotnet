using System.Net;
using System.Net.Http.Headers;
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
    private readonly HttpClient _client = factory.CreateClient();
    private readonly EmailInbox _inbox = factory.Services.GetRequiredService<EmailInbox>();

    [Fact]
    public async Task NewUserCanBeTested()
    {
        var email = $"{Guid.CreateVersion7()}@example.com";

        var startEmailSignInResponse = await _client.PostAsJsonAsync(
            "/auth/sign-in/email/start",
            new StartEmailSignInRequest(email),
            TestContext.Current.CancellationToken);

        startEmailSignInResponse.StatusCode.ShouldBe(HttpStatusCode.Accepted);

        var code = _inbox.CodeSentTo(email);

        var completeEmailSignInResponse = await _client.PostAsJsonAsync(
            "/auth/sign-in/email/complete",
            new CompleteEmailSignInRequest(email, code),
            TestContext.Current.CancellationToken);

        completeEmailSignInResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

        var token = await completeEmailSignInResponse.Content.ReadFromJsonAsync<TokenDto>(TestContext.Current.CancellationToken);
        token.ShouldNotBeNull();

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);

        var completeOnboardingResponse = await _client.PostAsJsonAsync(
            "/users/me/onboarding",
            new CompleteOnboardingRequest("Gabriel"),
            TestContext.Current.CancellationToken);

        completeOnboardingResponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var getCurrentUserResponse = await _client.GetAsync("/users/me", TestContext.Current.CancellationToken);
        getCurrentUserResponse.StatusCode.ShouldBe(HttpStatusCode.OK);

        var currentUser = await getCurrentUserResponse.Content.ReadFromJsonAsync<CurrentUserDto>(TestContext.Current.CancellationToken);
        currentUser.ShouldNotBeNull();
        currentUser.Email.ShouldBe(email);
        currentUser.DisplayName.ShouldBe("Gabriel");
        currentUser.IsOnboarded.ShouldBeTrue();
    }
}
