using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Sandbox.Email.Persistence;
using Sandbox.Email.Services;

namespace Sandbox.Email;

public static class EmailModule
{
    public static IHostApplicationBuilder AddEmailModule(this IHostApplicationBuilder builder)
    {
        var services = builder.Services;

        services.AddDbContext<EmailDbContext>(options => options.UseSqlServer(
            builder.Configuration.GetConnectionString("SqlServer"),
            sql => sql
                .MigrationsHistoryTable(HistoryRepository.DefaultTableName, EmailDbContext.Schema)
                .EnableRetryOnFailure()));

        services
            .AddOptions<EmailOptions>()
            .BindConfiguration(EmailOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IEmailSender, SmtpEmailSender>();
        services.AddScoped<IEmailDispatcher, EmailDispatcher>();

        return builder;
    }

    public static async Task MigrateEmailModuleAsync(this IHost host)
    {
        await using var scope = host.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<EmailDbContext>();

        await context.Database.MigrateAsync();
    }
}
