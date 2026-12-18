using System.Net;
using System.Net.Http.Headers;
using Sandbox.Api.Tests.Subcutaneous.TestSupport;
using Sandbox.Users.Features;
using Shouldly;

namespace Sandbox.Api.Tests.Subcutaneous;

[Collection(nameof(SubcutaneousCollectionFixture))]
public class AuthorizationTests(SandboxWebApplicationFactory factory)
{
    [Fact]
    public async Task GettingTheCurrentUserWithoutATokenIsRejected()
    {
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/users/me", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GettingTheCurrentUserWithAnInvalidTokenIsRejected()
    {
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "not-a-token");

        var response = await client.GetAsync("/users/me", TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CompletingOnboardingWithoutATokenIsRejected()
    {
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/users/me/onboarding",
            new CompleteOnboardingRequest("Gabriel"),
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
