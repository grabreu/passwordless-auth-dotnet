using Microsoft.AspNetCore.Identity;

namespace Sandbox.Users.Services;

public static class IdentityResultExtensions
{
    extension(Task<IdentityResult> task)
    {
        public async Task ThrowIfFailedAsync()
        {
            var result = await task;

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(error => error.Code));
                throw new InvalidOperationException($"Identity operation failed: {errors}.");
            }
        }
    }
}
