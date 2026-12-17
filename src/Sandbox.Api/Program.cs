using Mediator;
using Sandbox.Api;
using Sandbox.Email;
using Sandbox.Users;
using Sandbox.Users.Contracts.Events;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog((services, logger) => logger
    .ReadFrom.Configuration(builder.Configuration)
    .ReadFrom.Services(services));

builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();
builder.Services.AddApiDocumentation();

builder.Services.AddDataProtection();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddMediator(options =>
{
    options.ServiceLifetime = ServiceLifetime.Scoped;
});

builder.AddEmailModule();
builder.AddUsersModule();

var app = builder.Build();

app.UseRequestLogging();
app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapApiDocumentation();
app.MapHealthEndpoints();

app.MapUsersModule();

if (app.Environment.IsDevelopment())
{
    app.MapPost("/dev/email-sign-in", async (string email, IPublisher publisher, CancellationToken cancellationToken) =>
    {
        await publisher.Publish(new EmailSignInStartedEvent(email, "123456"), cancellationToken);
        return Results.Accepted();
    });
}

if (app.Environment.IsDevelopment())
{
    await app.MigrateUsersModuleAsync();
}

await app.RunAsync();
