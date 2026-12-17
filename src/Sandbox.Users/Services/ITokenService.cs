using Sandbox.Users.Domain;

namespace Sandbox.Users.Services;

public interface ITokenService
{
    TokenDto GenerateToken(ApplicationUser user);
}
