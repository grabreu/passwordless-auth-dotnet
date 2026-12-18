using System.Net;
using Microsoft.AspNetCore.Http;
using Sandbox.Api.Tests.Subcutaneous.TestSupport;
using Sandbox.Users.Features;
using Shouldly;

namespace Sandbox.Api.Tests.Subcutaneous.Configuration;

[Collection(nameof(SubcutaneousCollectionFixture))]
public class ValidationTests(SandboxWebApplicationFactory factory)
{
    [Fact]
    public async Task InvalidRequestsReturnAValidationProblem()
    {
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/auth/sign-in/email/start",
            new StartEmailSignInRequest("not-an-email"),
            TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(TestContext.Current.CancellationToken);
        problem.ShouldNotBeNull();
        problem.Errors.ShouldContainKey("Email");
    }
}
