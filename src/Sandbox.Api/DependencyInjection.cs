using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using Serilog;
using Serilog.Events;

namespace Sandbox.Api;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddApiDocumentation()
        {
            services.AddOpenApi(options =>
            {
                options.AddDocumentTransformer((document, context, cancellationToken) =>
                {
                    document.Info = new OpenApiInfo
                    {
                        Title = "Sandbox API",
                        Version = "v1",
                        Description = "Spike: passwordless authentication in .NET with an e-mail code and Google sign-in.",
                        Contact = new OpenApiContact
                        {
                            Name = "Gabriel Abreu",
                            Url = new Uri("https://grabreu.dev")
                        }
                    };

                    return Task.CompletedTask;
                });
            });

            return services;
        }
    }

    extension(WebApplication app)
    {
        public WebApplication UseRequestLogging()
        {
            app.UseSerilogRequestLogging(options =>
            {
                options.GetLevel = (context, _, exception) => context switch
                {
                    _ when exception is not null || context.Response.StatusCode >= 500 => LogEventLevel.Error,
                    _ when context.Request.Path.StartsWithSegments("/health") => LogEventLevel.Verbose,
                    _ => LogEventLevel.Information
                };
            });

            return app;
        }

        public WebApplication MapApiDocumentation()
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
            app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription();

            return app;
        }

        public WebApplication MapHealthEndpoints()
        {
            app.MapHealthChecks("/health/live", new HealthCheckOptions
            {
                Predicate = _ => false
            });

            app.MapHealthChecks("/health/ready", new HealthCheckOptions
            {
                Predicate = check => check.Tags.Contains("ready")
            });

            return app;
        }
    }
}
