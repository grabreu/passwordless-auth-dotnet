using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Sandbox.Users.Domain;
using Sandbox.Users.Features;
using Sandbox.Users.Persistence;
using Sandbox.Users.Services;

namespace Sandbox.Users;

public static class UsersModule
{
    public static IHostApplicationBuilder AddUsersModule(this IHostApplicationBuilder builder)
    {
        var services = builder.Services;
        var connectionString = builder.Configuration.GetConnectionString("SqlServer");

        services.AddDbContext<UsersDbContext>(options => options.UseSqlServer(
            connectionString,
            sql => sql
                .MigrationsHistoryTable(HistoryRepository.DefaultTableName, UsersDbContext.Schema)
                .EnableRetryOnFailure()));

        services
            .AddIdentityCore<ApplicationUser>(options => options.User.RequireUniqueEmail = true)
            .AddEntityFrameworkStores<UsersDbContext>()
            .AddDefaultTokenProviders();

        services
            .AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<ITokenService, TokenService>();

        services.AddScoped<IValidator<StartEmailSignInCommand>, StartEmailSignInValidator>();
        services.AddScoped<IValidator<CompleteEmailSignInCommand>, CompleteEmailSignInValidator>();
        services.AddScoped<IValidator<CompleteOnboardingCommand>, CompleteOnboardingValidator>();

        return builder;
    }

    public static IEndpointRouteBuilder MapUsersModule(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapStartEmailSignInEndpoint();
        endpoints.MapCompleteEmailSignInEndpoint();
        endpoints.MapCompleteOnboardingEndpoint();
        endpoints.MapGetCurrentUserEndpoint();

        return endpoints;
    }

    public static async Task MigrateUsersModuleAsync(this IHost host)
    {
        await using var scope = host.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<UsersDbContext>();

        await context.Database.MigrateAsync();
    }
}
