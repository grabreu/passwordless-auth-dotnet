using Microsoft.AspNetCore.Routing;
using Sandbox.Users.Features;

namespace Sandbox.Users;

public static class UsersEndpoints
{
    public static IEndpointRouteBuilder MapUsersEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStartEmailSignInEndpoint();
        endpoints.MapCompleteEmailSignInEndpoint();
        endpoints.MapCompleteOnboardingEndpoint();
        endpoints.MapGetCurrentUserEndpoint();

        return endpoints;
    }
}
