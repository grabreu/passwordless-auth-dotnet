using Microsoft.AspNetCore.Identity;

namespace Sandbox.Users.Domain;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    public const int MaxDisplayNameLength = 50;

    public string? DisplayName { get; set; }
    public DateTimeOffset? OnboardedAt { get; set; }
}
