using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Sandbox.Email;

public static class EmailModule
{
    public static IHostApplicationBuilder AddEmailModule(this IHostApplicationBuilder builder)
    {
        var services = builder.Services;

        if (builder.Environment.IsDevelopment())
        {
            services.AddSingleton<IEmailSender, ConsoleEmailSender>();
        }

        return builder;
    }
}
