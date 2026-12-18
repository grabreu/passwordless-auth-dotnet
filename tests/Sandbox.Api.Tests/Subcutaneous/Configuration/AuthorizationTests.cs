using System.Net;
using Sandbox.Api.Tests.Subcutaneous.TestSupport;
using Shouldly;

namespace Sandbox.Api.Tests.Subcutaneous.Configuration;

[Collection(nameof(SubcutaneousCollectionFixture))]
public class AuthorizationTests(SandboxWebApplicationFactory factory)
{
    [Theory]
    [InlineData("GET", "/users/me")]
    [InlineData("POST", "/users/me/onboarding")]
    public async Task ProtectedEndpointsRejectAnonymousRequests(string method, string path)
    {
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(new HttpMethod(method), path);

        var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }
}
