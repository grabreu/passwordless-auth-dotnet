using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Sandbox.Api.Tests.TestSupport;
using Sandbox.Email;
using Testcontainers.MsSql;

namespace Sandbox.Api.Tests.Subcutaneous.TestSupport;

public sealed class SandboxWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _sqlServer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2025-latest").Build();

    public async ValueTask InitializeAsync()
    {
        await _sqlServer.StartAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:SqlServer", _sqlServer.GetConnectionString());
        builder.UseSetting("Jwt:SigningKey", "a-test-signing-key-with-at-least-32-characters");

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IEmailSender>();
            services.AddSingleton<EmailInbox>();
            services.AddSingleton(sp => sp.GetRequiredService<EmailInbox>().Sender);
        });
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _sqlServer.DisposeAsync();
    }
}
