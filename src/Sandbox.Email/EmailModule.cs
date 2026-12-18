using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sandbox.Email.Data;

namespace Sandbox.Email;

public static class EmailModule
{
    public static IServiceCollection AddEmailModule(this IServiceCollection services)
    {
        services.AddData();
        services.AddSending();
        services.AddExceptionHandler<EmailUnavailableExceptionHandler>();

        return services;
    }

    private static void AddData(this IServiceCollection services)
    {
        services.AddDbContext<EmailDbContext>((provider, options) =>
        {
            var configuration = provider.GetRequiredService<IConfiguration>();
            var connectionString = configuration.GetConnectionString("SqlServer");

            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsHistoryTable(HistoryRepository.DefaultTableName, EmailDbContext.Schema);
                sql.EnableRetryOnFailure();
            });
        });
    }

    private static void AddSending(this IServiceCollection services)
    {
        services
            .AddOptions<EmailOptions>()
            .BindConfiguration(EmailOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IEmailSender, SmtpEmailSender>();
        services.AddScoped<EmailDispatcher>();
    }
}
