using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Sandbox.Users.Domain;
using Sandbox.Users.Persistence;

namespace Sandbox.Users;

public static class UsersModule
{
    public static IHostApplicationBuilder AddUsersModule(this IHostApplicationBuilder builder)
    {
        builder.Services.AddDbContext<UsersDbContext>(options => options.UseSqlServer(
            builder.Configuration.GetConnectionString("SqlServer"),
            sql => sql
                .MigrationsHistoryTable(HistoryRepository.DefaultTableName, UsersDbContext.Schema)
                .EnableRetryOnFailure()));

        builder.Services
            .AddIdentityCore<ApplicationUser>(options => options.User.RequireUniqueEmail = true)
            .AddEntityFrameworkStores<UsersDbContext>()
            .AddDefaultTokenProviders();

        return builder;
    }

    public static IEndpointRouteBuilder MapUsersModule(this IEndpointRouteBuilder endpoints)
    {
        return endpoints;
    }

    public static async Task MigrateUsersModuleAsync(this IHost host)
    {
        await using var scope = host.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<UsersDbContext>();

        await context.Database.MigrateAsync();
    }
}
