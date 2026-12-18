using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sandbox.Users.Data;
using Sandbox.Users.Identity;
using Sandbox.Users.Jwt;

namespace Sandbox.Users;

public static class UsersModule
{
    public static IServiceCollection AddUsersModule(this IServiceCollection services)
    {
        services.AddData();
        services.AddUsersIdentity();
        services.AddJwt();
        services.AddValidatorsFromAssembly(typeof(UsersModule).Assembly);

        return services;
    }

    private static void AddData(this IServiceCollection services)
    {
        services.AddDbContext<UsersDbContext>((provider, options) =>
        {
            var configuration = provider.GetRequiredService<IConfiguration>();
            var connectionString = configuration.GetConnectionString("SqlServer");

            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsHistoryTable(HistoryRepository.DefaultTableName, UsersDbContext.Schema);
                sql.EnableRetryOnFailure();
            });
        });
    }

    private static void AddUsersIdentity(this IServiceCollection services)
    {
        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.User.AllowedUserNameCharacters = string.Empty;
            })
            .AddEntityFrameworkStores<UsersDbContext>()
            .AddDefaultTokenProviders();
    }

    private static void AddJwt(this IServiceCollection services)
    {
        services
            .AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<TokenService>();
    }
}
